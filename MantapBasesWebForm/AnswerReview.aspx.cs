using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class AnswerReviewPage : QuizPageBase
    {
        protected QuizResultRecord Result;
        protected bool WrongOnly;
        protected bool ShowAnswers;
        protected List<QuizReviewAnswer> Shown = new List<QuizReviewAnswer>();
        protected int CorrectCount;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked || InvalidQuizPost) return;
            ((PupilMaster)Master).ActiveNav = "quiz";
            ((PupilMaster)Master).PageHeading = "Answer review";
            int attemptId;
            int.TryParse(Request.QueryString["attempt"], out attemptId);
            Result = QuizData.FindResult(UserId, attemptId);
            if (Result == null) { Response.StatusCode = 404; Response.TrySkipIisCustomErrors = true; return; }
            WrongOnly = Request.QueryString["show"] == "wrong";
            ShowAnswers = SettingsService.Get().ShowAnswersAfterQuiz;
            CorrectCount = Result.Answers.Count(a => a.IsCorrect);
            Shown = WrongOnly ? Result.Answers.Where(a => !a.IsCorrect).ToList() : Result.Answers;
        }
    }
}
