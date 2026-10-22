using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace MantapBasesWebForm
{
    /// <summary>
    /// Creates the MantapBases database, its tables and the starter data when they are missing.
    /// It is safe to run on every start: nothing that already exists is changed.
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>Usernames of the sample students created by SeedDemoActivity.</summary>
        public static readonly string[] DemoUsernames =
        {
            "nur_aisyah", "danial_harith", "cheah_weiliang", "sharanya_k", "taufiq_m",
            "aiman_hakim", "priya_devi", "lim_jiahui", "farah_nadhirah", "kavin_raj"
        };

        public static void Initialize()
        {
            EnsureDatabase();
            CreateUsersTableAndAccounts();
            CreateTables();
            SeedSettings();
            SeedTopicsAndQuestions();
            if (DemoDataEnabled()) SeedDemoActivity();
        }

        private static bool DemoDataEnabled()
        {
            return SettingsService.GetRaw(SettingsService.DemoDataKey) != "false";
        }

        // ---------------------------------------------------------------
        // Database + Users
        // ---------------------------------------------------------------
        private static void EnsureDatabase()
        {
            var csb = new SqlConnectionStringBuilder(Db.ConnectionString);
            string dbName = csb.InitialCatalog;
            csb.InitialCatalog = "master";
            using (var master = new SqlConnection(csb.ConnectionString))
            {
                master.Open();
                using (var cmd = new SqlCommand("IF DB_ID(@name) IS NULL EXEC('CREATE DATABASE [' + @name + ']')", master))
                {
                    cmd.Parameters.AddWithValue("@name", dbName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void CreateUsersTableAndAccounts()
        {
            Db.Execute(@"IF OBJECT_ID('Users','U') IS NULL
                CREATE TABLE Users (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  Username NVARCHAR(50) UNIQUE NOT NULL,
                  Email NVARCHAR(100) UNIQUE NOT NULL,
                  FullName NVARCHAR(100) NOT NULL,
                  School NVARCHAR(150) NULL,
                  PasswordHash NVARCHAR(255) NOT NULL,
                  Role NVARCHAR(20) NOT NULL DEFAULT 'pupil',
                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME())");

            // Upgrade older tables that were created before these columns existed
            Db.Execute("IF COL_LENGTH('Users','School') IS NULL ALTER TABLE Users ADD School NVARCHAR(150) NULL");
            Db.Execute("IF COL_LENGTH('Users','CreatedAt') IS NULL ALTER TABLE Users ADD CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()");

            // The teacher role was removed: only admin and student accounts exist
            Db.Execute("DELETE FROM Users WHERE Role = 'teacher'");

            if (Db.Count("SELECT COUNT(*) FROM Users") > 0) return;

            AddAccount("danial_spm24", "danial@mantap.edu.my", "Danial", "Form 4 A", "pupil");
            AddAccount("admin", "admin@mantap.edu.my", "Administrator", "MantapBases School", "admin");
        }

        private static void AddAccount(string username, string email, string name, string school, string role)
        {
            Db.Execute(
                "INSERT INTO Users (Username, Email, FullName, School, PasswordHash, Role) VALUES (@p0,@p1,@p2,@p3,@p4,@p5)",
                username, email, name, school, Auth.HashPassword("demo1234"), role);
        }

        // ---------------------------------------------------------------
        // Tables
        // ---------------------------------------------------------------
        private static void CreateTables()
        {
            Db.Execute(@"
                IF OBJECT_ID('Settings','U') IS NULL
                CREATE TABLE Settings (
                  [Key] NVARCHAR(100) NOT NULL PRIMARY KEY,
                  [Value] NVARCHAR(1000) NOT NULL,
                  UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME())");

            Db.Execute(@"
                IF OBJECT_ID('Topics','U') IS NULL
                CREATE TABLE Topics (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  Name NVARCHAR(100) NOT NULL,
                  BadgeLabel NVARCHAR(40) NOT NULL,
                  BadgeClass NVARCHAR(30) NOT NULL DEFAULT 'badge-base2',
                  BaseNumber INT NULL,
                  SortOrder INT NOT NULL DEFAULT 0,
                  IsActive BIT NOT NULL DEFAULT 1)");

            Db.Execute(@"
                IF OBJECT_ID('Questions','U') IS NULL
                CREATE TABLE Questions (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  Code NVARCHAR(20) NOT NULL UNIQUE,
                  TopicId INT NOT NULL REFERENCES Topics(Id),
                  QuestionText NVARCHAR(500) NOT NULL,
                  CorrectAnswer NVARCHAR(200) NOT NULL,
                  Difficulty NVARCHAR(10) NOT NULL,
                  CommonMistake NVARCHAR(500) NULL,
                  IsActive BIT NOT NULL DEFAULT 1,
                  CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                  CONSTRAINT CK_Questions_Difficulty CHECK (Difficulty IN ('Easy','Medium','HOTS')))");

            Db.Execute(@"
                IF OBJECT_ID('QuizAttempts','U') IS NULL
                CREATE TABLE QuizAttempts (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  UserId INT NOT NULL REFERENCES Users(Id) ON DELETE CASCADE,
                  TopicId INT NOT NULL REFERENCES Topics(Id),
                  QuizTitle NVARCHAR(120) NOT NULL,
                  ScorePercent INT NOT NULL,
                  Status NVARCHAR(20) NOT NULL DEFAULT 'Completed',
                  AttemptedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                  CONSTRAINT CK_QuizAttempts_Score CHECK (ScorePercent BETWEEN 0 AND 100))");

            Db.Execute(@"
                IF OBJECT_ID('QuestionResponses','U') IS NULL
                CREATE TABLE QuestionResponses (
                  Id INT IDENTITY(1,1) PRIMARY KEY,
                  AttemptId INT NOT NULL REFERENCES QuizAttempts(Id) ON DELETE CASCADE,
                  QuestionId INT NOT NULL REFERENCES Questions(Id),
                  IsCorrect BIT NOT NULL)");
        }

        // Adds any setting that is missing, so existing values are never overwritten
        private static void SeedSettings()
        {
            var existing = new HashSet<string>(Db.Query("SELECT [Key] FROM Settings", r => r.Str("Key")));
            var defaults = new SiteSettings();

            foreach (var p in typeof(SiteSettings).GetProperties())
            {
                if (existing.Contains(p.Name)) continue;
                SettingsService.SetRaw(p.Name, SettingsService.Format(p.GetValue(defaults, null)));
            }
            if (!existing.Contains(SettingsService.DemoDataKey))
                SettingsService.SetRaw(SettingsService.DemoDataKey, "true");
        }

        // ---------------------------------------------------------------
        // Topics + question bank
        // ---------------------------------------------------------------
        private class SeedTopic
        {
            public int Id;
            public int SortOrder;
        }

        private static SeedTopic AddTopic(string name, string label, string cssClass, int baseNumber, int sortOrder)
        {
            int id = Db.InsertReturnId(
                @"INSERT INTO Topics (Name, BadgeLabel, BadgeClass, BaseNumber, SortOrder, IsActive)
                  OUTPUT INSERTED.Id VALUES (@p0, @p1, @p2, @p3, @p4, 1)",
                name, label, cssClass, baseNumber, sortOrder);
            return new SeedTopic { Id = id, SortOrder = sortOrder };
        }

        private static void AddQuestion(SeedTopic topic, ref int counter, string text, string answer, string difficulty, string mistake)
        {
            counter++;
            Db.Execute(
                @"INSERT INTO Questions (Code, TopicId, QuestionText, CorrectAnswer, Difficulty, CommonMistake, IsActive)
                  VALUES (@p0, @p1, @p2, @p3, @p4, @p5, 1)",
                "Q-" + topic.SortOrder + counter.ToString("000"), topic.Id, text, answer, difficulty, mistake);
        }

        private static void SeedTopicsAndQuestions()
        {
            if (Db.Count("SELECT COUNT(*) FROM Topics") > 0) return;

            SeedTopic b2 = AddTopic("Base 2 (Binary)", "Base 2", "badge-base2", 2, 1);
            SeedTopic b8 = AddTopic("Base 8 (Octal)", "Base 8", "badge-base8", 8, 2);
            SeedTopic b5 = AddTopic("Base 5 (Quinary)", "Base 5", "badge-base5", 5, 3);
            SeedTopic ops = AddTopic("Operations & Conversions", "Combination & HOTS", "badge-kombinasi", 10, 4);

            int n;

            // Base 2
            n = 0;
            AddQuestion(b2, ref n, "Convert 1101₂ to base 10.", "13", "Easy", null);
            AddQuestion(b2, ref n, "Convert 10110₂ to base 10.", "22", "Easy", null);
            AddQuestion(b2, ref n, "Convert 25₁₀ to base 2.", "11001₂", "Easy", null);
            AddQuestion(b2, ref n, "Convert 100101₂ to base 10.", "37", "Medium", null);
            AddQuestion(b2, ref n, "Add 1011₂ + 110₂. Give the answer in base 2.", "10001₂", "Medium", null);
            AddQuestion(b2, ref n, "Subtract 10011₂ − 1101₂. Give the answer in base 2.", "110₂", "HOTS",
                "Students borrow 10 instead of 2 when borrowing across columns in base 2.");

            // Base 8
            n = 0;
            AddQuestion(b8, ref n, "Convert 74₈ to base 10.", "60", "Easy", null);
            AddQuestion(b8, ref n, "Convert 125₈ to base 10.", "85", "Easy", null);
            AddQuestion(b8, ref n, "Convert 100₁₀ to base 8.", "144₈", "Medium", null);
            AddQuestion(b8, ref n, "Convert 111100₂ to base 8.", "74₈", "Medium", null);
            AddQuestion(b8, ref n, "Add 36₈ + 45₈. Give the answer in base 8.", "103₈", "Medium", null);
            AddQuestion(b8, ref n, "Subtract 54₈ − 27₈ in base 8 without converting to base 10.", "25₈", "HOTS",
                "Most students make mistakes when borrowing: they borrow 10 instead of 8 in the second column of octal numbers.");

            // Base 5
            n = 0;
            AddQuestion(b5, ref n, "Convert 403₅ to base 10.", "103", "Easy", null);
            AddQuestion(b5, ref n, "Convert 32₅ to base 10.", "17", "Easy", null);
            AddQuestion(b5, ref n, "Convert 59₁₀ to base 5.", "214₅", "Medium", null);
            AddQuestion(b5, ref n, "Add 24₅ + 13₅. Give the answer in base 5.", "42₅", "Medium", null);
            AddQuestion(b5, ref n, "Multiply 3₅ × 4₅. Give the answer in base 5.", "22₅", "Medium", null);
            AddQuestion(b5, ref n, "Subtract 203₅ − 44₅. Give the answer in base 5.", "104₅", "HOTS",
                "Students borrow 10 instead of 5 when subtracting across a zero digit.");

            // Operations & conversions
            n = 0;
            AddQuestion(ops, ref n, "Convert 1101₂ to base 5.", "23₅", "Easy", null);
            AddQuestion(ops, ref n, "Convert 34₅ to base 2.", "10011₂", "Medium", null);
            AddQuestion(ops, ref n, "Convert 52₈ to base 5.", "132₅", "Medium", null);
            AddQuestion(ops, ref n, "Express 110101₂ in base 8.", "65₈", "Medium", null);
            AddQuestion(ops, ref n, "Find the value of n if 123ₙ = 38₁₀.", "5", "HOTS",
                "Students forget to form the equation n² + 2n + 3 = 38 and solve it.");
            AddQuestion(ops, ref n, "Calculate 34₅ + 111₂ and give the answer in base 8.", "32₈", "HOTS",
                "Students add digits of different bases directly instead of converting to a common base first.");
        }

        // ---------------------------------------------------------------
        // Demo students + quiz attempts (only when there are no attempts yet)
        // ---------------------------------------------------------------
        private class DemoStudent
        {
            public string Username;
            public string Name;
            public string Class;
            public int DaysAgo;

            public DemoStudent(string username, string name, string cls, int daysAgo)
            {
                Username = username;
                Name = name;
                Class = cls;
                DaysAgo = daysAgo;
            }
        }

        private class SeedQuestionRow
        {
            public int Id;
            public int TopicId;
            public string Difficulty;
        }

        private static double Clamp(double value, double min, double max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        public static void SeedDemoActivity()
        {
            if (Db.Count("SELECT COUNT(*) FROM QuizAttempts") > 0) return;

            var rnd = new Random(2026);   // fixed seed = same demo data every time

            var demo = new[]
            {
                new DemoStudent("nur_aisyah",     "Nur Aisyah binti Razak",     "4 Amanah",    21),
                new DemoStudent("danial_harith",  "Danial Harith",              "4 Bakti",     18),
                new DemoStudent("cheah_weiliang", "Cheah Wei Liang",            "4 Cemerlang", 16),
                new DemoStudent("sharanya_k",     "Sharanya a/p Krishnan",      "4 Dinamik",   12),
                new DemoStudent("taufiq_m",       "Muhammad Taufiq",            "4 Amanah",    10),
                new DemoStudent("aiman_hakim",    "Aiman Hakim bin Zulkifli",   "4 Bakti",      5),
                new DemoStudent("priya_devi",     "Priya Devi a/p Raman",       "4 Cemerlang",  4),
                new DemoStudent("lim_jiahui",     "Lim Jia Hui",                "4 Dinamik",    3),
                new DemoStudent("farah_nadhirah", "Farah Nadhirah binti Osman", "4 Amanah",     2),
                new DemoStudent("kavin_raj",      "Kavin Raj a/l Suresh",       "4 Bakti",      1)
            };

            string demoHash = Auth.HashPassword("demo1234");
            var studentIds = new List<int>();
            foreach (DemoStudent d in demo)
            {
                object existing = Db.Scalar("SELECT Id FROM Users WHERE Username = @p0", d.Username);
                if (existing != null)
                {
                    studentIds.Add(Convert.ToInt32(existing));
                    continue;
                }
                int id = Db.InsertReturnId(
                    @"INSERT INTO Users (Username, Email, FullName, School, PasswordHash, Role, CreatedAt)
                      OUTPUT INSERTED.Id VALUES (@p0, @p1, @p2, @p3, @p4, 'pupil', @p5)",
                    d.Username, d.Username + "@mantap.edu.my", d.Name, d.Class, demoHash,
                    DateTime.UtcNow.AddDays(-d.DaysAgo));
                studentIds.Add(id);
            }

            List<Topic> topics = Db.Query("SELECT * FROM Topics ORDER BY SortOrder", Topic.FromRecord);
            List<SeedQuestionRow> questions = Db.Query("SELECT Id, TopicId, Difficulty FROM Questions",
                r => new SeedQuestionRow { Id = r.Int("Id"), TopicId = r.Int("TopicId"), Difficulty = r.StrOrEmpty("Difficulty") });
            if (topics.Count == 0 || questions.Count == 0) return;

            // How strong students are in each topic (chance of a correct answer)
            var skill = new Dictionary<int, double> { { 1, 0.93 }, { 2, 0.80 }, { 3, 0.68 }, { 4, 0.62 } };
            var titles = new Dictionary<int, string[]>
            {
                { 1, new[] { "Base 2 to 10 Conversion", "Binary Addition", "Binary Place Values" } },
                { 2, new[] { "Base 8 Digit Values", "Octal Conversion", "Cross Conversion Base 2 & 8" } },
                { 3, new[] { "Base 5 Addition", "Base 5 Conversion", "Quinary Basics" } },
                { 4, new[] { "Mixed Base Operations", "Base 10 Quick Quiz", "HOTS Challenge" } }
            };

            var ability = new Dictionary<int, double>();
            foreach (int id in studentIds) ability[id] = rnd.NextDouble() * 0.16 - 0.08;

            using (var conn = Db.Open())
            using (var tx = conn.BeginTransaction())
            {
                for (int i = 0; i < 80; i++)
                {
                    int studentId = studentIds[i % studentIds.Count];
                    Topic topic = topics[rnd.Next(topics.Count)];
                    List<SeedQuestionRow> topicQuestions = questions.Where(q => q.TopicId == topic.Id).ToList();

                    // The first 14 attempts are within the last 24 hours, the rest within 14 days
                    int minutesAgo = i < 14 ? rnd.Next(3, 24 * 60) : rnd.Next(24 * 60, 14 * 24 * 60);

                    string[] topicTitles;
                    string title = titles.TryGetValue(topic.SortOrder, out topicTitles)
                        ? topicTitles[rnd.Next(topicTitles.Length)]
                        : "Practice Quiz";

                    double baseSkill;
                    if (!skill.TryGetValue(topic.SortOrder, out baseSkill)) baseSkill = 0.7;

                    int correct = 0;
                    var results = new List<KeyValuePair<int, bool>>();
                    foreach (SeedQuestionRow q in topicQuestions)
                    {
                        double p = baseSkill + ability[studentId]
                                   + (q.Difficulty == "Easy" ? 0.07 : q.Difficulty == "HOTS" ? -0.25 : 0.0);
                        p = Clamp(p, 0.05, 0.98);

                        bool isCorrect = rnd.NextDouble() < p;
                        if (isCorrect) correct++;
                        results.Add(new KeyValuePair<int, bool>(q.Id, isCorrect));
                    }

                    int score = topicQuestions.Count == 0 ? 0 : (int)Math.Round(100.0 * correct / topicQuestions.Count);
                    string status = score < 50 && rnd.NextDouble() < 0.7 ? "Pending Review" : "Completed";

                    int attemptId;
                    using (var cmd = Db.Command(conn,
                        @"INSERT INTO QuizAttempts (UserId, TopicId, QuizTitle, ScorePercent, Status, AttemptedAt)
                          OUTPUT INSERTED.Id VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                        new object[] { studentId, topic.Id, title, score, status, DateTime.UtcNow.AddMinutes(-minutesAgo) }))
                    {
                        cmd.Transaction = tx;
                        attemptId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (var result in results)
                    {
                        using (var cmd = Db.Command(conn,
                            "INSERT INTO QuestionResponses (AttemptId, QuestionId, IsCorrect) VALUES (@p0, @p1, @p2)",
                            new object[] { attemptId, result.Key, result.Value }))
                        {
                            cmd.Transaction = tx;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                tx.Commit();
            }
        }
    }
}
