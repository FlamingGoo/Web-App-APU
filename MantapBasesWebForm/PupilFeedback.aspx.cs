using System;

namespace MantapBasesWebForm
{
    public partial class PupilFeedbackPage : PupilPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked) return;
            int attemptId;
            var attempt = PupilData.FindAttempt(UserId, int.TryParse(Request.QueryString["attemptId"], out attemptId) ? (int?)attemptId : null);
            if (attempt == null) { Go("~/PupilProgress.aspx"); return; }
            string target = "~/QuizResult.aspx?attempt=" + attempt.Id;
            Go(target);
        }
    }
}
