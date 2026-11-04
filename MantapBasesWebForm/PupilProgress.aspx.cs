using System;
using System.Collections.Generic;
using System.Globalization;

namespace MantapBasesWebForm
{
    /// <summary>One topic card in "Completed Topics".</summary>
    public class PupilProgressTopicVm
    {
        public string Name { get; set; }
        public string BadgeLabel { get; set; }
        public string BadgeClass { get; set; }
        public int Attempts { get; set; }
        public int Average { get; set; }
        public int Best { get; set; }
        public bool Completed { get; set; }        // best score reached the pass mark
        public string Level { get; set; }
        public string Color { get; set; }          // green, purple, orange, red, muted

        public bool HasData { get { return Attempts > 0; } }
        public string FillClass { get { return "fill-" + Color; } }
        public string TextClass { get { return "text-" + Color; } }
        public string WidthCss
        {
            get { return HasData ? Average.ToString(CultureInfo.InvariantCulture) + "%" : "0%"; }
        }
        public string StateText
        {
            get { return Completed ? "✓ Completed" : HasData ? "In progress" : "Not started"; }
        }
        public string StateClass
        {
            get { return Completed ? "status-green" : HasData ? "status-orange" : ""; }
        }
    }

    /// <summary>One row in "Quiz History".</summary>
    public class PupilProgressAttemptVm
    {
        public int Id { get; set; }
        public string TopicName { get; set; }
        public string BadgeClass { get; set; }
        public string QuizTitle { get; set; }
        public int Score { get; set; }
        public string Status { get; set; }
        public DateTime AttemptedAt { get; set; }
        public int NoteCount { get; set; }          // notes the pupil wrote on this attempt

        public bool IsPending { get { return Status == "Pending Review"; } }
        public string StatusKey { get { return IsPending ? "pending" : "completed"; } }
    }

    /// <summary>
    /// Level / badge rules shared by the pupil pages.
    /// Same thresholds as AdminDashboard so admin and pupil see the same labels.
    /// </summary>
    public static class PupilLevels
    {
        public static void MasteryLevel(double pct, out string label, out string color)
        {
            if (pct >= 90) { label = "Excellent"; color = "green"; }
            else if (pct >= 75) { label = "High Distinction"; color = "purple"; }
            else if (pct >= 60) { label = "Satisfactory"; color = "orange"; }
            else { label = "Needs Remediation"; color = "red"; }
        }

        public static void ScoreBadge(int score, out string label, out string cssClass)
        {
            if (score >= 80) { label = "Excellent"; cssClass = "status-green"; }
            else if (score >= 70) { label = "Good"; cssClass = "status-purple"; }
            else if (score >= 60) { label = "Passed"; cssClass = "status-blue"; }
            else { label = "Needs Revision"; cssClass = "status-orange"; }
        }

        /// <summary>HTML for a score badge, e.g. "83% · Excellent".</summary>
        public static string ScoreBadgeHtml(int score)
        {
            string label, css;
            ScoreBadge(score, out label, out css);
            return "<span class=\"badge-status " + css + "\">" + score + "% · " + label + "</span>";
        }

        /// <summary>Dates are stored in UTC; show them in local time.</summary>
        public static string When(DateTime utc)
        {
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("d MMM yyyy, HH:mm");
        }

        /// <summary>Signed-in pupil, or null when the account no longer exists.</summary>
        public static AppUser CurrentPupil()
        {
            int id = Auth.CurrentUserId;
            if (id <= 0) return null;
            AppUser user = AppUser.FindById(id);
            return user != null && user.Role == "pupil" ? user : null;
        }
    }

    /// <summary>
    /// Pupil Progress page: overall score / level, completed topics and quiz history
    /// of the signed-in pupil. (Navigation: Pupil Dashboard → Pupil progress)
    /// </summary>
    public partial class PupilProgressPage : PageBase
    {
        protected AppUser Pupil;
        protected int PassMark = 50;

        // Summary cards
        protected int QuizCount;
        protected int AverageScore;
        protected int BestScore;
        protected string OverallLevel = "No attempts yet";
        protected string OverallColor = "muted";
        protected int CompletedCount;
        protected int TopicCount;
        protected int ThisWeekCount;

        protected List<PupilProgressTopicVm> Topics = new List<PupilProgressTopicVm>();
        protected List<PupilProgressAttemptVm> History = new List<PupilProgressAttemptVm>();
        protected int PendingCount;

        protected string FirstName
        {
            get
            {
                string name = Pupil == null ? "" : Auth.DisplayNameOf(Pupil);
                var parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                return parts.Length == 0 ? "there" : parts[0];
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "progress";
            Master.PageHeading = "My Progress";

            Pupil = PupilLevels.CurrentPupil();
            if (Pupil == null)
            {
                // Admins have their own progress view; anyone else must log in as a pupil
                Go(Auth.IsAdmin ? "~/ManageStudents.aspx" : "~/LoginPage.aspx");
                return;
            }

            PassMark = SettingsService.Get().PassMark;

            PupilNotes.EnsureTable();   // the history shows how many notes each attempt has
            LoadSummary();
            LoadTopics();
            LoadHistory();
        }

        // ---------- Score (level) ----------
        private void LoadSummary()
        {
            QuizCount = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0", Pupil.Id);
            if (QuizCount == 0) return;

            AverageScore = (int)Math.Round(Db.Average(
                "SELECT AVG(CAST(ScorePercent AS float)) FROM QuizAttempts WHERE UserId = @p0", Pupil.Id));
            BestScore = Db.Count("SELECT MAX(ScorePercent) FROM QuizAttempts WHERE UserId = @p0", Pupil.Id);
            ThisWeekCount = Db.Count(
                "SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0 AND AttemptedAt >= @p1",
                Pupil.Id, DateTime.UtcNow.AddDays(-7));

            PupilLevels.MasteryLevel(AverageScore, out OverallLevel, out OverallColor);
        }

        // ---------- Completed topics ----------
        private void LoadTopics()
        {
            Topics = Db.Query(
                @"SELECT t.Id, t.Name, t.BadgeLabel, t.BadgeClass, t.SortOrder,
                         COUNT(a.Id) AS Attempts,
                         AVG(CAST(a.ScorePercent AS float)) AS Average,
                         MAX(a.ScorePercent) AS Best
                  FROM Topics t
                  LEFT JOIN QuizAttempts a ON a.TopicId = t.Id AND a.UserId = @p0
                  WHERE t.IsActive = 1
                  GROUP BY t.Id, t.Name, t.BadgeLabel, t.BadgeClass, t.SortOrder
                  ORDER BY t.SortOrder, t.Name",
                r =>
                {
                    var vm = new PupilProgressTopicVm
                    {
                        Name = r.StrOrEmpty("Name"),
                        BadgeLabel = r.StrOrEmpty("BadgeLabel"),
                        BadgeClass = r.StrOrEmpty("BadgeClass"),
                        Attempts = r.Int("Attempts"),
                        Average = (int)Math.Round(r.Dbl("Average")),
                        Best = r.Int("Best"),
                        Level = "No attempts yet",
                        Color = "muted"
                    };
                    if (vm.HasData)
                    {
                        string label, color;
                        PupilLevels.MasteryLevel(vm.Average, out label, out color);
                        vm.Level = label;
                        vm.Color = color;
                    }
                    return vm;
                },
                Pupil.Id);

            foreach (PupilProgressTopicVm t in Topics) t.Completed = t.HasData && t.Best >= PassMark;

            TopicCount = Topics.Count;
            CompletedCount = Topics.FindAll(t => t.Completed).Count;
        }

        // ---------- Quiz history ----------
        private void LoadHistory()
        {
            History = Db.Query(
                @"SELECT TOP (50) a.Id, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt,
                         t.Name AS TopicName, t.BadgeClass,
                         (SELECT COUNT(*) FROM PupilNotes n WHERE n.AttemptId = a.Id AND n.UserId = a.UserId) AS NoteCount
                  FROM QuizAttempts a
                  LEFT JOIN Topics t ON t.Id = a.TopicId
                  WHERE a.UserId = @p0
                  ORDER BY a.AttemptedAt DESC",
                r => new PupilProgressAttemptVm
                {
                    Id = r.Int("Id"),
                    QuizTitle = r.StrOrEmpty("QuizTitle"),
                    Score = r.Int("ScorePercent"),
                    Status = r.StrOrEmpty("Status"),
                    AttemptedAt = r.Date("AttemptedAt"),
                    TopicName = r.Str("TopicName") ?? "—",
                    BadgeClass = r.Str("BadgeClass") ?? "badge-base2",
                    NoteCount = r.Int("NoteCount")
                },
                Pupil.Id);

            PendingCount = History.FindAll(h => h.IsPending).Count;
        }

        // ---------- helpers used by the .aspx ----------
        protected static string When(DateTime utc) { return PupilLevels.When(utc); }
        protected static string ScoreBadge(int score) { return PupilLevels.ScoreBadgeHtml(score); }
    }
}
