using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace MantapBasesWebForm
{
    public partial class QuizImprovePage : QuizPageBase
    {
        protected QuizResultRecord Result;
        protected SavedImprovementReport Report;
        protected List<PupilLesson> Lessons = new List<PupilLesson>();
        protected List<string> BasicTips = new List<string>();
        protected bool AllowAdvice;
        protected bool Completed;
        protected bool Configured;
        protected bool CanGenerate;
        protected bool CanRetry;
        protected bool AtLimit;
        protected int Attempts;
        protected int MaxAttempts;
        protected QuizRun Active;
        protected string Notice = "";
        protected string CanonicalUrl;
        protected bool PerfectScore { get { return Result != null && Result.Score == 100; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked || InvalidQuizPost) return;
            ((PupilMaster)Master).ActiveNav = "quiz";
            ((PupilMaster)Master).PageHeading = "How to improve";
            int attemptId, topicId;
            if (!int.TryParse(Request.QueryString["attempt"], out attemptId))
            {
                int.TryParse(Request.QueryString["topicId"], out topicId);
                object latest = Db.Scalar("SELECT TOP 1 Id FROM QuizAttempts WHERE UserId=@p0 AND TopicId=@p1 ORDER BY AttemptedAt DESC,Id DESC", UserId, topicId);
                attemptId = latest == null ? 0 : Convert.ToInt32(latest);
            }
            Result = QuizData.FindResult(UserId, attemptId);
            if (Result == null) { Response.StatusCode = 404; Response.TrySkipIisCustomErrors = true; return; }
            CanonicalUrl = "~/QuizImprove.aspx?attempt=" + Result.Id;
            SiteSettings settings = SettingsService.Get();
            AllowAdvice = settings.ShowAnswersAfterQuiz;
            Configured = ImprovementReports.IsConfigured;
            Completed = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE Id=@p0 AND UserId=@p1 AND Status='Completed'", Result.Id, UserId) == 1;
            Report = ImprovementReports.Load(UserId, Result.Id);
            if (PerfectScore && Report != null && Report.Advice != null)
                Report.Advice = ImprovementReports.ForScore(Report.Advice, Result.Score,
                    ImprovementReports.NextTopicName(PupilData.LoadTopics(UserId), Result.TopicId));
            Lessons = PupilData.LoadLessons(Result.TopicId);
            Attempts = QuizData.AttemptCount(UserId, Result.TopicId);
            MaxAttempts = settings.MaxAttempts;
            AtLimit = MaxAttempts > 0 && Attempts >= MaxAttempts;
            Active = Session[QuizData.SessionKey] as QuizRun;
            if (Active != null && (Active.UserId != UserId || Active.ResultId > 0)) Active = null;
            CanRetry = !AtLimit && Active == null && QuizData.LessonsCompleted(UserId, Result.TopicId);
            CanGenerate = AllowAdvice && Configured && Completed && Result.Answers.Count > 0 && (Report == null ||
                (Report.Status == "Failed" && Report.Requests < 3 && DateTime.UtcNow >= DateTime.SpecifyKind(Report.UpdatedUtc, DateTimeKind.Utc).AddSeconds(30)));
            BuildBasicTips();
            if (!IsPostBack) return;
            int postedAttempt;
            if (!int.TryParse(FormValue("AttemptId"), out postedAttempt) || postedAttempt != Result.Id)
            { Notice = "Your latest attempt changed. Reload this page before continuing."; return; }
            if (FormValue("GenerateReport") == "1")
            {
                if (!CanGenerate) { Notice = "A report is already saved, being prepared, or is not available yet. Reload this page to check."; return; }
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    await ImprovementReports.GenerateAsync(UserId, Result.Id);
                    Go(CanonicalUrl);
                }));
            }
            else if (FormValue("RetryQuiz") == "1")
            {
                if (!CanRetry) { Notice = AtLimit ? "The attempt limit for this topic has been reached." : "Complete the lessons or finish your current quiz before retrying."; return; }
                try
                {
                    var run = QuizData.Start(UserId, Result.TopicId, settings);
                    Session.Timeout = Math.Max(Session.Timeout, Math.Max(settings.SessionTimeoutMinutes, settings.TimeLimitMinutes + 5));
                    Session[QuizData.SessionKey] = run;
                    Go("~/QuizQuestion.aspx?run=" + run.Token);
                }
                catch (InvalidOperationException ex) { Notice = ex.Message; }
            }
        }

        private void BuildBasicTips()
        {
            int correct = Result.Answers.Count(a => a.IsCorrect);
            BasicTips.Add(correct + " of " + Result.Answers.Count + " answers were correct in this attempt.");
            if (correct < Result.Answers.Count) BasicTips.Add("Review the incorrect answers and work through each solution before checking the answer.");
            else BasicTips.Add("All recorded answers were correct. Revisit the method and try another attempt to check your consistency.");
            BasicTips.Add(PerfectScore ? "No weaknesses were identified in this attempt. Consider a harder challenge or the next topic."
                : "Revise this topic's lessons, paying attention to place values and the base requested in each question.");
        }
    }
}
