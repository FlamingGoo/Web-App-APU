using System;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class QuizResultPage : QuizPageBase
    {
        protected QuizResultRecord Result;
        protected int CorrectCount;
        protected int PassMark;
        protected bool Passed;
        protected string TimeTaken;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked || InvalidQuizPost) return;
            ((PupilMaster)Master).ActiveNav = "quiz";
            ((PupilMaster)Master).PageHeading = "Quiz result";
            int attemptId;
            int.TryParse(Request.QueryString["attempt"], out attemptId);
            Result = QuizData.FindResult(UserId, attemptId);
            if (Result == null) { Response.StatusCode = 404; Response.TrySkipIisCustomErrors = true; return; }
            PassMark = SettingsService.Get().PassMark;
            Passed = Result.Score >= PassMark;
            CorrectCount = Result.Answers.Count(a => a.IsCorrect);
            TimeTaken = Result.DurationSeconds.HasValue
                ? (Result.DurationSeconds.Value / 60) + "m " + (Result.DurationSeconds.Value % 60) + "s" : "Not recorded";
        }
    }
}
