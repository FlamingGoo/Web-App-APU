using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MantapBasesWebForm
{
    // ---------- View models used by the dashboard ----------
    public class TopicMasteryVm
    {
        public string Name { get; set; }
        public string BadgeLabel { get; set; }
        public string BadgeClass { get; set; }
        public double Percent { get; set; }
        public bool HasData { get; set; }
        public int ActiveQuestions { get; set; }
        public string Level { get; set; }
        public string Color { get; set; }          // green, purple, orange, red, muted

        public string FillClass { get { return "fill-" + Color; } }
        public string TextClass { get { return "text-" + Color; } }
        public string PercentClass { get { return Color == "red" ? "text-red" : ""; } }
        public string WidthCss
        {
            get { return HasData ? Percent.ToString("0.0", CultureInfo.InvariantCulture) + "%" : "0%"; }
        }
    }

    public class RecentAttemptVm
    {
        public string StudentName { get; set; }
        public string Initials { get; set; }
        public string ClassName { get; set; }
        public string AvatarClass { get; set; }
        public string QuizTitle { get; set; }
        public string PillClass { get; set; }
        public int Score { get; set; }
        public string ScoreLabel { get; set; }
        public string ScoreBadgeClass { get; set; }
        public string StatusKey { get; set; }      // completed or pending
        public string StatusText { get; set; }
        public string StatusIconClass { get; set; }
        public string TimeAgo { get; set; }
    }

    public class AlertQuestionVm
    {
        public string Code { get; set; }
        public string Text { get; set; }
        public string Difficulty { get; set; }
        public string CommonMistake { get; set; }
        public int PassRate { get; set; }
        public int ErrorRate { get; set; }
        public int StudentsWrong { get; set; }
    }

    public partial class AdminDashboardPage : PageBase
    {
        // ---------- Signed-in user (top bar and profile popup) ----------
        protected string DisplayName = "";
        protected string FirstName = "";
        protected string Initials = "";
        protected string Username = "";
        protected string Email = "";
        protected string RoleLabel = "";
        protected string JoinedOn = "";

        protected string EditFullName = "";
        protected string EditEmail = "";
        protected string EditSchool = "";

        protected string ProfileMessage = "";
        protected string ProfileError = "";
        protected string OpenTab = "";

        // ---------- Dashboard data (all read from the database) ----------
        protected double TargetMastery = 70.0;     // from Settings
        protected string CurriculumLabel = "SPM 2025";
        protected bool ShowTips = true;
        protected string TipText = "";
        protected int MinPasswordLength = 8;

        protected int TotalStudents;
        protected int NewStudentsThisWeek;
        protected int ClassCount;

        protected int ModuleCount;
        protected string ModuleBases = "";
        protected int CoveragePercent;

        protected int TotalQuestions;
        protected int EasyCount;
        protected int MediumCount;
        protected int HotsCount;

        protected int TotalAttempts;
        protected double AverageMastery;
        protected bool HasTrend;
        protected double MasteryTrend;

        protected List<TopicMasteryVm> TopicCards = new List<TopicMasteryVm>();
        protected List<RecentAttemptVm> RecentAttempts = new List<RecentAttemptVm>();
        protected AlertQuestionVm AlertQuestion;

        private AppUser _user;

        private class QuestionBrief
        {
            public int TopicId;
            public string Difficulty;
        }

        private class QuestionStat
        {
            public int QuestionId;
            public int Total;
            public int Correct;
        }

        // =====================================================
        // Page load (runs on every request)
        // =====================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "dashboard";
            Master.CustomTopbar = true;

            _user = AppUser.FindById(Auth.CurrentUserId);
            if (_user == null)
            {
                Auth.SignOut();
                Go("~/LoginPage.aspx");
                return;
            }

            FillDisplay(_user);
            if (!IsPostBack)
            {
                FillEdit(_user);
                string message = Flash.Take("ProfileMessage");
                if (message != null)
                {
                    ProfileMessage = message;
                    OpenTab = Flash.Take("ProfileTab") ?? "profile";
                }
            }

            LoadDashboard();
        }

        // =====================================================
        // Save profile
        // =====================================================
        protected void lnkSaveProfile_Click(object sender, EventArgs e)
        {
            if (_user == null) return;

            EditFullName = FormValue("EditFullName").Trim();
            EditEmail = FormValue("EditEmail").Trim();
            EditSchool = FormValue("EditSchool").Trim();

            string error = null;
            if (EditFullName.Length < 2 || EditFullName.Length > 100)
                error = "Please enter your full name.";
            else if (!Regex.IsMatch(EditEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || EditEmail.Length > 100)
                error = "Please enter a valid email address.";
            else if (EditSchool.Length < 2 || EditSchool.Length > 150)
                error = "Please enter your school or organisation.";
            else if (Db.Count("SELECT COUNT(*) FROM Users WHERE Email = @p0 AND Id <> @p1", EditEmail, _user.Id) > 0)
                error = "That email is already used by another account.";

            if (error == null)
            {
                try
                {
                    Db.Execute("UPDATE Users SET FullName = @p0, Email = @p1, School = @p2 WHERE Id = @p3",
                        EditFullName, EditEmail, EditSchool, _user.Id);
                }
                catch (SqlException)
                {
                    error = "That email is already used by another account.";
                }
            }

            if (error != null)
            {
                ProfileError = error;
                OpenTab = "profile";
                return;
            }

            _user.FullName = EditFullName;
            _user.Email = EditEmail;
            _user.School = EditSchool;
            Auth.Reissue(_user);

            Flash.Set("ProfileMessage", "Profile updated successfully.");
            Flash.Set("ProfileTab", "profile");
            Go("~/AdminDashboard.aspx");
        }

        // =====================================================
        // Change password
        // =====================================================
        protected void lnkChangePassword_Click(object sender, EventArgs e)
        {
            if (_user == null) return;

            string current = FormValue("CurrentPassword");
            string next = FormValue("NewPassword");
            string confirm = FormValue("ConfirmNewPassword");

            bool currentOk = Auth.VerifyPassword(_user.PasswordHash, current);
            int minLen = SettingsService.Get().MinPasswordLength;

            string error = null;
            if (!currentOk) error = "Your current password is incorrect.";
            else if (next.Length < minLen) error = "New password must be at least " + minLen + " characters.";
            else if (next != confirm) error = "New passwords do not match.";
            else if (next == current) error = "New password must be different from your current password.";

            if (error != null)
            {
                ProfileError = error;
                OpenTab = "security";
                return;
            }

            Db.Execute("UPDATE Users SET PasswordHash = @p0 WHERE Id = @p1", Auth.HashPassword(next), _user.Id);

            Flash.Set("ProfileMessage", "Password changed successfully.");
            Flash.Set("ProfileTab", "security");
            Go("~/AdminDashboard.aspx");
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Auth.SignOut();
            Go("~/Default.aspx");
        }

        // =====================================================
        // Dashboard queries
        // =====================================================
        private void LoadDashboard()
        {
            SiteSettings site = SettingsService.Get();
            TargetMastery = site.TargetMastery;
            CurriculumLabel = site.CurriculumLabel;
            ShowTips = site.ShowTeachingTips;
            TipText = site.TeachingTip;
            MinPasswordLength = site.MinPasswordLength;

            DateTime now = DateTime.UtcNow;
            DateTime weekAgo = now.AddDays(-7);
            DateTime twoWeeksAgo = now.AddDays(-14);

            // ----- Students -----
            TotalStudents = Db.Count("SELECT COUNT(*) FROM Users WHERE Role = 'pupil'");
            NewStudentsThisWeek = Db.Count("SELECT COUNT(*) FROM Users WHERE Role = 'pupil' AND CreatedAt >= @p0", weekAgo);
            ClassCount = Db.Count(
                "SELECT COUNT(DISTINCT School) FROM Users WHERE Role = 'pupil' AND School IS NOT NULL AND School <> ''");

            // ----- Modules (topics) -----
            List<Topic> topics = Db.Query("SELECT * FROM Topics WHERE IsActive = 1 ORDER BY SortOrder", Topic.FromRecord);
            ModuleCount = topics.Count;
            List<int> bases = topics.Where(t => t.BaseNumber.HasValue)
                                    .Select(t => t.BaseNumber.Value)
                                    .Distinct().OrderBy(b => b).ToList();
            ModuleBases = FormatBases(bases);

            // ----- Question bank -----
            List<QuestionBrief> qs = Db.Query("SELECT TopicId, Difficulty FROM Questions WHERE IsActive = 1",
                r => new QuestionBrief { TopicId = r.Int("TopicId"), Difficulty = r.StrOrEmpty("Difficulty") });

            TotalQuestions = qs.Count;
            EasyCount = qs.Count(q => q.Difficulty == "Easy");
            MediumCount = qs.Count(q => q.Difficulty == "Medium");
            HotsCount = qs.Count(q => q.Difficulty == "HOTS");

            int topicsWithQuestions = topics.Count(t => qs.Any(q => q.TopicId == t.Id));
            CoveragePercent = topics.Count == 0 ? 0 : (int)Math.Round(100.0 * topicsWithQuestions / topics.Count);

            // ----- Quiz attempts -----
            TotalAttempts = Db.Count("SELECT COUNT(*) FROM QuizAttempts");
            AverageMastery = TotalAttempts == 0
                ? 0
                : Math.Round(Db.Average("SELECT AVG(CAST(ScorePercent AS float)) FROM QuizAttempts"), 1);

            int thisWeekCount = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE AttemptedAt >= @p0", weekAgo);
            int lastWeekCount = Db.Count(
                "SELECT COUNT(*) FROM QuizAttempts WHERE AttemptedAt >= @p0 AND AttemptedAt < @p1", twoWeeksAgo, weekAgo);
            if (thisWeekCount > 0 && lastWeekCount > 0)
            {
                double thisWeek = Db.Average(
                    "SELECT AVG(CAST(ScorePercent AS float)) FROM QuizAttempts WHERE AttemptedAt >= @p0", weekAgo);
                double lastWeek = Db.Average(
                    "SELECT AVG(CAST(ScorePercent AS float)) FROM QuizAttempts WHERE AttemptedAt >= @p0 AND AttemptedAt < @p1",
                    twoWeeksAgo, weekAgo);
                MasteryTrend = Math.Round(thisWeek - lastWeek, 1);
                HasTrend = true;
            }

            // ----- Mastery per topic -----
            var perTopic = new Dictionary<int, double>();
            foreach (var row in Db.Query(
                "SELECT TopicId, AVG(CAST(ScorePercent AS float)) AS Avg FROM QuizAttempts GROUP BY TopicId",
                r => new KeyValuePair<int, double>(r.Int("TopicId"), r.Dbl("Avg"))))
            {
                perTopic[row.Key] = row.Value;
            }

            TopicCards = new List<TopicMasteryVm>();
            foreach (Topic t in topics)
            {
                double average;
                bool hasData = perTopic.TryGetValue(t.Id, out average);
                double pct = hasData ? Math.Round(average, 1) : 0;

                string label = "No attempts yet";
                string color = "muted";
                if (hasData) MasteryLevel(pct, out label, out color);

                TopicCards.Add(new TopicMasteryVm
                {
                    Name = t.Name,
                    BadgeLabel = t.BadgeLabel,
                    BadgeClass = t.BadgeClass,
                    Percent = pct,
                    HasData = hasData,
                    ActiveQuestions = qs.Count(q => q.TopicId == t.Id),
                    Level = label,
                    Color = color
                });
            }

            // ----- Latest quiz activity -----
            string[] avatarClasses = { "avatar-green", "avatar-purple", "avatar-orange", "avatar-teal" };
            string[] pillClasses = { "pill-blue", "pill-indigo", "pill-gold", "pill-cyan" };

            RecentAttempts = Db.Query(
                @"SELECT TOP (@p0) a.UserId, a.TopicId, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt,
                         u.FullName, u.School
                  FROM QuizAttempts a
                  LEFT JOIN Users u ON u.Id = a.UserId
                  ORDER BY a.AttemptedAt DESC",
                r =>
                {
                    int score = r.Int("ScorePercent");
                    string scoreLabel, scoreClass;
                    ScoreBadge(score, out scoreLabel, out scoreClass);
                    bool pending = r.Str("Status") == "Pending Review";
                    string studentName = r.Str("FullName") ?? "Unknown student";
                    string school = r.Str("School");

                    return new RecentAttemptVm
                    {
                        StudentName = studentName,
                        Initials = Util.Initials(studentName, "?"),
                        ClassName = string.IsNullOrWhiteSpace(school) ? "—" : school,
                        AvatarClass = avatarClasses[r.Int("UserId") % avatarClasses.Length],
                        QuizTitle = r.StrOrEmpty("QuizTitle"),
                        PillClass = pillClasses[r.Int("TopicId") % pillClasses.Length],
                        Score = score,
                        ScoreLabel = scoreLabel,
                        ScoreBadgeClass = scoreClass,
                        StatusKey = pending ? "pending" : "completed",
                        StatusText = pending ? "⏳ In Review" : "✓ Completed",
                        StatusIconClass = pending ? "icon-time" : "icon-check",
                        TimeAgo = Util.TimeAgo(r.Date("AttemptedAt"))
                    };
                },
                site.RecentRows);

            // ----- Question with the lowest pass rate -----
            List<QuestionStat> stats = Db.Query(
                @"SELECT QuestionId, COUNT(*) AS Total, SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END) AS Correct
                  FROM QuestionResponses GROUP BY QuestionId",
                r => new QuestionStat { QuestionId = r.Int("QuestionId"), Total = r.Int("Total"), Correct = r.Int("Correct") });

            QuestionStat worst = stats
                .Where(s => s.Total >= site.AlertMinResponses && 100.0 * s.Correct / s.Total <= site.AlertPassRate)
                .OrderBy(s => (double)s.Correct / s.Total)
                .FirstOrDefault();

            AlertQuestion = null;
            if (worst != null)
            {
                Question q = Question.FindById(worst.QuestionId);
                if (q != null)
                {
                    int studentsWrong = Db.Count(
                        @"SELECT COUNT(DISTINCT a.UserId)
                          FROM QuestionResponses r
                          JOIN QuizAttempts a ON a.Id = r.AttemptId
                          WHERE r.QuestionId = @p0 AND r.IsCorrect = 0", q.Id);

                    int pass = (int)Math.Round(100.0 * worst.Correct / worst.Total);
                    AlertQuestion = new AlertQuestionVm
                    {
                        Code = q.Code,
                        Text = q.QuestionText,
                        Difficulty = q.Difficulty,
                        CommonMistake = string.IsNullOrWhiteSpace(q.CommonMistake)
                            ? "No common-mistake note has been recorded for this question yet."
                            : q.CommonMistake,
                        PassRate = pass,
                        ErrorRate = 100 - pass,
                        StudentsWrong = studentsWrong
                    };
                }
            }
        }

        // =====================================================
        // Helpers
        // =====================================================
        private static void MasteryLevel(double pct, out string label, out string color)
        {
            if (pct >= 90) { label = "Excellent"; color = "green"; }
            else if (pct >= 75) { label = "High Distinction"; color = "purple"; }
            else if (pct >= 60) { label = "Satisfactory"; color = "orange"; }
            else { label = "Needs Remediation"; color = "red"; }
        }

        private static void ScoreBadge(int score, out string label, out string cssClass)
        {
            if (score >= 80) { label = "Excellent"; cssClass = "status-green"; }
            else if (score >= 70) { label = "Good"; cssClass = "status-purple"; }
            else if (score >= 60) { label = "Passed"; cssClass = "status-blue"; }
            else { label = "Needs Revision"; cssClass = "status-orange"; }
        }

        private static string FormatBases(List<int> bases)
        {
            if (bases.Count == 0) return "";
            if (bases.Count == 1) return "Base " + bases[0];
            return "Base " + string.Join(", ", bases.Take(bases.Count - 1)) + " & " + bases.Last();
        }

        private void FillDisplay(AppUser u)
        {
            DisplayName = Auth.DisplayNameOf(u);
            var parts = DisplayName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            FirstName = parts.Length > 0 ? parts[0] : DisplayName;
            Initials = Util.Initials(DisplayName, "A");

            Username = u.Username;
            Email = u.Email;
            RoleLabel = u.Role == "admin" ? "Administrator" : "Student";
            JoinedOn = u.CreatedAt == DateTime.MinValue ? "N/A" : u.CreatedAt.ToString("d MMM yyyy");
        }

        private void FillEdit(AppUser u)
        {
            EditFullName = u.FullName;
            EditEmail = u.Email;
            EditSchool = u.School ?? "";
        }
    }
}
