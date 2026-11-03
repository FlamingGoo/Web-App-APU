using System;
using System.Collections.Generic;

namespace MantapBasesWebForm
{
    public partial class PupilLessonPage : PupilPageBase
    {
        protected Topic Topic = new Topic();
        protected List<PupilLesson> Lessons = new List<PupilLesson>();
        protected HashSet<int> Completed = new HashSet<int>();
        protected int Step;                       // 0-based index of the lesson shown

        protected PupilLesson Current
        {
            get { return Step >= 0 && Step < Lessons.Count ? Lessons[Step] : null; }
        }

        protected int TopicPercent
        {
            get { return Lessons.Count == 0 ? 0 : Completed.Count * 100 / Lessons.Count; }
        }

        // Starting values for the base converter
        protected int DefaultFrom
        {
            get { return Topic.BaseNumber.HasValue && Topic.BaseNumber.Value >= 2 && Topic.BaseNumber.Value <= 9 ? Topic.BaseNumber.Value : 2; }
        }

        protected string DefaultNumber
        {
            get { return DefaultFrom == 8 ? "125" : DefaultFrom == 5 ? "403" : "10110"; }
        }

        // GET PupilLesson.aspx?topicId=1&step=0
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked) return;
            Master.ActiveNav = "topics";
            Master.PageHeading = "Lesson";

            int topicId;
            int.TryParse(Request.QueryString["topicId"], out topicId);
            Topic found = Topic.FindById(topicId);
            if (found == null || !found.IsActive)
            {
                Go("~/PupilTopics.aspx");
                return;
            }
            Topic = found;

            Lessons = PupilData.LoadLessons(Topic.Id);
            Completed = PupilData.CompletedLessonIds(UserId, Topic.Id);

            // No step in the address -> open the first lesson that is not finished yet
            int step;
            if (!int.TryParse(Request.QueryString["step"], out step))
            {
                step = Lessons.FindIndex(l => !Completed.Contains(l.Id));
            }
            Step = step < 0 || step >= Lessons.Count ? 0 : step;

            if (!IsPostBack) LoadFlash();
            btnComplete.Text = Step == Lessons.Count - 1 ? "✓ Finish topic" : "Next →";
        }

        // "Next" / "Finish topic": save this lesson as done, then move on
        protected void btnComplete_Click(object sender, EventArgs e)
        {
            if (Blocked || Current == null) return;

            PupilData.MarkLessonDone(UserId, Current.Id);

            if (Step + 1 < Lessons.Count)
            {
                Go("~/PupilLesson.aspx?topicId=" + Topic.Id + "&step=" + (Step + 1));
            }
            else
            {
                Flash.Set("Success", "🎉 Topic completed! You can now attempt the quiz.");
                Go("~/PupilLesson.aspx?topicId=" + Topic.Id + "&step=" + Step);
            }
        }
    }
}
