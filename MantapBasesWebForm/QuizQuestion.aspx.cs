using System;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class QuizQuestionPage : QuizPageBase
    {
        protected QuizRun Run;
        protected string ErrorMessage = "";
        protected QuizQuestion Current { get { return Run.Questions[Run.Step]; } }
        protected string SelectedAnswer
        {
            get { string value; return Run.Answers.TryGetValue(Current.Id, out value) ? value : ""; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked || InvalidQuizPost) return;
            ((PupilMaster)Master).ActiveNav = "quiz";
            ((PupilMaster)Master).PageHeading = "Quiz";
            Run = Session[QuizData.SessionKey] as QuizRun;
            if (Run == null || Run.UserId != UserId || Run.Token != Request.QueryString["run"])
            {
                Flash.Set("Error", "This quiz session is no longer available. Select a topic to begin again.");
                Go("~/AttemptQuiz.aspx"); return;
            }
            if (Run.ResultId > 0) { Go("~/QuizResult.aspx?attempt=" + Run.ResultId); return; }
            bool expired = Run.DeadlineUtc.HasValue && DateTime.UtcNow >= Run.DeadlineUtc.Value;
            if (IsPostBack)
            {
                if (FormValue("RunToken") != Run.Token) { ErrorMessage = "This form has expired. Reload the question and try again."; return; }
                int questionId;
                int postedStep = int.TryParse(FormValue("QuestionId"), out questionId) ? Run.Questions.FindIndex(q => q.Id == questionId) : -1;
                if (postedStep < 0) { ErrorMessage = "This question is no longer available. Reload the page."; return; }
                Run.Step = postedStep;
                // A short transport grace preserves the last answer sent by the automatic timer.
                bool acceptAnswer = !Run.DeadlineUtc.HasValue || DateTime.UtcNow <= Run.DeadlineUtc.Value.AddSeconds(2);
                if (acceptAnswer)
                {
                    string answer = FormValue("Answer").Trim();
                    if (answer.Length > 200 || (answer.Length > 0 && Current.Options.Count > 0 && !Current.Options.Contains(answer)))
                    { ErrorMessage = "Please choose one of the available answers."; return; }
                    if (answer.Length > 0) Run.Answers[Current.Id] = answer;
                    else Run.Answers.Remove(Current.Id);
                }
                string action = FormValue("Action");
                if (expired) { Finish(); return; }
                if (action == "finish")
                {
                    if (Run.Answers.Count < Run.Questions.Count)
                    { ErrorMessage = "Answer every question before submitting. Use the question navigator to find unanswered questions."; return; }
                    Finish(); return;
                }
                int target;
                if (action == "next") Run.Step = Math.Min(Run.Step + 1, Run.Questions.Count - 1);
                else if (action == "previous") Run.Step = Math.Max(0, Run.Step - 1);
                else if (int.TryParse(action, out target) && target >= 0 && target < Run.Questions.Count) Run.Step = target;
                Session[QuizData.SessionKey] = Run;
                Go("~/QuizQuestion.aspx?run=" + Run.Token); return;
            }
            if (expired) Finish();
        }

        private void Finish()
        {
            int id = QuizData.Save(Run);
            Session[QuizData.SessionKey] = Run;
            Go("~/QuizResult.aspx?attempt=" + id);
        }
    }
}
