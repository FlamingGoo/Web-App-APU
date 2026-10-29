using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class PupilDashboardPage : PupilPageBase
    {
        protected List<PupilTopicVm> Topics = new List<PupilTopicVm>();
        protected List<PupilAttemptVm> RecentAttempts = new List<PupilAttemptVm>();
        protected PupilTopicVm ContinueTopic;

        protected string PupilName = "";
        protected int CompletedTopics;
        protected int InProgressTopics;
        protected int QuizzesTaken;
        protected int AverageScore;
        protected int TotalLessons;
        protected int DoneLessons;

        protected int OverallPercent
        {
            get { return TotalLessons == 0 ? 0 : (int)Math.Round(DoneLessons * 100.0 / TotalLessons); }
        }

        protected SiteSettings SiteInfo
        {
            get { return SettingsService.Get(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked) return;
            Master.ActiveNav = "dashboard";
            Master.PageHeading = "Dashboard";

            PupilName = Auth.CurrentName;

            Topics = PupilData.LoadTopics(UserId);
            CompletedTopics = Topics.Count(t => t.Status == "done");
            InProgressTopics = Topics.Count(t => t.Status == "progress");
            TotalLessons = Topics.Sum(t => t.LessonCount);
            DoneLessons = Topics.Sum(t => Math.Min(t.DoneCount, t.LessonCount));
            ContinueTopic = Topics.FirstOrDefault(t => t.Status == "progress")
                         ?? Topics.FirstOrDefault(t => t.Status == "new");

            QuizzesTaken = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0", UserId);
            AverageScore = (int)Math.Round(Db.Average(
                "SELECT AVG(CAST(ScorePercent AS FLOAT)) FROM QuizAttempts WHERE UserId = @p0", UserId));

            RecentAttempts = PupilData.Attempts(UserId, SettingsService.Get().RecentRows);
        }
    }
}
