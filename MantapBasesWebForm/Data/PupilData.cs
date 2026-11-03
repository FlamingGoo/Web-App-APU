using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    // =====================================================================
    //  PUPIL MODULE (Pupil Dashboard, Topic List, Lesson Page, Feedback Page)
    //  Uses the shared tables (Users, Topics, Questions, QuizAttempts,
    //  QuestionResponses) READ-ONLY, and adds 3 tables of its own:
    //    Lessons, LessonProgress, PupilFeedback
    // =====================================================================

    /// <summary>Links to pupil pages built by other team members. Change them here if the names differ.</summary>
    public static class PupilLinks
    {
        public const string Quiz = "AttemptQuiz.aspx";       // Attempt Quiz page
        public const string Progress = "PupilProgress.aspx"; // Pupil Progress page
        public const string Profile = "PupilProfile.aspx";   // Pupil Profile page
    }

    public class PupilTopicVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BadgeLabel { get; set; }
        public string BadgeClass { get; set; }
        public int? BaseNumber { get; set; }
        public int LessonCount { get; set; }
        public int DoneCount { get; set; }
        public int QuestionCount { get; set; }

        public string Description
        {
            get { return PupilData.DescribeTopic(BaseNumber); }
        }

        public int Percent
        {
            get { return LessonCount == 0 ? 0 : (int)Math.Round(Math.Min(DoneCount, LessonCount) * 100.0 / LessonCount); }
        }

        /// <summary>done, progress or new</summary>
        public string Status
        {
            get
            {
                if (LessonCount > 0 && DoneCount >= LessonCount) return "done";
                return DoneCount > 0 ? "progress" : "new";
            }
        }

        public string StatusLabel
        {
            get { return Status == "done" ? "Completed" : Status == "progress" ? "In progress" : "Not started"; }
        }
    }

    public class PupilLesson
    {
        public int Id { get; set; }
        public int TopicId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int SortOrder { get; set; }
    }

    public class PupilAttemptVm
    {
        public int Id { get; set; }
        public int TopicId { get; set; }
        public string TopicName { get; set; }
        public string QuizTitle { get; set; }
        public int ScorePercent { get; set; }
        public string Status { get; set; }
        public DateTime AttemptedAtUtc { get; set; }

        public DateTime AttemptedAtLocal
        {
            get { return DateTime.SpecifyKind(AttemptedAtUtc, DateTimeKind.Utc).ToLocalTime(); }
        }

        public string ScoreClass
        {
            get { return PupilData.ScoreClass(ScorePercent); }
        }
    }

    public class PupilResponseVm
    {
        public int No { get; set; }
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public string Difficulty { get; set; }
        public string CommonMistake { get; set; }
        public bool IsCorrect { get; set; }
    }

    public static class PupilData
    {
        private static readonly object InitLock = new object();
        private static bool _ready;

        // ---------------------------------------------------------------
        // Table setup (runs once per app start, the first time a pupil page opens)
        // ---------------------------------------------------------------
        public static void EnsureReady()
        {
            if (_ready) return;
            lock (InitLock)
            {
                if (_ready) return;
                CreateTables();
                SeedLessons();
                SeedPupilDemoAttempts();
                _ready = true;
            }
        }

        private static void CreateTables()
        {
            Db.Execute(@"
                IF OBJECT_ID('Lessons','U') IS NULL
                CREATE TABLE Lessons (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  TopicId INT NOT NULL REFERENCES Topics(Id) ON DELETE CASCADE,
                  Title NVARCHAR(150) NOT NULL,
                  Content NVARCHAR(MAX) NOT NULL,
                  SortOrder INT NOT NULL DEFAULT 0)");

            Db.Execute(@"
                IF OBJECT_ID('LessonProgress','U') IS NULL
                CREATE TABLE LessonProgress (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  UserId INT NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
                  LessonId INT NOT NULL REFERENCES Lessons(Id) ON DELETE CASCADE,
                  CompletedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                  CONSTRAINT UQ_LessonProgress UNIQUE (UserId, LessonId))");

            // AttemptId has no foreign key on purpose (a second cascade path from Users is not allowed)
            Db.Execute(@"
                IF OBJECT_ID('PupilFeedback','U') IS NULL
                CREATE TABLE PupilFeedback (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  UserId INT NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
                  TopicId INT NOT NULL REFERENCES Topics(Id) ON DELETE CASCADE,
                  AttemptId INT NULL,
                  Rating INT NOT NULL,
                  Comment NVARCHAR(1000) NOT NULL DEFAULT '',
                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                  CONSTRAINT CK_PupilFeedback_Rating CHECK (Rating BETWEEN 1 AND 5))");
        }

        /// <summary>Adds starter lessons to every topic that has none yet (based on the topic's base number).</summary>
        private static void SeedLessons()
        {
            var topics = Db.Query(
                "SELECT t.Id, t.BaseNumber FROM Topics t WHERE NOT EXISTS (SELECT 1 FROM Lessons l WHERE l.TopicId = t.Id)",
                r => new KeyValuePair<int, int?>(r.Int("Id"), r.IntOrNull("BaseNumber")));

            foreach (var t in topics)
            {
                string[][] lessons = StarterLessons(t.Value);
                for (int i = 0; i < lessons.Length; i++)
                {
                    Db.Execute("INSERT INTO Lessons (TopicId, Title, Content, SortOrder) VALUES (@p0, @p1, @p2, @p3)",
                        t.Key, lessons[i][0], lessons[i][1], i + 1);
                }
            }
        }

        /// <summary>Gives the demo pupil (danial_spm24) two quiz results so the Feedback page has something to show.</summary>
        private static void SeedPupilDemoAttempts()
        {
            if (SettingsService.GetRaw(SettingsService.DemoDataKey) == "false") return;

            object idObj = Db.Scalar("SELECT Id FROM Users WHERE Username = 'danial_spm24'");
            if (idObj == null) return;
            int userId = Convert.ToInt32(idObj);
            if (Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0", userId) > 0) return;

            var topicIds = Db.Query("SELECT Id FROM Topics WHERE IsActive = 1 ORDER BY SortOrder, Id", r => r.Int("Id"));
            if (topicIds.Count == 0) return;

            AddDemoAttempt(userId, topicIds[0], "Base 2 to 10 Conversion", 3, new[] { true, true, true, false, true, false });
            if (topicIds.Count > 1)
                AddDemoAttempt(userId, topicIds[1], "Base 8 Digit Values", 1, new[] { true, true, false, true, true, true });

            // Demo progress: first topic's lessons finished
            Db.Execute(@"INSERT INTO LessonProgress (UserId, LessonId)
                         SELECT @p0, l.Id FROM Lessons l WHERE l.TopicId = @p1
                         AND NOT EXISTS (SELECT 1 FROM LessonProgress p WHERE p.UserId = @p0 AND p.LessonId = l.Id)",
                userId, topicIds[0]);
        }

        private static void AddDemoAttempt(int userId, int topicId, string title, int daysAgo, bool[] pattern)
        {
            var questionIds = Db.Query("SELECT Id FROM Questions WHERE TopicId = @p0 AND IsActive = 1 ORDER BY Id",
                r => r.Int("Id"), topicId);
            if (questionIds.Count == 0) return;

            int correct = 0;
            for (int i = 0; i < questionIds.Count; i++) if (pattern[i % pattern.Length]) correct++;
            int score = (int)Math.Round(100.0 * correct / questionIds.Count);

            int attemptId = Db.InsertReturnId(
                @"INSERT INTO QuizAttempts (UserId, TopicId, QuizTitle, ScorePercent, Status, AttemptedAt)
                  OUTPUT INSERTED.Id VALUES (@p0, @p1, @p2, @p3, 'Completed', @p4)",
                userId, topicId, title, score, DateTime.UtcNow.AddDays(-daysAgo));

            for (int i = 0; i < questionIds.Count; i++)
            {
                Db.Execute("INSERT INTO QuestionResponses (AttemptId, QuestionId, IsCorrect) VALUES (@p0, @p1, @p2)",
                    attemptId, questionIds[i], pattern[i % pattern.Length]);
            }
        }

        // ---------------------------------------------------------------
        // Queries used by the pupil pages
        // ---------------------------------------------------------------
        public static List<PupilTopicVm> LoadTopics(int userId)
        {
            return Db.Query(@"
                SELECT t.Id, t.Name, t.BadgeLabel, t.BadgeClass, t.BaseNumber,
                       (SELECT COUNT(*) FROM Lessons l WHERE l.TopicId = t.Id) AS LessonCount,
                       (SELECT COUNT(*) FROM LessonProgress p JOIN Lessons l ON l.Id = p.LessonId
                         WHERE l.TopicId = t.Id AND p.UserId = @p0) AS DoneCount,
                       (SELECT COUNT(*) FROM Questions q WHERE q.TopicId = t.Id AND q.IsActive = 1) AS QuestionCount
                FROM Topics t
                WHERE t.IsActive = 1
                ORDER BY t.SortOrder, t.Id",
                r => new PupilTopicVm
                {
                    Id = r.Int("Id"),
                    Name = r.StrOrEmpty("Name"),
                    BadgeLabel = r.StrOrEmpty("BadgeLabel"),
                    BadgeClass = r.StrOrEmpty("BadgeClass"),
                    BaseNumber = r.IntOrNull("BaseNumber"),
                    LessonCount = r.Int("LessonCount"),
                    DoneCount = r.Int("DoneCount"),
                    QuestionCount = r.Int("QuestionCount")
                }, userId);
        }

        public static List<PupilLesson> LoadLessons(int topicId)
        {
            return Db.Query("SELECT * FROM Lessons WHERE TopicId = @p0 ORDER BY SortOrder, Id",
                r => new PupilLesson
                {
                    Id = r.Int("Id"),
                    TopicId = r.Int("TopicId"),
                    Title = r.StrOrEmpty("Title"),
                    Content = r.StrOrEmpty("Content"),
                    SortOrder = r.Int("SortOrder")
                }, topicId);
        }

        public static HashSet<int> CompletedLessonIds(int userId, int topicId)
        {
            return new HashSet<int>(Db.Query(
                @"SELECT p.LessonId FROM LessonProgress p JOIN Lessons l ON l.Id = p.LessonId
                  WHERE p.UserId = @p0 AND l.TopicId = @p1",
                r => r.Int("LessonId"), userId, topicId));
        }

        public static void MarkLessonDone(int userId, int lessonId)
        {
            Db.Execute(@"IF NOT EXISTS (SELECT 1 FROM LessonProgress WHERE UserId = @p0 AND LessonId = @p1)
                         INSERT INTO LessonProgress (UserId, LessonId) VALUES (@p0, @p1)", userId, lessonId);
        }

        private const string AttemptSelect = @"
            SELECT a.Id, a.TopicId, t.Name AS TopicName, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt
            FROM QuizAttempts a JOIN Topics t ON t.Id = a.TopicId ";

        private static PupilAttemptVm MapAttempt(System.Data.IDataRecord r)
        {
            return new PupilAttemptVm
            {
                Id = r.Int("Id"),
                TopicId = r.Int("TopicId"),
                TopicName = r.StrOrEmpty("TopicName"),
                QuizTitle = r.StrOrEmpty("QuizTitle"),
                ScorePercent = r.Int("ScorePercent"),
                Status = r.StrOrEmpty("Status"),
                AttemptedAtUtc = r.Date("AttemptedAt")
            };
        }

        public static List<PupilAttemptVm> Attempts(int userId, int max)
        {
            return Db.Query(AttemptSelect + "WHERE a.UserId = @p0 ORDER BY a.AttemptedAt DESC", MapAttempt, userId)
                     .Take(max).ToList();
        }

        /// <summary>One attempt of this pupil (or the latest one when attemptId is null). Pupils never see other pupils' results.</summary>
        public static PupilAttemptVm FindAttempt(int userId, int? attemptId)
        {
            if (attemptId.HasValue)
                return Db.QueryOne(AttemptSelect + "WHERE a.UserId = @p0 AND a.Id = @p1", MapAttempt, userId, attemptId.Value);
            return Db.QueryOne(AttemptSelect.Replace("SELECT ", "SELECT TOP 1 ") + "WHERE a.UserId = @p0 ORDER BY a.AttemptedAt DESC",
                MapAttempt, userId);
        }

        public static List<PupilResponseVm> Responses(int attemptId)
        {
            var list = Db.Query(@"
                SELECT q.QuestionText, q.CorrectAnswer, q.Difficulty, q.CommonMistake, r.IsCorrect
                FROM QuestionResponses r JOIN Questions q ON q.Id = r.QuestionId
                WHERE r.AttemptId = @p0 ORDER BY r.Id",
                r => new PupilResponseVm
                {
                    QuestionText = r.StrOrEmpty("QuestionText"),
                    CorrectAnswer = r.StrOrEmpty("CorrectAnswer"),
                    Difficulty = r.StrOrEmpty("Difficulty"),
                    CommonMistake = r.Str("CommonMistake"),
                    IsCorrect = r.Bool("IsCorrect")
                }, attemptId);
            for (int i = 0; i < list.Count; i++) list[i].No = i + 1;
            return list;
        }

        public static void SaveFeedback(int userId, int topicId, int attemptId, int rating, string comment)
        {
            Db.Execute("INSERT INTO PupilFeedback (UserId, TopicId, AttemptId, Rating, Comment) VALUES (@p0, @p1, @p2, @p3, @p4)",
                userId, topicId, attemptId, rating, comment ?? "");
        }

        // ---------------------------------------------------------------
        // Small helpers
        // ---------------------------------------------------------------
        public static string ScoreClass(int percent)
        {
            return percent >= 70 ? "done" : percent >= 50 ? "progress" : "fail";
        }

        public static string DescribeTopic(int? baseNumber)
        {
            switch (baseNumber)
            {
                case 2: return "Binary numbers: place values and converting between base 2 and base 10.";
                case 5: return "Quinary numbers: digits 0–4, converting and adding in base 5.";
                case 8: return "Octal numbers: converting between base 8, base 2 and base 10.";
                default: return "Mixed operations: converting between any two bases and solving HOTS questions.";
            }
        }

        private static string[][] StarterLessons(int? baseNumber)
        {
            switch (baseNumber)
            {
                case 2:
                    return new[]
                    {
                        new[] { "Place values in base 2",
                            "<p>Base 2 (binary) only uses the digits <b>0</b> and <b>1</b>. Each place value is a power of 2.</p>" +
                            "<table class='pv'><tr><th>2⁴</th><th>2³</th><th>2²</th><th>2¹</th><th>2⁰</th></tr>" +
                            "<tr><td>16</td><td>8</td><td>4</td><td>2</td><td>1</td></tr></table>" +
                            "<div class='note'>💡 The rightmost digit is always the 2⁰ = 1 place.</div>" },
                        new[] { "Converting base 2 to base 10",
                            "<p>Multiply each digit by its place value, then add the results.</p>" +
                            "<div class='example'>1101₂ = 1×2³ + 1×2² + 0×2¹ + 1×2⁰\n      = 8 + 4 + 0 + 1\n      = 13₁₀</div>" +
                            "<div class='note'>✅ Tip: just add the place values where the digit is 1.</div>" },
                        new[] { "Converting base 10 to base 2",
                            "<p>Divide by 2 again and again. Write down each remainder, then read them from the bottom up.</p>" +
                            "<div class='example'>25 ÷ 2 = 12 r 1\n12 ÷ 2 =  6 r 0\n 6 ÷ 2 =  3 r 0\n 3 ÷ 2 =  1 r 1\n 1 ÷ 2 =  0 r 1\n→ 11001₂</div>" +
                            "<p>Try it: convert 37₁₀ to base 2 and check it with the converter below.</p>" }
                    };
                case 8:
                    return new[]
                    {
                        new[] { "Place values in base 8",
                            "<p>Base 8 (octal) uses the digits <b>0 to 7</b>. Each place value is a power of 8.</p>" +
                            "<table class='pv'><tr><th>8³</th><th>8²</th><th>8¹</th><th>8⁰</th></tr>" +
                            "<tr><td>512</td><td>64</td><td>8</td><td>1</td></tr></table>" +
                            "<div class='example'>125₈ = 1×64 + 2×8 + 5×1 = 85₁₀</div>" },
                        new[] { "Base 2 ↔ base 8 (3-bit grouping)",
                            "<p>Group the binary digits in threes, starting from the right. Each group becomes one octal digit.</p>" +
                            "<div class='example'>111 100₂\n  7   4  → 74₈</div>" +
                            "<div class='note'>💡 Add zeros on the left if the last group has fewer than 3 digits.</div>" },
                        new[] { "Converting base 10 to base 8",
                            "<p>Use repeated division by 8.</p>" +
                            "<div class='example'>100 ÷ 8 = 12 r 4\n 12 ÷ 8 =  1 r 4\n  1 ÷ 8 =  0 r 1\n→ 144₈</div>" }
                    };
                case 5:
                    return new[]
                    {
                        new[] { "Place values in base 5",
                            "<p>Base 5 (quinary) uses the digits <b>0 to 4</b>. Each place value is a power of 5.</p>" +
                            "<table class='pv'><tr><th>5³</th><th>5²</th><th>5¹</th><th>5⁰</th></tr>" +
                            "<tr><td>125</td><td>25</td><td>5</td><td>1</td></tr></table>" +
                            "<div class='example'>403₅ = 4×25 + 0×5 + 3×1 = 103₁₀</div>" },
                        new[] { "Converting base 10 to base 5",
                            "<p>Use repeated division by 5 and read the remainders from the bottom.</p>" +
                            "<div class='example'>59 ÷ 5 = 11 r 4\n11 ÷ 5 =  2 r 1\n 2 ÷ 5 =  0 r 2\n→ 214₅</div>" },
                        new[] { "Adding in base 5",
                            "<p>Add column by column. When a column reaches 5 or more, write the remainder and carry 1.</p>" +
                            "<div class='example'>  24₅\n+ 13₅\n-----\n  42₅   (4 + 3 = 7 = 1×5 + 2 → write 2, carry 1)</div>" +
                            "<div class='note'>⚠ When borrowing in base 5, you borrow 5, not 10.</div>" }
                    };
                default:
                    return new[]
                    {
                        new[] { "Converting between two other bases",
                            "<p>To change a number from one base to another (for example base 2 to base 5), go through base 10 first.</p>" +
                            "<div class='example'>1101₂ → 13₁₀ → 23₅</div>" },
                        new[] { "Calculating with different bases",
                            "<p>Never add digits of different bases directly. Convert both numbers to the same base first.</p>" +
                            "<div class='example'>34₅ + 111₂ = 19₁₀ + 7₁₀ = 26₁₀ = 32₈</div>" },
                        new[] { "Finding an unknown base (HOTS)",
                            "<p>Write the number using place values and form an equation.</p>" +
                            "<div class='example'>123ₙ = 38₁₀\nn² + 2n + 3 = 38\nn² + 2n − 35 = 0\n(n + 7)(n − 5) = 0 → n = 5</div>" }
                    };
            }
        }
    }

    /// <summary>Base class for every pupil page: only signed-in pupils may open them.</summary>
    public class PupilPageBase : PageBase
    {
        protected bool Blocked { get; private set; }

        protected int UserId
        {
            get { return Auth.CurrentUserId; }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            NoCache();

            if (!Auth.IsSignedIn || Auth.CurrentUserId == 0)
            {
                Blocked = true;
                Go("~/LoginPage.aspx?ReturnUrl=" + Server.UrlEncode(Request.RawUrl));
                return;
            }
            if (Auth.IsAdmin)
            {
                Blocked = true;
                Go("~/AdminDashboard.aspx");
                return;
            }

            PupilData.EnsureReady();
        }
    }
}
