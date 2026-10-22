using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace MantapBasesWebForm
{
    public class TablePreviewVm
    {
        public string Name { get; set; }
        public string[] Headers { get; set; }
        public List<string[]> Rows { get; set; }
        public int Total { get; set; }

        public TablePreviewVm()
        {
            Name = "";
            Headers = new string[0];
            Rows = new List<string[]>();
        }
    }

    public class SettingsError
    {
        public string Tab;
        public string Message;

        public SettingsError(string tab, string message)
        {
            Tab = tab;
            Message = message;
        }
    }

    public partial class SettingsPage : PageBase
    {
        protected static readonly string[] TableNames =
            { "Users", "Topics", "Questions", "QuizAttempts", "QuestionResponses", "Settings" };

        private static readonly string[] Tabs = { "general", "learning", "access", "dashboard", "data" };
        private const int PreviewRows = 25;

        protected SiteSettings Input = new SiteSettings();
        protected string ActiveTab = "general";
        protected List<string> FormErrors = new List<string>();

        // ----- Data tab -----
        protected Dictionary<string, int> Counts = new Dictionary<string, int>();
        protected TablePreviewVm Preview;
        protected bool DemoDataEnabled;
        protected string DatabaseName = "";
        protected string ServerName = "";
        protected string FrameworkText = "";
        protected string EnvironmentName = "";
        protected string ServerTime = "";

        // =====================================================
        // Page load: downloads (?report=1, ?export=Users) or the normal page
        // =====================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "settings";
            Master.PageHeading = "Settings";

            if (Request.QueryString["report"] != null)
            {
                SendReport();
                return;
            }
            if (Request.QueryString["export"] != null)
            {
                SendExport(Request.QueryString["export"]);
                return;
            }

            if (!IsPostBack)
            {
                LoadFlash();
                Input = SettingsService.Get();
                ActiveTab = CleanTab(Request.QueryString["tab"]);
                if (ActiveTab == "data") LoadDataTab(Request.QueryString["table"]);
            }

            phData.Visible = ActiveTab == "data";
        }

        // =====================================================
        // Save settings
        // =====================================================
        protected void lnkSave_Click(object sender, EventArgs e)
        {
            bool numbersOk;
            Input = ReadInput(out numbersOk);
            string postedTab = FormValue("activeTab");

            List<SettingsError> errors = Validate(Input);
            if (!numbersOk)
                errors.Insert(0, new SettingsError("general", "One or more values are not valid numbers."));

            if (errors.Count > 0)
            {
                FormErrors = errors.Select(x => x.Message).ToList();
                ActiveTab = errors[0].Tab;
                phData.Visible = false;
                return;
            }

            SettingsService.Save(Input);
            Flash.Set("Success", "Settings saved. The changes apply across the portal straight away.");
            Go("~/Settings.aspx?tab=" + CleanTab(postedTab));
        }

        // =====================================================
        // Data tools
        // =====================================================
        protected void lnkClearAttempts_Click(object sender, EventArgs e)
        {
            int n = Db.Count("SELECT COUNT(*) FROM QuizAttempts");
            Db.Execute("DELETE FROM QuizAttempts");      // answers are removed by the database cascade
            SettingsService.SetRaw(SettingsService.DemoDataKey, "false");

            Flash.Set("Success", "Deleted " + n + " quiz attempts. Demo data will not be recreated when the app starts.");
            Go("~/Settings.aspx?tab=data");
        }

        protected void lnkRemoveDemoStudents_Click(object sender, EventArgs e)
        {
            string[] names = DatabaseInitializer.DemoUsernames;
            string placeholders = string.Join(",", names.Select((name, i) => "@p" + i));
            int removed = Db.Execute("DELETE FROM Users WHERE Username IN (" + placeholders + ")", names.Cast<object>().ToArray());
            SettingsService.SetRaw(SettingsService.DemoDataKey, "false");

            Flash.Set("Success", "Removed " + removed + " demo students and their quiz attempts.");
            Go("~/Settings.aspx?tab=data");
        }

        protected void lnkRegenerate_Click(object sender, EventArgs e)
        {
            Db.Execute("DELETE FROM QuizAttempts");
            SettingsService.SetRaw(SettingsService.DemoDataKey, "true");
            DatabaseInitializer.SeedDemoActivity();

            Flash.Set("Success", "Demo quiz attempts were regenerated.");
            Go("~/Settings.aspx?tab=data");
        }

        // =====================================================
        // CSV downloads
        // =====================================================
        private void SendExport(string table)
        {
            if (table == null || !TableNames.Contains(table))
            {
                Response.StatusCode = 404;
                Response.End();
                return;
            }

            string[] headers;
            int total;
            List<string[]> rows = BuildTable(table, int.MaxValue, out headers, out total);

            var sb = new StringBuilder();
            sb.AppendLine(Util.CsvLine(headers));
            foreach (string[] row in rows) sb.AppendLine(Util.CsvLine(row));

            Util.SendCsv(Response, sb.ToString(),
                "mantapbases-" + table.ToLowerInvariant() + "-" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
        }

        private class TopicBrief
        {
            public int Id;
            public string Name;
        }

        private class QuestionBrief
        {
            public int TopicId;
            public string Difficulty;
        }

        private class TopicAttemptStat
        {
            public int TopicId;
            public int Count;
            public double Average;
        }

        private void SendReport()
        {
            SiteSettings site = SettingsService.Get();
            DateTime weekAgo = DateTime.UtcNow.AddDays(-7);

            int students = Db.Count("SELECT COUNT(*) FROM Users WHERE Role = 'pupil'");
            int newStudents = Db.Count("SELECT COUNT(*) FROM Users WHERE Role = 'pupil' AND CreatedAt >= @p0", weekAgo);

            List<TopicBrief> topics = Db.Query("SELECT Id, Name FROM Topics WHERE IsActive = 1 ORDER BY SortOrder",
                r => new TopicBrief { Id = r.Int("Id"), Name = r.StrOrEmpty("Name") });
            List<QuestionBrief> questions = Db.Query("SELECT TopicId, Difficulty FROM Questions WHERE IsActive = 1",
                r => new QuestionBrief { TopicId = r.Int("TopicId"), Difficulty = r.StrOrEmpty("Difficulty") });

            int attempts = Db.Count("SELECT COUNT(*) FROM QuizAttempts");
            double avg = attempts == 0 ? 0 : Db.Average("SELECT AVG(CAST(ScorePercent AS float)) FROM QuizAttempts");

            List<TopicAttemptStat> perTopic = Db.Query(
                "SELECT TopicId, COUNT(*) AS Cnt, AVG(CAST(ScorePercent AS float)) AS Avg FROM QuizAttempts GROUP BY TopicId",
                r => new TopicAttemptStat { TopicId = r.Int("TopicId"), Count = r.Int("Cnt"), Average = r.Dbl("Avg") });

            var sb = new StringBuilder();
            Action<string[]> line = cells => sb.AppendLine(Util.CsvLine(cells));

            line(new[] { "MantapBases summary report" });
            line(new[] { "School", site.SchoolName });
            line(new[] { "Curriculum", site.CurriculumLabel });
            line(new[] { "Academic year", site.AcademicYear });
            line(new[] { "Generated", DateTime.Now.ToString("yyyy-MM-dd HH:mm") });
            line(new string[0]);
            line(new[] { "Metric", "Value" });
            line(new[] { "Registered students", students.ToString() });
            line(new[] { "New students (last 7 days)", newStudents.ToString() });
            line(new[] { "Active modules", topics.Count.ToString() });
            line(new[] { "Active questions", questions.Count.ToString() });
            line(new[] { "  Easy", questions.Count(q => q.Difficulty == "Easy").ToString() });
            line(new[] { "  Medium", questions.Count(q => q.Difficulty == "Medium").ToString() });
            line(new[] { "  HOTS", questions.Count(q => q.Difficulty == "HOTS").ToString() });
            line(new[] { "Quiz attempts", attempts.ToString() });
            line(new[] { "Average mastery (%)", Util.Invariant(avg, "0.0") });
            line(new[] { "Target mastery (%)", site.TargetMastery.ToString() });
            line(new string[0]);
            line(new[] { "Topic", "Active questions", "Quiz attempts", "Average score (%)" });
            foreach (TopicBrief t in topics)
            {
                TopicAttemptStat stat = perTopic.FirstOrDefault(p => p.TopicId == t.Id);
                line(new[]
                {
                    t.Name,
                    questions.Count(q => q.TopicId == t.Id).ToString(),
                    (stat == null ? 0 : stat.Count).ToString(),
                    stat == null ? "" : Util.Invariant(stat.Average, "0.0")
                });
            }

            Util.SendCsv(Response, sb.ToString(), "mantapbases-report-" + DateTime.Now.ToString("yyyyMMdd") + ".csv");
        }

        // =====================================================
        // Helpers
        // =====================================================
        private static string CleanTab(string tab)
        {
            return tab != null && Tabs.Contains(tab) ? tab : "general";
        }

        private int ParseInt(string name, ref bool ok)
        {
            int value;
            if (int.TryParse(FormValue(name).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                return value;
            ok = false;
            return 0;
        }

        // Reads the settings fields that were posted from the form
        private SiteSettings ReadInput(out bool numbersOk)
        {
            bool ok = true;
            var s = new SiteSettings();

            s.SchoolName = FormValue("Input.SchoolName");
            s.PortalSubtitle = FormValue("Input.PortalSubtitle");
            s.CurriculumLabel = FormValue("Input.CurriculumLabel");
            s.AcademicYear = FormValue("Input.AcademicYear");
            s.SupportEmail = FormValue("Input.SupportEmail");

            s.TargetMastery = ParseInt("Input.TargetMastery", ref ok);
            s.PassMark = ParseInt("Input.PassMark", ref ok);
            s.QuestionsPerQuiz = ParseInt("Input.QuestionsPerQuiz", ref ok);
            s.TimeLimitMinutes = ParseInt("Input.TimeLimitMinutes", ref ok);
            s.MaxAttempts = ParseInt("Input.MaxAttempts", ref ok);
            s.ShuffleQuestions = FormValue("Input.ShuffleQuestions").Contains("true");
            s.ShowAnswersAfterQuiz = FormValue("Input.ShowAnswersAfterQuiz").Contains("true");
            s.AlertPassRate = ParseInt("Input.AlertPassRate", ref ok);
            s.AlertMinResponses = ParseInt("Input.AlertMinResponses", ref ok);

            s.AllowRegistration = FormValue("Input.AllowRegistration").Contains("true");
            s.AllowedEmailDomain = FormValue("Input.AllowedEmailDomain");
            s.MinPasswordLength = ParseInt("Input.MinPasswordLength", ref ok);
            s.SessionTimeoutMinutes = ParseInt("Input.SessionTimeoutMinutes", ref ok);

            s.RecentRows = ParseInt("Input.RecentRows", ref ok);
            s.ShowTeachingTips = FormValue("Input.ShowTeachingTips").Contains("true");
            s.TeachingTip = FormValue("Input.TeachingTip");

            numbersOk = ok;
            return s;
        }

        private void LoadDataTab(string table)
        {
            Counts = new Dictionary<string, int>();
            foreach (string name in TableNames)
                Counts[name] = Db.Count("SELECT COUNT(*) FROM [" + name + "]");

            DemoDataEnabled = SettingsService.GetRaw(SettingsService.DemoDataKey) != "false";

            var csb = new SqlConnectionStringBuilder(Db.ConnectionString);
            DatabaseName = csb.InitialCatalog;
            ServerName = csb.DataSource;
            FrameworkText = ".NET Framework " + Environment.Version;
            EnvironmentName = HttpContext.Current.IsDebuggingEnabled ? "Development" : "Production";
            ServerTime = DateTime.Now.ToString("d MMM yyyy, HH:mm");

            if (table != null && TableNames.Contains(table))
            {
                string[] headers;
                int total;
                List<string[]> rows = BuildTable(table, PreviewRows, out headers, out total);
                Preview = new TablePreviewVm { Name = table, Headers = headers, Rows = rows, Total = total };
            }
        }

        private static string D(DateTime d)
        {
            return d.ToString("yyyy-MM-dd HH:mm");
        }

        private static string B(bool b)
        {
            return b ? "Yes" : "No";
        }

        private static List<string[]> BuildTable(string table, int take, out string[] headers, out int total)
        {
            total = Db.Count("SELECT COUNT(*) FROM [" + (TableNames.Contains(table) ? table : "Settings") + "]");

            switch (table)
            {
                case "Users":
                    headers = new[] { "Id", "Username", "Email", "Full name", "School / class", "Role", "Created (UTC)" };
                    return Db.Query(
                        "SELECT TOP (@p0) Id, Username, Email, FullName, School, Role, CreatedAt FROM Users ORDER BY Id",
                        r => new[]
                        {
                            r.Int("Id").ToString(), r.StrOrEmpty("Username"), r.StrOrEmpty("Email"),
                            r.StrOrEmpty("FullName"), r.StrOrEmpty("School"), r.StrOrEmpty("Role"), D(r.Date("CreatedAt"))
                        }, take);

                case "Topics":
                    headers = new[] { "Id", "Name", "Badge", "Base", "Order", "Active" };
                    return Db.Query(
                        "SELECT TOP (@p0) Id, Name, BadgeLabel, BaseNumber, SortOrder, IsActive FROM Topics ORDER BY SortOrder",
                        r =>
                        {
                            int? baseNumber = r.IntOrNull("BaseNumber");
                            return new[]
                            {
                                r.Int("Id").ToString(), r.StrOrEmpty("Name"), r.StrOrEmpty("BadgeLabel"),
                                baseNumber.HasValue ? baseNumber.Value.ToString() : "", r.Int("SortOrder").ToString(), B(r.Bool("IsActive"))
                            };
                        }, take);

                case "Questions":
                    headers = new[] { "Id", "Code", "Topic", "Question", "Answer", "Level", "Active" };
                    return Db.Query(
                        @"SELECT TOP (@p0) q.Id, q.Code, t.Name AS Topic, q.QuestionText, q.CorrectAnswer, q.Difficulty, q.IsActive
                          FROM Questions q LEFT JOIN Topics t ON t.Id = q.TopicId ORDER BY q.Code",
                        r => new[]
                        {
                            r.Int("Id").ToString(), r.StrOrEmpty("Code"), r.StrOrEmpty("Topic"), r.StrOrEmpty("QuestionText"),
                            r.StrOrEmpty("CorrectAnswer"), r.StrOrEmpty("Difficulty"), B(r.Bool("IsActive"))
                        }, take);

                case "QuizAttempts":
                    headers = new[] { "Id", "Student", "Topic", "Quiz", "Score (%)", "Status", "Attempted (UTC)" };
                    return Db.Query(
                        @"SELECT TOP (@p0) a.Id, u.FullName AS Student, t.Name AS Topic, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt
                          FROM QuizAttempts a
                          LEFT JOIN Users u ON u.Id = a.UserId
                          LEFT JOIN Topics t ON t.Id = a.TopicId
                          ORDER BY a.AttemptedAt DESC",
                        r => new[]
                        {
                            r.Int("Id").ToString(), r.StrOrEmpty("Student"), r.StrOrEmpty("Topic"), r.StrOrEmpty("QuizTitle"),
                            r.Int("ScorePercent").ToString(), r.StrOrEmpty("Status"), D(r.Date("AttemptedAt"))
                        }, take);

                case "QuestionResponses":
                    headers = new[] { "Id", "Attempt Id", "Question Id", "Correct" };
                    return Db.Query(
                        "SELECT TOP (@p0) Id, AttemptId, QuestionId, IsCorrect FROM QuestionResponses ORDER BY Id DESC",
                        r => new[]
                        {
                            r.Int("Id").ToString(), r.Int("AttemptId").ToString(), r.Int("QuestionId").ToString(), B(r.Bool("IsCorrect"))
                        }, take);

                default:
                    headers = new[] { "Setting", "Value", "Updated (UTC)" };
                    return Db.Query(
                        "SELECT TOP (@p0) [Key], [Value], UpdatedAt FROM Settings ORDER BY [Key]",
                        r => new[] { r.StrOrEmpty("Key"), r.StrOrEmpty("Value"), D(r.Date("UpdatedAt")) }, take);
            }
        }

        // Normalises the values and returns every problem found, with the tab it belongs to
        private static List<SettingsError> Validate(SiteSettings s)
        {
            var errors = new List<SettingsError>();

            s.PortalSubtitle = (s.PortalSubtitle ?? "").Trim();
            s.SchoolName = (s.SchoolName ?? "").Trim();
            s.CurriculumLabel = (s.CurriculumLabel ?? "").Trim();
            s.AcademicYear = (s.AcademicYear ?? "").Trim();
            s.SupportEmail = (s.SupportEmail ?? "").Trim().ToLowerInvariant();
            s.AllowedEmailDomain = (s.AllowedEmailDomain ?? "").Trim().TrimStart('@').ToLowerInvariant();
            s.TeachingTip = (s.TeachingTip ?? "").Trim();

            Action<string, int, int, string> text = (value, min, max, label) =>
            {
                if (value.Length < min || value.Length > max)
                    errors.Add(new SettingsError("general", label + " must be between " + min + " and " + max + " characters."));
            };
            Action<int, int, int, string, string> range = (value, min, max, tab, label) =>
            {
                if (value < min || value > max)
                    errors.Add(new SettingsError(tab, label + " must be between " + min + " and " + max + "."));
            };

            // General
            text(s.PortalSubtitle, 2, 40, "Portal subtitle");
            text(s.SchoolName, 2, 100, "School name");
            text(s.CurriculumLabel, 2, 30, "Curriculum label");
            if (!Regex.IsMatch(s.AcademicYear, @"^\d{4}(/\d{4})?$"))
                errors.Add(new SettingsError("general", "Academic year must look like 2026 or 2026/2027."));
            if (s.SupportEmail.Length > 0 && (!Regex.IsMatch(s.SupportEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || s.SupportEmail.Length > 100))
                errors.Add(new SettingsError("general", "Support email must be a valid email address."));

            // Learning
            range(s.TargetMastery, 1, 100, "learning", "Target mastery");
            range(s.PassMark, 1, 100, "learning", "Pass mark");
            range(s.QuestionsPerQuiz, 3, 50, "learning", "Questions per quiz");
            range(s.TimeLimitMinutes, 0, 180, "learning", "Time limit");
            range(s.MaxAttempts, 0, 20, "learning", "Attempts allowed");
            range(s.AlertPassRate, 1, 100, "learning", "Alert pass rate");
            range(s.AlertMinResponses, 1, 500, "learning", "Minimum answers for an alert");

            // Access
            range(s.MinPasswordLength, 6, 32, "access", "Minimum password length");
            range(s.SessionTimeoutMinutes, 5, 1440, "access", "Sign-out time");
            if (s.AllowedEmailDomain.Length > 0 &&
                !Regex.IsMatch(s.AllowedEmailDomain, @"^[a-z0-9]([a-z0-9-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9-]*[a-z0-9])?)+$"))
                errors.Add(new SettingsError("access", "Email domain must look like school.edu.my (without the @)."));

            // Dashboard
            range(s.RecentRows, 3, 20, "dashboard", "Rows in recent activity");
            if (s.TeachingTip.Length > 300)
                errors.Add(new SettingsError("dashboard", "Teaching tip must be 300 characters or fewer."));

            return errors;
        }
    }
}
