using System;
using System.Collections.Generic;

namespace MantapBasesWebForm
{
    /// <summary>One answered question on the feedback page.</summary>
    public class FeedbackQuestionVm
    {
        public int Number { get; set; }
        public string Code { get; set; }
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public string Difficulty { get; set; }
        public string CommonMistake { get; set; }
        public bool IsCorrect { get; set; }

        public string DiffClass
        {
            get
            {
                switch (Difficulty)
                {
                    case "Easy": return "diff-easy";
                    case "Medium": return "diff-medium";
                    default: return "diff-hots";
                }
            }
        }
    }

    /// <summary>
    /// Feedback for one quiz attempt of the signed-in pupil.
    /// Navigation: Attempt Quiz → Quiz Result → Feedback, and from My Progress → Quiz History.
    /// Open with QuizFeedback.aspx?attempt=ID (without an id the latest attempt is shown).
    /// </summary>
    public partial class QuizFeedbackPage : PageBase
    {
        private class AttemptRow
        {
            public int Id;
            public int TopicId;
            public string QuizTitle;
            public int Score;
            public string Status;
            public DateTime AttemptedAt;
            public string TopicName;
            public string BadgeLabel;
            public string BadgeClass;
        }

        protected bool Found;
        protected int AttemptId;
        protected string QuizTitle = "";
        protected string TopicName = "";
        protected string BadgeLabel = "";
        protected string BadgeClass = "badge-base2";
        protected string Status = "";
        protected DateTime AttemptedAt;
        protected int Score;
        protected int PassMark = 50;
        protected bool Passed;

        protected string Level = "";
        protected string LevelColor = "muted";
        protected string ScoreLabel = "";
        protected string ScoreClass = "";

        protected bool HasPrevious;
        protected int Change;              // difference from the previous attempt on the same topic

        protected bool ShowAnswers = true;
        protected List<FeedbackQuestionVm> Questions = new List<FeedbackQuestionVm>();
        protected int CorrectCount;
        protected int WrongCount;

        protected string Headline = "";
        protected string Message = "";
        protected List<string> Tips = new List<string>();

        protected bool IsPending { get { return Status == "Pending Review"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "progress";
            Master.PageHeading = "Quiz Feedback";

            AppUser pupil = PupilLevels.CurrentPupil();
            if (pupil == null)
            {
                Go(Auth.IsAdmin ? "~/ManageStudents.aspx" : "~/LoginPage.aspx");
                return;
            }

            SiteSettings site = SettingsService.Get();
            PassMark = site.PassMark;
            ShowAnswers = site.ShowAnswersAfterQuiz;

            int requestedId;
            if (!int.TryParse(Request.QueryString["attempt"], out requestedId))
            {
                object latest = Db.Scalar(
                    "SELECT TOP 1 Id FROM QuizAttempts WHERE UserId = @p0 ORDER BY AttemptedAt DESC", pupil.Id);
                requestedId = latest == null ? 0 : Convert.ToInt32(latest);
            }

            // The UserId check means a pupil can only open their own attempts
            AttemptRow a = Db.QueryOne(
                @"SELECT a.Id, a.TopicId, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt,
                         t.Name AS TopicName, t.BadgeLabel, t.BadgeClass
                  FROM QuizAttempts a
                  LEFT JOIN Topics t ON t.Id = a.TopicId
                  WHERE a.Id = @p0 AND a.UserId = @p1",
                r => new AttemptRow
                {
                    Id = r.Int("Id"),
                    TopicId = r.Int("TopicId"),
                    QuizTitle = r.StrOrEmpty("QuizTitle"),
                    Score = r.Int("ScorePercent"),
                    Status = r.StrOrEmpty("Status"),
                    AttemptedAt = r.Date("AttemptedAt"),
                    TopicName = r.Str("TopicName") ?? "Topic",
                    BadgeLabel = r.Str("BadgeLabel") ?? "Topic",
                    BadgeClass = r.Str("BadgeClass") ?? "badge-base2"
                },
                requestedId, pupil.Id);

            if (a == null) return;   // Found stays false: the page shows a "not found" message

            Found = true;
            AttemptId = a.Id;
            QuizTitle = a.QuizTitle;
            TopicName = a.TopicName;
            BadgeLabel = a.BadgeLabel;
            BadgeClass = a.BadgeClass;
            Status = a.Status;
            AttemptedAt = a.AttemptedAt;
            Score = a.Score;
            Passed = Score >= PassMark;

            PupilLevels.MasteryLevel(Score, out Level, out LevelColor);
            PupilLevels.ScoreBadge(Score, out ScoreLabel, out ScoreClass);

            // Compare with the previous attempt on the same topic
            object previous = Db.Scalar(
                @"SELECT TOP 1 ScorePercent FROM QuizAttempts
                  WHERE UserId = @p0 AND TopicId = @p1 AND AttemptedAt < @p2 AND Id <> @p3
                  ORDER BY AttemptedAt DESC",
                pupil.Id, a.TopicId, a.AttemptedAt, a.Id);
            if (previous != null)
            {
                HasPrevious = true;
                Change = Score - Convert.ToInt32(previous);
            }

            LoadQuestions();
            BuildFeedback();
        }

        private void LoadQuestions()
        {
            int n = 0;
            Questions = Db.Query(
                @"SELECT q.Code, q.QuestionText, q.CorrectAnswer, q.Difficulty, q.CommonMistake, r.IsCorrect
                  FROM QuestionResponses r
                  INNER JOIN Questions q ON q.Id = r.QuestionId
                  WHERE r.AttemptId = @p0
                  ORDER BY r.Id",
                r => new FeedbackQuestionVm
                {
                    Number = ++n,
                    Code = r.StrOrEmpty("Code"),
                    QuestionText = r.StrOrEmpty("QuestionText"),
                    CorrectAnswer = r.StrOrEmpty("CorrectAnswer"),
                    Difficulty = r.StrOrEmpty("Difficulty"),
                    CommonMistake = r.Str("CommonMistake"),
                    IsCorrect = r.Bool("IsCorrect")
                },
                AttemptId);

            CorrectCount = Questions.FindAll(q => q.IsCorrect).Count;
            WrongCount = Questions.Count - CorrectCount;
        }

        private void BuildFeedback()
        {
            if (Score >= 90)
            {
                Headline = "Excellent work! 🎉";
                Message = "You have mastered " + TopicName + ". Try a HOTS challenge or move on to the next topic.";
            }
            else if (Score >= 75)
            {
                Headline = "Great job! 👏";
                Message = "You have a strong grasp of " + TopicName + ". Review the questions you missed to reach Excellent.";
            }
            else if (Passed)
            {
                Headline = "Good effort, you passed ✅";
                Message = "You reached the pass mark of " + PassMark + "%. Go through the feedback below and try again to improve your score.";
            }
            else
            {
                Headline = "Keep practising 💪";
                Message = "You scored below the pass mark of " + PassMark + "%. Re-read the " + TopicName +
                          " lesson, check the corrections below and attempt the quiz again.";
            }

            int wrongEasy = Questions.FindAll(q => !q.IsCorrect && q.Difficulty == "Easy").Count;
            int wrongMedium = Questions.FindAll(q => !q.IsCorrect && q.Difficulty == "Medium").Count;
            int wrongHots = Questions.FindAll(q => !q.IsCorrect && q.Difficulty == "HOTS").Count;

            if (wrongEasy > 0)
                Tips.Add("Revise the basic method: write the place values (base⁰, base¹, base²…) under each digit before converting.");
            if (wrongMedium > 0)
                Tips.Add("For addition and conversion between two bases, convert to base 10 first, then to the target base.");
            if (wrongHots > 0)
                Tips.Add("HOTS questions: when borrowing or carrying, use the value of the base (2, 5 or 8), not 10.");
            if (WrongCount == 0 && Questions.Count > 0)
                Tips.Add("Perfect score! Challenge yourself with a harder topic.");
            if (HasPrevious && Change < 0)
                Tips.Add("Your score dropped from your last attempt on this topic. Take your time and check each step.");
        }

        // ---------- helpers used by the .aspx ----------
        protected static string When(DateTime utc) { return PupilLevels.When(utc); }

        protected string ChangeText
        {
            get
            {
                if (!HasPrevious) return "First attempt on this topic";
                if (Change > 0) return "↑ +" + Change + "% from your last attempt";
                if (Change < 0) return "↓ −" + Math.Abs(Change) + "% from your last attempt";
                return "Same score as your last attempt";
            }
        }

        protected string ChangeClass
        {
            get { return !HasPrevious || Change == 0 ? "" : Change > 0 ? "trend-up" : "trend-down"; }
        }
    }
}
