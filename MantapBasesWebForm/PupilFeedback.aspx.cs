using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class PupilFeedbackPage : PupilPageBase
    {
        protected PupilAttemptVm Attempt;
        protected List<PupilResponseVm> Responses = new List<PupilResponseVm>();
        protected List<PupilResponseVm> Shown = new List<PupilResponseVm>();
        protected List<PupilAttemptVm> AllAttempts = new List<PupilAttemptVm>();
        protected List<string> Tips = new List<string>();

        protected bool WrongOnly;
        protected bool ShowAnswers = true;
        protected int PassMark = 50;

        // Rating form (kept after an error)
        protected int InputRating;
        protected string InputComment = "";
        protected string FormError = "";

        protected int Correct
        {
            get { return Responses.Count(r => r.IsCorrect); }
        }

        protected string ScoreColor
        {
            get
            {
                if (Attempt == null) return "green";
                return Attempt.ScorePercent >= 70 ? "green" : Attempt.ScorePercent >= PassMark ? "orange" : "red";
            }
        }

        protected string Verdict
        {
            get
            {
                if (Attempt == null) return "";
                if (Attempt.ScorePercent >= 80) return "Excellent work! 🌟";
                return Attempt.ScorePercent >= PassMark ? "Good effort! 👍" : "Keep practising 💪";
            }
        }

        // GET PupilFeedback.aspx?attemptId=5  (no id = latest quiz)
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked) return;
            Master.ActiveNav = "feedback";
            Master.PageHeading = "Feedback";

            SiteSettings settings = SettingsService.Get();
            ShowAnswers = settings.ShowAnswersAfterQuiz;
            PassMark = settings.PassMark;

            int id;
            int? attemptId = int.TryParse(Request.QueryString["attemptId"], out id) ? (int?)id : null;
            Attempt = PupilData.FindAttempt(UserId, attemptId);
            if (Attempt == null)
            {
                if (attemptId.HasValue) { Go("~/PupilFeedback.aspx"); }
                return;
            }

            if (!IsPostBack) LoadFlash();

            WrongOnly = Request.QueryString["show"] == "wrong";
            Responses = PupilData.Responses(Attempt.Id);
            Shown = WrongOnly ? Responses.Where(r => !r.IsCorrect).ToList() : Responses;
            AllAttempts = PupilData.Attempts(UserId, 6);
            Tips = BuildTips();
        }

        private List<string> BuildTips()
        {
            var tips = new List<string>();
            var wrong = Responses.Where(r => !r.IsCorrect).ToList();

            if (Responses.Count > 0 && wrong.Count == 0)
            {
                tips.Add("Perfect score — move on to the next topic!");
                return tips;
            }
            if (wrong.Any(r => r.Difficulty == "Easy"))
                tips.Add("Some easy questions were missed. Write the place values above each digit before you calculate.");
            if (wrong.Any(r => r.Difficulty == "Medium"))
                tips.Add("For conversions, use repeated division and read the remainders from the bottom up.");
            if (wrong.Any(r => r.Difficulty == "HOTS"))
                tips.Add("For HOTS questions, convert everything to base 10 first, then work step by step.");
            tips.Add("Check each answer by converting it back to the original base.");

            SiteSettings settings = SettingsService.Get();
            if (settings.ShowTeachingTips && !string.IsNullOrWhiteSpace(settings.TeachingTip))
                tips.Add(settings.TeachingTip);
            return tips;
        }

        protected void btnSendFeedback_Click(object sender, EventArgs e)
        {
            if (Blocked || Attempt == null) return;

            int rating;
            int.TryParse(FormValue("Rating"), out rating);
            InputRating = rating;
            InputComment = FormValue("Comment").Trim();
            if (InputComment.Length > 1000) InputComment = InputComment.Substring(0, 1000);

            if (rating < 1 || rating > 5)
            {
                FormError = "Please choose a star rating first.";
                return;
            }

            PupilData.SaveFeedback(UserId, Attempt.TopicId, Attempt.Id, rating, InputComment);
            Flash.Set("Success", "✅ Thanks! Your feedback was sent to your teacher.");
            Go("~/PupilFeedback.aspx?attemptId=" + Attempt.Id);
        }
    }
}
