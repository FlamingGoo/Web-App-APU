using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MantapBasesWebForm
{
    [Serializable]
    public class QuizQuestion
    {
        public int Id;
        public string Text;
        public string CorrectAnswer;
        public string Difficulty;
        public string Explanation;
        public List<string> Options;
    }

    [Serializable]
    public class QuizRun
    {
        public string Token = Guid.NewGuid().ToString("N");
        public int UserId;
        public int TopicId;
        public string Title;
        public DateTime StartedUtc;
        public DateTime? DeadlineUtc;
        public List<QuizQuestion> Questions;
        public Dictionary<int, string> Answers = new Dictionary<int, string>();
        public int Step;
        public int ResultId;
    }

    public class QuizReviewAnswer
    {
        public string Question;
        public string Submitted;
        public string Correct;
        public string Explanation;
        public bool IsCorrect;
    }

    public class QuizResultRecord
    {
        public int Id;
        public int TopicId;
        public string Title;
        public int Score;
        public int? DurationSeconds;
        public DateTime AttemptedAt;
        public List<QuizReviewAnswer> Answers;
    }

    public static class QuizData
    {
        public const string SessionKey = "MantapBases.ActiveQuiz";
        private static readonly object SchemaLock = new object();
        private static bool ready;

        // Nullable additions keep existing demo attempts and feedback pages compatible.
        public static void EnsureReady()
        {
            lock (SchemaLock)
            {
                if (ready) return;
                Db.Execute(@"IF COL_LENGTH('QuizAttempts','DurationSeconds') IS NULL
                    ALTER TABLE QuizAttempts ADD DurationSeconds INT NULL;
                    IF COL_LENGTH('QuestionResponses','SubmittedAnswer') IS NULL
                    ALTER TABLE QuestionResponses ADD SubmittedAnswer NVARCHAR(200) NULL;
                    IF COL_LENGTH('QuestionResponses','QuestionTextSnapshot') IS NULL
                    ALTER TABLE QuestionResponses ADD QuestionTextSnapshot NVARCHAR(500) NULL;
                    IF COL_LENGTH('QuestionResponses','CorrectAnswerSnapshot') IS NULL
                    ALTER TABLE QuestionResponses ADD CorrectAnswerSnapshot NVARCHAR(200) NULL;
                    IF COL_LENGTH('QuestionResponses','ExplanationSnapshot') IS NULL
                    ALTER TABLE QuestionResponses ADD ExplanationSnapshot NVARCHAR(MAX) NULL;
                    IF COL_LENGTH('QuestionResponses','QuestionOrder') IS NULL
                    ALTER TABLE QuestionResponses ADD QuestionOrder INT NULL;
                    IF COL_LENGTH('QuizAttempts','SubmissionToken') IS NULL
                    ALTER TABLE QuizAttempts ADD SubmissionToken NVARCHAR(32) NULL;");
                Db.Execute(@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_QuizAttempts_SubmissionToken'
                    AND object_id = OBJECT_ID('QuizAttempts'))
                    CREATE UNIQUE INDEX UX_QuizAttempts_SubmissionToken ON QuizAttempts(SubmissionToken)
                    WHERE SubmissionToken IS NOT NULL");
                ready = true;
            }
        }

        public static int AttemptCount(int userId, int topicId)
        {
            return Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0 AND TopicId = @p1", userId, topicId);
        }

        public static bool LessonsCompleted(int userId, int topicId)
        {
            var topic = PupilData.LoadTopics(userId).Find(t => t.Id == topicId);
            return topic != null && topic.LessonCount > 0 && topic.DoneCount >= topic.LessonCount;
        }

        public static QuizRun Start(int userId, int topicId, SiteSettings settings)
        {
            Topic topic = Topic.FindById(topicId);
            if (topic == null || !topic.IsActive) throw new InvalidOperationException("This topic is no longer available.");
            if (!LessonsCompleted(userId, topicId)) throw new InvalidOperationException("Complete this topic's lessons before starting its quiz.");
            if (settings.MaxAttempts > 0 && AttemptCount(userId, topicId) >= settings.MaxAttempts)
                throw new InvalidOperationException("You have reached the attempt limit for this topic.");
            var questions = Db.Query("SELECT * FROM Questions WHERE TopicId = @p0 AND IsActive = 1 ORDER BY Id", Question.FromRecord, topicId);
            if (questions.Count == 0) throw new InvalidOperationException("No questions are available for this topic yet.");
            if (settings.ShuffleQuestions) questions = questions.OrderBy(q => Guid.NewGuid()).ToList();
            var run = new QuizRun { UserId = userId, TopicId = topicId, Title = topic.Name + " Quiz", StartedUtc = DateTime.UtcNow };
            if (settings.TimeLimitMinutes > 0) run.DeadlineUtc = run.StartedUtc.AddMinutes(settings.TimeLimitMinutes);
            run.Questions = questions.Take(Math.Max(1, settings.QuestionsPerQuiz)).Select(q => new QuizQuestion
            {
                Id = q.Id, Text = q.QuestionText, CorrectAnswer = q.CorrectAnswer, Difficulty = q.Difficulty,
                Explanation = Explain(q), Options = MakeOptions(q.CorrectAnswer)
            }).ToList();
            return run;
        }

        public static bool IsCorrect(string submitted, string correct)
        {
            return Normalize(submitted) == Normalize(correct);
        }

        private static string Normalize(string text)
        {
            return Regex.Replace(text ?? "", @"\s+", "").ToUpperInvariant();
        }

        // The question bank stores short numeric answers, not multiple-choice distractors.
        // Vary the numeric value while keeping the answer's base and notation consistent.
        public static List<string> MakeOptions(string answer)
        {
            const string subDigits = "₀₁₂₃₄₅₆₇₈₉";
            string raw = (answer ?? "").Trim();
            var match = Regex.Match(raw, @"^([0-9]+)([₀₁₂₃₄₅₆₇₈₉]*)$");
            if (!match.Success) return new List<string>(); // Custom text answers use a text field.
            string suffix = match.Groups[2].Value;
            int numberBase = suffix.Length == 0 ? 10 : int.Parse(string.Concat(suffix.Select(c => subDigits.IndexOf(c).ToString(CultureInfo.InvariantCulture))));
            if (numberBase < 2 || numberBase > 10) return new List<string>();
            long value = 0;
            foreach (char digit in match.Groups[1].Value)
            {
                if (digit - '0' >= numberBase || value > 100000000) return new List<string>();
                value = value * numberBase + digit - '0';
            }
            var options = new List<string> { raw };
            foreach (long delta in new long[] { -1, 1, -2, 2, 3, 4 })
            {
                if (value + delta < 0) continue;
                options.Add(ToBase(value + delta, numberBase) + suffix);
                if (options.Count == 4) break;
            }
            return options.OrderBy(o => Guid.NewGuid()).ToList();
        }

        private static string ToBase(long value, int numberBase)
        {
            if (value == 0) return "0";
            string result = "";
            while (value > 0) { result = (value % numberBase) + result; value /= numberBase; }
            return result;
        }

        public static string Explain(Question q)
        {
            string worked;
            if (WorkedSolutions.TryGetValue(q.QuestionText, out worked)) return worked;
            string method = q.QuestionText.IndexOf("convert", StringComparison.OrdinalIgnoreCase) >= 0
                ? "Expand the original number using powers of its base to get its base-10 value. For another target base, repeatedly divide by that base and read the remainders from bottom to top."
                : "Check the base of each number. Use place values to calculate in a common base, then express the result in the requested base. When carrying or borrowing, use the base value.";
            return method + (string.IsNullOrWhiteSpace(q.CommonMistake) ? "" : " Common mistake to avoid: " + q.CommonMistake);
        }

        private static readonly Dictionary<string, string> WorkedSolutions = new Dictionary<string, string>
        {
            { "Convert 1101₂ to base 10.", "1101₂ = 1×2³ + 1×2² + 0×2¹ + 1×2⁰ = 8 + 4 + 0 + 1 = 13. Binary place values are powers of 2." },
            { "Convert 10110₂ to base 10.", "10110₂ = 1×16 + 0×8 + 1×4 + 1×2 + 0×1 = 22. Include the place of every digit, including zeros." },
            { "Convert 25₁₀ to base 2.", "25 = 16 + 8 + 1. In the places 16, 8, 4, 2, 1, the digits are 1, 1, 0, 0, 1, giving 11001₂." },
            { "Convert 100101₂ to base 10.", "100101₂ = 32 + 4 + 1 = 37. The rightmost digit has place value 2⁰ = 1." },
            { "Add 1011₂ + 110₂. Give the answer in base 2.", "1011₂ = 11 and 110₂ = 6. Their sum is 17 = 16 + 1 = 10001₂. In binary, carry when a column reaches 2." },
            { "Subtract 10011₂ − 1101₂. Give the answer in base 2.", "10011₂ = 19 and 1101₂ = 13. 19 − 13 = 6 = 110₂. If subtracting in binary, each borrowed unit is worth 2 in the next column, not 10." },
            { "Convert 74₈ to base 10.", "74₈ = 7×8 + 4 = 60. The second place from the right is worth 8, not 10." },
            { "Convert 125₈ to base 10.", "125₈ = 1×8² + 2×8 + 5 = 64 + 16 + 5 = 85." },
            { "Convert 100₁₀ to base 8.", "100 ÷ 8 = 12 remainder 4; 12 ÷ 8 = 1 remainder 4; 1 ÷ 8 = 0 remainder 1. Read the remainders upward: 144₈." },
            { "Convert 111100₂ to base 8.", "Group binary digits in threes from the right: 111 100. 111₂ = 7 and 100₂ = 4, so the answer is 74₈." },
            { "Add 36₈ + 45₈. Give the answer in base 8.", "The units give 6 + 5 = 11₁₀ = 13₈: write 3 and carry 1. The next column gives 3 + 4 + 1 = 8₁₀ = 10₈: write 0 and carry 1. Result: 103₈." },
            { "Subtract 54₈ − 27₈ in base 8 without converting to base 10.", "Since 4 < 7, borrow one eight: the units become 4 + 8 = 12₁₀. 12 − 7 = 5; the eights column is now 4 − 2 = 2. Result: 25₈." },
            { "Convert 403₅ to base 10.", "403₅ = 4×5² + 0×5 + 3 = 100 + 0 + 3 = 103." },
            { "Convert 32₅ to base 10.", "32₅ = 3×5 + 2 = 17. Use powers of 5 for the place values." },
            { "Convert 59₁₀ to base 5.", "59 ÷ 5 = 11 remainder 4; 11 ÷ 5 = 2 remainder 1; 2 ÷ 5 = 0 remainder 2. Read the remainders upward: 214₅." },
            { "Add 24₅ + 13₅. Give the answer in base 5.", "Units: 4 + 3 = 7₁₀ = 12₅, so write 2 and carry 1. Fives: 2 + 1 + 1 = 4. Result: 42₅." },
            { "Multiply 3₅ × 4₅. Give the answer in base 5.", "3 × 4 = 12₁₀. 12 = 2×5 + 2, so the product is 22₅. A digit in base 5 must be below 5." },
            { "Subtract 203₅ − 44₅. Give the answer in base 5.", "Borrow across the zero: 203₅ becomes 1 twenty-five, 4 fives and 8 units. Then 8 − 4 = 4, 4 − 4 = 0, and 1 − 0 = 1. Result: 104₅." },
            { "Convert 1101₂ to base 5.", "1101₂ = 8 + 4 + 1 = 13₁₀. Then 13 = 2×5 + 3, so the answer is 23₅." },
            { "Convert 34₅ to base 2.", "34₅ = 3×5 + 4 = 19₁₀. 19 = 16 + 2 + 1, giving 10011₂." },
            { "Convert 52₈ to base 5.", "52₈ = 5×8 + 2 = 42₁₀. 42 = 1×25 + 3×5 + 2, giving 132₅." },
            { "Express 110101₂ in base 8.", "Group in threes from the right: 110 101. 110₂ = 6 and 101₂ = 5, so the result is 65₈." },
            { "Find the value of n if 123ₙ = 38₁₀.", "Write n² + 2n + 3 = 38. Then n² + 2n − 35 = (n + 7)(n − 5) = 0. The valid base is n = 5; −7 is invalid, and the base must exceed the largest digit, 3." },
            { "Calculate 34₅ + 111₂ and give the answer in base 8.", "34₅ = 19₁₀ and 111₂ = 7₁₀. Add in the same base: 19 + 7 = 26. Since 26 = 3×8 + 2, the answer is 32₈." }
        };

        public static int Save(QuizRun run)
        {
            EnsureReady();
            if (run.ResultId > 0) return run.ResultId;
            // The token makes a repeated final POST return the same saved attempt.
            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable))
            {
                using (var existing = new SqlCommand("SELECT Id FROM QuizAttempts WITH (UPDLOCK,HOLDLOCK) WHERE SubmissionToken = @token", connection, transaction))
                {
                    existing.Parameters.AddWithValue("@token", run.Token);
                    object id = existing.ExecuteScalar();
                    if (id != null) { transaction.Commit(); run.ResultId = Convert.ToInt32(id); return run.ResultId; }
                }
                int correct = run.Questions.Count(q => run.Answers.ContainsKey(q.Id) && IsCorrect(run.Answers[q.Id], q.CorrectAnswer));
                int duration = (int)Math.Max(0, ((run.DeadlineUtc.HasValue && DateTime.UtcNow > run.DeadlineUtc.Value ? run.DeadlineUtc.Value : DateTime.UtcNow) - run.StartedUtc).TotalSeconds);
                int attemptId;
                using (var cmd = new SqlCommand(@"INSERT INTO QuizAttempts(UserId,TopicId,QuizTitle,ScorePercent,Status,AttemptedAt,DurationSeconds,SubmissionToken)
                    OUTPUT INSERTED.Id VALUES(@user,@topic,@title,@score,'Completed',SYSUTCDATETIME(),@duration,@token)", connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@user", run.UserId); cmd.Parameters.AddWithValue("@topic", run.TopicId);
                    cmd.Parameters.AddWithValue("@title", run.Title); cmd.Parameters.AddWithValue("@score", (int)Math.Round(correct * 100.0 / run.Questions.Count));
                    cmd.Parameters.AddWithValue("@duration", duration); cmd.Parameters.AddWithValue("@token", run.Token);
                    attemptId = Convert.ToInt32(cmd.ExecuteScalar());
                }
                for (int i = 0; i < run.Questions.Count; i++)
                {
                    var q = run.Questions[i];
                    string answer; run.Answers.TryGetValue(q.Id, out answer);
                    using (var cmd = new SqlCommand(@"INSERT INTO QuestionResponses(AttemptId,QuestionId,IsCorrect,SubmittedAnswer,QuestionTextSnapshot,CorrectAnswerSnapshot,ExplanationSnapshot,QuestionOrder)
                        VALUES(@attempt,@question,@correct,@answer,@text,@expected,@explanation,@order)", connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@attempt", attemptId); cmd.Parameters.AddWithValue("@question", q.Id);
                        cmd.Parameters.AddWithValue("@correct", answer != null && IsCorrect(answer, q.CorrectAnswer));
                        cmd.Parameters.AddWithValue("@answer", answer == null ? (object)DBNull.Value : answer);
                        cmd.Parameters.AddWithValue("@text", q.Text); cmd.Parameters.AddWithValue("@expected", q.CorrectAnswer);
                        cmd.Parameters.AddWithValue("@explanation", q.Explanation); cmd.Parameters.AddWithValue("@order", i);
                        cmd.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
                run.ResultId = attemptId;
                return attemptId;
            }
        }

        public static QuizResultRecord FindResult(int userId, int attemptId)
        {
            EnsureReady();
            var result = Db.QueryOne("SELECT * FROM QuizAttempts WHERE Id = @p0 AND UserId = @p1", r => new QuizResultRecord
            {
                Id = r.Int("Id"), TopicId = r.Int("TopicId"), Title = r.StrOrEmpty("QuizTitle"), Score = r.Int("ScorePercent"),
                AttemptedAt = r.Date("AttemptedAt"), DurationSeconds = r.IntOrNull("DurationSeconds")
            }, attemptId, userId);
            if (result == null) return null;
            result.Answers = Db.Query(@"SELECT r.*,q.QuestionText,q.CorrectAnswer,q.CommonMistake FROM QuestionResponses r
                JOIN Questions q ON q.Id=r.QuestionId WHERE r.AttemptId=@p0 ORDER BY COALESCE(r.QuestionOrder,r.Id),r.Id", r => new QuizReviewAnswer
            {
                Question = r.Str("QuestionTextSnapshot") ?? r.StrOrEmpty("QuestionText"),
                Submitted = r.Str("SubmittedAnswer"), Correct = r.Str("CorrectAnswerSnapshot") ?? r.StrOrEmpty("CorrectAnswer"),
                Explanation = r.Str("ExplanationSnapshot") ?? Explain(new Question { QuestionText = r.StrOrEmpty("QuestionText"), CommonMistake = r.Str("CommonMistake") }),
                IsCorrect = r.Bool("IsCorrect")
            }, attemptId);
            return result;
        }
    }

    public class QuizPageBase : PupilPageBase
    {
        public string QuizFormToken { get; private set; }
        protected bool InvalidQuizPost { get; private set; }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Blocked) return;
            ViewStateUserKey = "quiz-" + UserId;
            string tokenKey = "MantapBases.QuizFormToken." + UserId;
            QuizFormToken = Session[tokenKey] as string;
            if (QuizFormToken == null) { QuizFormToken = Guid.NewGuid().ToString("N"); Session[tokenKey] = QuizFormToken; }
            InvalidQuizPost = Request.HttpMethod == "POST" && FormValue("QuizFormToken") != QuizFormToken;
            if (InvalidQuizPost) { Response.StatusCode = 400; Response.TrySkipIisCustomErrors = true; return; }
            QuizData.EnsureReady();
        }

        protected override void Render(System.Web.UI.HtmlTextWriter writer)
        {
            if (InvalidQuizPost)
            {
                writer.Write("<!doctype html><html lang=\"en\"><title>Form expired</title><body><h1>This form has expired.</h1><p>Reload the quiz page and try again.</p><a href=\"AttemptQuiz.aspx\">Back to quiz selection</a></body></html>");
                return;
            }
            base.Render(writer);
        }
    }
}
