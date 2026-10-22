using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace MantapBasesWebForm
{
    public class TopicRowVm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BadgeLabel { get; set; }
        public string BadgeClass { get; set; }
        public int? BaseNumber { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public int QuestionCount { get; set; }
        public int AttemptCount { get; set; }
    }

    public partial class ManageTopicsPage : PageBase
    {
        // Values shown in the add / edit window (filled from the posted form after an error)
        protected int InputId;
        protected string InputName = "";
        protected string InputBadgeLabel = "";
        protected string InputBaseNumber = "";
        protected string InputSortOrder = "";
        protected bool InputIsActive = true;

        protected int NextSort;
        protected bool ShowForm;
        protected string FormError = "";

        // =====================================================
        // Page load  (?add=true opens the "New topic" window straight away)
        // =====================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "topics";
            Master.PageHeading = "Manage Topics";

            NextSort = ComputeNextSort();

            if (!IsPostBack)
            {
                LoadFlash();
                LoadTopics();

                if (Request.QueryString["add"] == "true")
                {
                    ShowForm = true;
                    InputIsActive = true;
                    InputSortOrder = NextSort.ToString();
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            formSubmit.Text = InputId > 0 ? "Save changes" : "Create topic";
        }

        // =====================================================
        // Create or update
        // =====================================================
        protected void formSubmit_Click(object sender, EventArgs e)
        {
            int id;
            int.TryParse(FormValue("Input.Id"), out id);
            InputId = id;
            InputName = FormValue("Input.Name");
            InputBadgeLabel = FormValue("Input.BadgeLabel");
            InputBaseNumber = FormValue("Input.BaseNumber");
            InputSortOrder = FormValue("Input.SortOrder");
            InputIsActive = FormValue("Input.IsActive").Contains("true");

            string name = InputName.Trim();
            string label = InputBadgeLabel.Trim();

            int? baseNo = null;
            bool baseValid = true;
            if (InputBaseNumber.Trim().Length > 0)
            {
                int parsedBase;
                if (int.TryParse(InputBaseNumber.Trim(), out parsedBase)) baseNo = parsedBase;
                else baseValid = false;
            }

            int sort;
            if (!int.TryParse(InputSortOrder.Trim(), out sort)) sort = 0;

            string error = null;
            if (name.Length < 2 || name.Length > 100)
                error = "Topic name must be between 2 and 100 characters.";
            else if (label.Length > 40)
                error = "Badge label must be 40 characters or fewer.";
            else if (!baseValid || (baseNo.HasValue && (baseNo.Value < 2 || baseNo.Value > 16)))
                error = "Number base must be between 2 and 16, or left empty.";
            else if (sort < 1 || sort > 99)
                error = "Display order must be between 1 and 99.";
            else if (Db.Count("SELECT COUNT(*) FROM Topics WHERE Name = @p0 AND Id <> @p1", name, InputId) > 0)
                error = "A topic with this name already exists.";

            if (error != null)
            {
                FormError = error;
                ShowForm = true;
                return;
            }

            if (label.Length == 0) label = baseNo.HasValue ? "Base " + baseNo.Value : name;
            if (label.Length > 40) label = label.Substring(0, 40);

            string badgeClass = BadgeClassFor(baseNo);
            bool isNew = InputId == 0;

            if (isNew)
            {
                Db.Execute(
                    @"INSERT INTO Topics (Name, BadgeLabel, BadgeClass, BaseNumber, SortOrder, IsActive)
                      VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                    name, label, badgeClass, baseNo, sort, InputIsActive);
            }
            else
            {
                if (Topic.FindById(InputId) == null)
                {
                    Flash.Set("Error", "That topic no longer exists.");
                    Go("~/ManageTopics.aspx");
                    return;
                }
                Db.Execute(
                    @"UPDATE Topics SET Name = @p0, BadgeLabel = @p1, BadgeClass = @p2, BaseNumber = @p3,
                             SortOrder = @p4, IsActive = @p5 WHERE Id = @p6",
                    name, label, badgeClass, baseNo, sort, InputIsActive, InputId);
            }

            Flash.Set("Success", isNew ? "Topic \"" + name + "\" was created." : "Topic \"" + name + "\" was updated.");
            Go("~/ManageTopics.aspx");
        }

        // =====================================================
        // Archive / restore and delete (the buttons in each table row)
        // =====================================================
        protected void rptTopics_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "toggle") ToggleTopic(id);
            else if (e.CommandName == "delete") DeleteTopic(id);
        }

        private void ToggleTopic(int id)
        {
            Topic topic = Topic.FindById(id);
            if (topic == null)
            {
                Flash.Set("Error", "That topic no longer exists.");
                Go("~/ManageTopics.aspx");
                return;
            }

            bool nowActive = !topic.IsActive;
            Db.Execute("UPDATE Topics SET IsActive = @p0 WHERE Id = @p1", nowActive, id);

            Flash.Set("Success", nowActive
                ? "Topic \"" + topic.Name + "\" was restored."
                : "Topic \"" + topic.Name + "\" was archived and is hidden from the dashboard.");
            Go("~/ManageTopics.aspx");
        }

        // Delete is only allowed when nothing depends on the topic
        private void DeleteTopic(int id)
        {
            Topic topic = Topic.FindById(id);
            if (topic == null)
            {
                Flash.Set("Error", "That topic no longer exists.");
                Go("~/ManageTopics.aspx");
                return;
            }

            int questions = Db.Count("SELECT COUNT(*) FROM Questions WHERE TopicId = @p0", id);
            int attempts = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE TopicId = @p0", id);

            if (questions > 0 || attempts > 0)
            {
                Flash.Set("Error", "\"" + topic.Name + "\" cannot be deleted because it has " + questions +
                    " question(s) and " + attempts + " quiz attempt(s). Archive it instead.");
                Go("~/ManageTopics.aspx");
                return;
            }

            Db.Execute("DELETE FROM Topics WHERE Id = @p0", id);
            Flash.Set("Success", "Topic \"" + topic.Name + "\" was deleted.");
            Go("~/ManageTopics.aspx");
        }

        // =====================================================
        // Helpers
        // =====================================================
        private void LoadTopics()
        {
            List<TopicRowVm> rows = Db.Query(
                @"SELECT t.Id, t.Name, t.BadgeLabel, t.BadgeClass, t.BaseNumber, t.SortOrder, t.IsActive,
                         (SELECT COUNT(*) FROM Questions q WHERE q.TopicId = t.Id) AS QuestionCount,
                         (SELECT COUNT(*) FROM QuizAttempts a WHERE a.TopicId = t.Id) AS AttemptCount
                  FROM Topics t
                  ORDER BY t.SortOrder, t.Id",
                r => new TopicRowVm
                {
                    Id = r.Int("Id"),
                    Name = r.StrOrEmpty("Name"),
                    BadgeLabel = r.StrOrEmpty("BadgeLabel"),
                    BadgeClass = r.StrOrEmpty("BadgeClass"),
                    BaseNumber = r.IntOrNull("BaseNumber"),
                    SortOrder = r.Int("SortOrder"),
                    IsActive = r.Bool("IsActive"),
                    QuestionCount = r.Int("QuestionCount"),
                    AttemptCount = r.Int("AttemptCount")
                });

            rptTopics.DataSource = rows;
            rptTopics.DataBind();
            phEmpty.Visible = rows.Count == 0;
        }

        private static int ComputeNextSort()
        {
            object max = Db.Scalar("SELECT MAX(SortOrder) FROM Topics");
            int next = (max == null ? 0 : Convert.ToInt32(max)) + 1;
            return next > 99 ? 99 : next;
        }

        private static string BadgeClassFor(int? baseNo)
        {
            switch (baseNo)
            {
                case 2: return "badge-base2";
                case 8: return "badge-base8";
                case 5: return "badge-base5";
                default: return "badge-kombinasi";
            }
        }

        // ---------- helpers used by the Repeater in the .aspx ----------
        protected string BaseText(object baseNumber)
        {
            return baseNumber == null ? "—" : "Base " + baseNumber;
        }

        protected string ConfirmDelete(object name)
        {
            return "return confirm('Delete the topic \"" + Util.JsString(Convert.ToString(name)) + "\"? This cannot be undone.');";
        }
    }
}
