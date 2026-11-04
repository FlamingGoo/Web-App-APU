using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class AttemptQuizPage : QuizPageBase
    {
        protected List<PupilTopicVm> Topics = new List<PupilTopicVm>();
        protected Dictionary<int, int> Attempts = new Dictionary<int, int>();
        protected SiteSettings Settings;
        protected QuizRun Active;
        protected string ErrorMessage = "";
        protected int SelectedTopic;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked || InvalidQuizPost) return;
            ((PupilMaster)Master).ActiveNav = "quiz";
            ((PupilMaster)Master).PageHeading = "Attempt a quiz";
            Settings = SettingsService.Get();
            Topics = PupilData.LoadTopics(UserId);
            int.TryParse(Request.QueryString["topicId"], out SelectedTopic);
            Active = Session[QuizData.SessionKey] as QuizRun;
            if (Active != null && (Active.UserId != UserId || Active.ResultId > 0)) Active = null;
            foreach (var topic in Topics) Attempts[topic.Id] = QuizData.AttemptCount(UserId, topic.Id);
            LoadFlash();
            if (IsPostBack)
            {
                if (FormValue("Action") == "cancel" && Active != null && FormValue("RunToken") == Active.Token)
                {
                    Session.Remove(QuizData.SessionKey);
                    Go("~/AttemptQuiz.aspx"); return;
                }
                if (!string.IsNullOrEmpty(FormValue("TopicId")))
                {
                    if (Active != null) { ErrorMessage = "Continue or discard your current quiz before starting another."; return; }
                    int topicId;
                    if (!int.TryParse(FormValue("TopicId"), out topicId)) { ErrorMessage = "Select a topic to begin."; return; }
                    try
                    {
                        var run = QuizData.Start(UserId, topicId, Settings);
                        // Keep server-side answers alive beyond the countdown's final POST.
                        Session.Timeout = Math.Max(Session.Timeout, Math.Max(Settings.SessionTimeoutMinutes, Settings.TimeLimitMinutes + 5));
                        Session[QuizData.SessionKey] = run;
                        Go("~/QuizQuestion.aspx?run=" + run.Token);
                    }
                    catch (InvalidOperationException ex) { ErrorMessage = ex.Message; }
                }
            }
        }

        protected bool Ready(PupilTopicVm topic)
        {
            return topic.LessonCount > 0 && topic.DoneCount >= topic.LessonCount;
        }
        protected bool AtLimit(PupilTopicVm topic)
        {
            return Settings.MaxAttempts > 0 && Attempts[topic.Id] >= Settings.MaxAttempts;
        }
    }
}
