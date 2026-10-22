using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace MantapBasesWebForm
{
    public class QuestionRowVm
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public int TopicId { get; set; }
        public string TopicBadge { get; set; }
        public string TopicBadgeClass { get; set; }
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public string Difficulty { get; set; }
        public string CommonMistake { get; set; }
        public bool IsActive { get; set; }
        public int ResponseCount { get; set; }
    }

    public partial class ManageQuestionsPage : PageBase
    {
        private const int MaxRows = 300;

        protected static readonly string[] Difficulties = { "Easy", "Medium", "HOTS" };

        // Filters (from the address bar)
        protected int? FilterTopic;
        protected string FilterDifficulty = "";
        protected string Search = "";

        // Values shown in the add / edit window (filled from the posted form after an error)
        protected int InputId;
        protected string InputTopicId = "";
        protected string InputQuestionText = "";
        protected string InputCorrectAnswer = "";
        protected string InputDifficulty = "Easy";
        protected string InputCommonMistake = "";
        protected bool InputIsActive = true;

        protected List<Topic> AllTopics = new List<Topic>();
        protected int ShownCount;
        protected int TotalCount;
        protected bool ShowForm;
        protected string FormError = "";

        // =====================================================
        // Page load  (?add=true opens the "Add question" window straight away)
        // =====================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "questions";
            Master.PageHeading = "Manage Questions";

            int topicFilter;
            if (int.TryParse(Request.QueryString["FilterTopic"], out topicFilter)) FilterTopic = topicFilter;
            FilterDifficulty = Request.QueryString["FilterDifficulty"] ?? "";
            Search = Request.QueryString["Search"] ?? "";

            AllTopics = Db.Query("SELECT * FROM Topics ORDER BY SortOrder, Id", Topic.FromRecord);
            TotalCount = Db.Count("SELECT COUNT(*) FROM Questions");

            List<QuestionRowVm> rows = QueryQuestions();
            ShownCount = rows.Count;

            if (!IsPostBack)
            {
                LoadFlash();
                rptQuestions.DataSource = rows;
                rptQuestions.DataBind();
                phEmpty.Visible = rows.Count == 0;

                if (Request.QueryString["add"] == "true")
                {
                    ShowForm = true;
                    InputDifficulty = "Easy";
                    InputIsActive = true;
                }
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            formSubmit.Text = InputId > 0 ? "Save changes" : "Add question";
        }

        // =====================================================
        // Create or update
        // =====================================================
        protected void formSubmit_Click(object sender, EventArgs e)
        {
            int id;
            int.TryParse(FormValue("Input.Id"), out id);
            InputId = id;
            InputTopicId = FormValue("Input.TopicId");
            InputQuestionText = FormValue("Input.QuestionText");
            InputCorrectAnswer = FormValue("Input.CorrectAnswer");
            InputDifficulty = FormValue("Input.Difficulty");
            InputCommonMistake = FormValue("Input.CommonMistake");
            InputIsActive = FormValue("Input.IsActive").Contains("true");

            int topicId;
            Topic topic = int.TryParse(InputTopicId, out topicId) ? Topic.FindById(topicId) : null;
            string text = InputQuestionText.Trim();
            string answer = InputCorrectAnswer.Trim();
            string difficulty = InputDifficulty.Trim();
            string mistake = InputCommonMistake.Trim();

            string error = null;
            if (topic == null)
                error = "Please choose a topic.";
            else if (text.Length < 5 || text.Length > 500)
                error = "Question text must be between 5 and 500 characters.";
            else if (answer.Length < 1 || answer.Length > 200)
                error = "Correct answer is required (maximum 200 characters).";
            else if (!Difficulties.Contains(difficulty))
                error = "Please choose a difficulty level.";
            else if (mistake.Length > 500)
                error = "Common mistake note must be 500 characters or fewer.";

            if (error != null)
            {
                FormError = error;
                ShowForm = true;
                return;
            }

            string commonMistake = mistake.Length == 0 ? null : mistake;
            string code;
            bool isNew = InputId == 0;

            if (isNew)
            {
                code = NextCode(topic);
                Db.Execute(
                    @"INSERT INTO Questions (Code, TopicId, QuestionText, CorrectAnswer, Difficulty, CommonMistake, IsActive, CreatedAt)
                      VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, SYSUTCDATETIME())",
                    code, topic.Id, text, answer, difficulty, commonMistake, InputIsActive);
            }
            else
            {
                Question existing = Question.FindById(InputId);
                if (existing == null)
                {
                    Flash.Set("Error", "That question no longer exists.");
                    Go("~/ManageQuestions.aspx");
                    return;
                }
                code = existing.Code;
                Db.Execute(
                    @"UPDATE Questions SET TopicId = @p0, QuestionText = @p1, CorrectAnswer = @p2, Difficulty = @p3,
                             CommonMistake = @p4, IsActive = @p5 WHERE Id = @p6",
                    topic.Id, text, answer, difficulty, commonMistake, InputIsActive, InputId);
            }

            Flash.Set("Success", isNew ? "Question " + code + " was added." : "Question " + code + " was updated.");
            Go("~/ManageQuestions.aspx");
        }

        // =====================================================
        // Archive / restore and delete (the buttons in each table row)
        // =====================================================
        protected void rptQuestions_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "toggle") ToggleQuestion(id);
            else if (e.CommandName == "delete") DeleteQuestion(id);
        }

        private void ToggleQuestion(int id)
        {
            Question q = Question.FindById(id);
            if (q == null)
            {
                Flash.Set("Error", "That question no longer exists.");
                Go("~/ManageQuestions.aspx");
                return;
            }

            bool nowActive = !q.IsActive;
            Db.Execute("UPDATE Questions SET IsActive = @p0 WHERE Id = @p1", nowActive, id);

            Flash.Set("Success", nowActive
                ? "Question " + q.Code + " was restored."
                : "Question " + q.Code + " was archived and is hidden from the dashboard counts.");
            Go("~/ManageQuestions.aspx");
        }

        // Delete archives the question instead when students have already answered it
        private void DeleteQuestion(int id)
        {
            Question q = Question.FindById(id);
            if (q == null)
            {
                Flash.Set("Error", "That question no longer exists.");
                Go("~/ManageQuestions.aspx");
                return;
            }

            bool answered = Db.Count("SELECT COUNT(*) FROM QuestionResponses WHERE QuestionId = @p0", id) > 0;
            if (answered)
            {
                Db.Execute("UPDATE Questions SET IsActive = 0 WHERE Id = @p0", id);
                Flash.Set("Success", "Question " + q.Code + " has student results, so it was archived instead of deleted. Their results are kept.");
                Go("~/ManageQuestions.aspx");
                return;
            }

            Db.Execute("DELETE FROM Questions WHERE Id = @p0", id);
            Flash.Set("Success", "Question " + q.Code + " was deleted.");
            Go("~/ManageQuestions.aspx");
        }

        // =====================================================
        // Helpers
        // =====================================================
        private List<QuestionRowVm> QueryQuestions()
        {
            var args = new List<object>();
            var where = new List<string>();

            if (FilterTopic.HasValue)
            {
                where.Add("q.TopicId = @p" + args.Count);
                args.Add(FilterTopic.Value);
            }
            if (!string.IsNullOrWhiteSpace(FilterDifficulty))
            {
                where.Add("q.Difficulty = @p" + args.Count);
                args.Add(FilterDifficulty);
            }
            if (!string.IsNullOrWhiteSpace(Search))
            {
                string s = Search.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
                string p = "@p" + args.Count;
                where.Add("(q.QuestionText LIKE " + p + " OR q.Code LIKE " + p + " OR q.CorrectAnswer LIKE " + p + ")");
                args.Add("%" + s + "%");
            }

            string sql =
                "SELECT TOP (" + MaxRows + ") q.Id, q.Code, q.TopicId, t.BadgeLabel, t.BadgeClass, q.QuestionText, " +
                "       q.CorrectAnswer, q.Difficulty, q.CommonMistake, q.IsActive, " +
                "       (SELECT COUNT(*) FROM QuestionResponses r WHERE r.QuestionId = q.Id) AS ResponseCount " +
                "FROM Questions q JOIN Topics t ON t.Id = q.TopicId " +
                (where.Count > 0 ? "WHERE " + string.Join(" AND ", where) + " " : "") +
                "ORDER BY t.SortOrder, q.Code";

            return Db.Query(sql, r => new QuestionRowVm
            {
                Id = r.Int("Id"),
                Code = r.StrOrEmpty("Code"),
                TopicId = r.Int("TopicId"),
                TopicBadge = r.StrOrEmpty("BadgeLabel"),
                TopicBadgeClass = r.StrOrEmpty("BadgeClass"),
                QuestionText = r.StrOrEmpty("QuestionText"),
                CorrectAnswer = r.StrOrEmpty("CorrectAnswer"),
                Difficulty = r.StrOrEmpty("Difficulty"),
                CommonMistake = r.Str("CommonMistake"),
                IsActive = r.Bool("IsActive"),
                ResponseCount = r.Int("ResponseCount")
            }, args.ToArray());
        }

        private static string NextCode(Topic topic)
        {
            int n = Db.Count("SELECT COUNT(*) FROM Questions WHERE TopicId = @p0", topic.Id) + 1;
            string code;
            do
            {
                code = "Q-" + topic.SortOrder + n.ToString("000");
                n++;
            }
            while (Db.Count("SELECT COUNT(*) FROM Questions WHERE Code = @p0", code) > 0);
            return code;
        }

        // ---------- helpers used by the Repeater in the .aspx ----------
        protected string MistakeNote(object commonMistake)
        {
            string text = commonMistake as string;
            if (string.IsNullOrWhiteSpace(text)) return "";
            return "<small class=\"mg-note\">Common mistake: " + Server.HtmlEncode(text) + "</small>";
        }

        protected string ConfirmDelete(object code, object responseCount)
        {
            bool hasResults = Convert.ToInt32(responseCount) > 0;
            return "return confirm('Delete question " + Util.JsString(Convert.ToString(code)) + "? " +
                   (hasResults ? "It has student results, so it will be archived instead." : "This cannot be undone.") + "');";
        }
    }
}
