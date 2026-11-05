using System;

namespace MantapBasesWebForm
{
    public partial class QuizFeedbackPage : PupilPageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked) return;
            int attemptId;
            var attempt = PupilData.FindAttempt(UserId, int.TryParse(Request.QueryString["attempt"], out attemptId) ? (int?)attemptId : null);
            if (attempt == null) { Go("~/PupilProgress.aspx"); return; }
            string target = "~/AnswerReview.aspx?attempt=" + attempt.Id;
            int editId;
            if (int.TryParse(Request.QueryString["edit"], out editId)) target += "&edit=" + editId + "#notes";
            Go(target);
        }
    }
}
