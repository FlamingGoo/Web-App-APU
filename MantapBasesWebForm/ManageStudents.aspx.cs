using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace MantapBasesWebForm
{
    public class StudentRowVm
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string School { get; set; }
        public int AttemptCount { get; set; }
        public int AverageScore { get; set; }     // -1 = no attempts yet
        public DateTime CreatedAt { get; set; }
    }

    public class StudentAttemptVm
    {
        public int Id { get; set; }
        public bool IsPending { get; set; }
        public string TopicName { get; set; }
        public string QuizTitle { get; set; }
        public int Score { get; set; }
        public string Status { get; set; }
        public DateTime AttemptedAt { get; set; }
    }

    public class StudentTopicVm
    {
        public string TopicName { get; set; }
        public int Attempts { get; set; }
        public int Average { get; set; }
        public int Best { get; set; }
    }

    public partial class ManageStudentsPage : PageBase
    {
        // Values shown in the add / edit window (filled from the posted form after an error)
        protected int InputId;
        protected string InputFullName = "";
        protected string InputUsername = "";
        protected string InputEmail = "";
        protected string InputSchool = "";

        protected bool ShowForm;
        protected string FormError = "";
        protected string Search = "";
        protected int TotalCount;
        protected int ShownCount;
        protected int MinPassword = 8;
        protected int PassMark = 50;

        // Progress record of one student (?view=ID)
        protected AppUser ViewStudent;
        protected List<StudentAttemptVm> ViewAttempts = new List<StudentAttemptVm>();
        protected List<StudentTopicVm> ViewTopics = new List<StudentTopicVm>();
        protected int ViewCount;
        protected int ViewAverage;
        protected int ViewBest;

        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "students";
            Master.PageHeading = "Manage Students";

            SiteSettings site = SettingsService.Get();
            MinPassword = site.MinPasswordLength;
            PassMark = site.PassMark;

            // The progress record must exist on postbacks too, so its buttons can raise events
            phProgress.Visible = Request.QueryString["view"] != null;

            if (!IsPostBack)
            {
                LoadFlash();
                Search = (Request.QueryString["Search"] ?? "").Trim();
                LoadStudents();

                int viewId;
                if (int.TryParse(Request.QueryString["view"], out viewId)) LoadProgress(viewId);
                if (ViewStudent == null) phProgress.Visible = false;

                if (Request.QueryString["add"] == "true") ShowForm = true;
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            formSubmit.Text = InputId > 0 ? "Save changes" : "Create account";
            if (ViewStudent == null) phProgress.Visible = false;
        }

        // =====================================================
        // Create or update an account
        // =====================================================
        protected void formSubmit_Click(object sender, EventArgs e)
        {
            int id;
            int.TryParse(FormValue("Input.Id"), out id);
            InputId = id;
            InputFullName = FormValue("Input.FullName");
            InputUsername = FormValue("Input.Username");
            InputEmail = FormValue("Input.Email");
            InputSchool = FormValue("Input.School");
            string password = FormValue("Input.Password");

            string name = InputFullName.Trim();
            string username = InputUsername.Trim();
            string email = InputEmail.Trim().ToLowerInvariant();
            string school = InputSchool.Trim();
            bool isNew = id == 0;

            string error = null;
            if (name.Length < 2 || name.Length > 100)
                error = "Full name must be between 2 and 100 characters.";
            else if (!Regex.IsMatch(username, @"^[A-Za-z0-9_.\-]{3,50}$"))
                error = "Username must be 3 to 50 characters: letters, numbers, dot, dash or underscore.";
            else if (email.Length > 100 || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                error = "Enter a valid email address.";
            else if (school.Length > 150)
                error = "Class or school must be 150 characters or fewer.";
            else if ((isNew || password.Length > 0) && password.Length < MinPassword)
                error = isNew
                    ? "Enter a password of at least " + MinPassword + " characters."
                    : "The new password must be at least " + MinPassword + " characters.";
            else if (Db.Count("SELECT COUNT(*) FROM Users WHERE Username = @p0 AND Id <> @p1", username, id) > 0)
                error = "That username is already taken.";
            else if (Db.Count("SELECT COUNT(*) FROM Users WHERE Email = @p0 AND Id <> @p1", email, id) > 0)
                error = "That email address is already registered.";

            if (!isNew && error == null)
            {
                AppUser existing = AppUser.FindById(id);
                if (existing == null || existing.Role != "pupil")
                {
                    Flash.Set("Error", "That student no longer exists.");
                    Go("~/ManageStudents.aspx");
                    return;
                }
            }

            if (error != null)
            {
                FormError = error;
                ShowForm = true;
                Search = (Request.QueryString["Search"] ?? "").Trim();
                LoadStudents();
                return;
            }

            if (isNew)
            {
                Db.Execute(
                    @"INSERT INTO Users (Username, Email, FullName, School, PasswordHash, Role)
                      VALUES (@p0, @p1, @p2, @p3, @p4, 'pupil')",
                    username, email, name, school.Length == 0 ? null : school, Auth.HashPassword(password));
                Flash.Set("Success", "Student account \"" + username + "\" was created.");
            }
            else
            {
                Db.Execute(
                    "UPDATE Users SET Username = @p0, Email = @p1, FullName = @p2, School = @p3 WHERE Id = @p4",
                    username, email, name, school.Length == 0 ? null : school, id);
                if (password.Length > 0)
                    Db.Execute("UPDATE Users SET PasswordHash = @p0 WHERE Id = @p1", Auth.HashPassword(password), id);

                Flash.Set("Success", "Student \"" + name + "\" was updated" +
                    (password.Length > 0 ? " and the password was reset." : "."));
            }
            Go("~/ManageStudents.aspx");
        }

        // =====================================================
        // Delete (button in each row)
        // =====================================================
        protected void rptStudents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName != "delete") return;

            AppUser student = AppUser.FindById(id);
            if (student == null || student.Role != "pupil")
            {
                Flash.Set("Error", "That student no longer exists.");
                Go("~/ManageStudents.aspx");
                return;
            }

            int attempts = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0", id);
            Db.Execute("DELETE FROM Users WHERE Id = @p0", id);   // quiz attempts are removed by the database cascade

            Flash.Set("Success", "Student \"" + student.FullName + "\" and " + attempts + " quiz attempt(s) were deleted.");
            Go("~/ManageStudents.aspx");
        }

        // "Mark reviewed" button in the progress record
        protected void rptAttempts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int attemptId;
            if (e.CommandName != "review" || !int.TryParse(Convert.ToString(e.CommandArgument), out attemptId)) return;

            object owner = Db.Scalar("SELECT UserId FROM QuizAttempts WHERE Id = @p0", attemptId);
            int studentId = owner == null ? 0 : Convert.ToInt32(owner);
            Db.Execute("UPDATE QuizAttempts SET Status = 'Completed' WHERE Id = @p0 AND Status = 'Pending Review'", attemptId);

            Flash.Set("Success", "The attempt was marked as reviewed.");
            Go("~/ManageStudents.aspx?view=" + studentId);
        }

        // =====================================================
        // Data
        // =====================================================
        private void LoadStudents()
        {
            TotalCount = Db.Count("SELECT COUNT(*) FROM Users WHERE Role = 'pupil'");

            string like = "%" + Search + "%";
            List<StudentRowVm> rows = Db.Query(
                @"SELECT u.Id, u.FullName, u.Username, u.Email, u.School, u.CreatedAt,
                         (SELECT COUNT(*) FROM QuizAttempts a WHERE a.UserId = u.Id) AS AttemptCount,
                         ISNULL((SELECT AVG(CAST(a.ScorePercent AS float)) FROM QuizAttempts a WHERE a.UserId = u.Id), -1) AS AvgScore
                  FROM Users u
                  WHERE u.Role = 'pupil'
                    AND (@p0 = '' OR u.FullName LIKE @p1 OR u.Username LIKE @p1 OR u.Email LIKE @p1 OR ISNULL(u.School, '') LIKE @p1)
                  ORDER BY u.FullName",
                r => new StudentRowVm
                {
                    Id = r.Int("Id"),
                    FullName = r.StrOrEmpty("FullName"),
                    Username = r.StrOrEmpty("Username"),
                    Email = r.StrOrEmpty("Email"),
                    School = r.StrOrEmpty("School"),
                    CreatedAt = r.Date("CreatedAt"),
                    AttemptCount = r.Int("AttemptCount"),
                    AverageScore = (int)Math.Round(r.Dbl("AvgScore"))
                },
                Search, like);

            ShownCount = rows.Count;
            rptStudents.DataSource = rows;
            rptStudents.DataBind();
            phEmpty.Visible = rows.Count == 0;
        }

        private void LoadProgress(int studentId)
        {
            AppUser student = AppUser.FindById(studentId);
            if (student == null || student.Role != "pupil") return;
            ViewStudent = student;

            ViewAttempts = Db.Query(
                @"SELECT TOP (15) a.Id, t.Name AS TopicName, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt
                  FROM QuizAttempts a LEFT JOIN Topics t ON t.Id = a.TopicId
                  WHERE a.UserId = @p0 ORDER BY a.AttemptedAt DESC",
                r => new StudentAttemptVm
                {
                    Id = r.Int("Id"),
                    IsPending = r.StrOrEmpty("Status") == "Pending Review",
                    TopicName = r.StrOrEmpty("TopicName"),
                    QuizTitle = r.StrOrEmpty("QuizTitle"),
                    Score = r.Int("ScorePercent"),
                    Status = r.StrOrEmpty("Status"),
                    AttemptedAt = r.Date("AttemptedAt")
                }, studentId);

            ViewTopics = Db.Query(
                @"SELECT t.Name AS TopicName, COUNT(*) AS Attempts,
                         AVG(CAST(a.ScorePercent AS float)) AS Average, MAX(a.ScorePercent) AS Best
                  FROM QuizAttempts a INNER JOIN Topics t ON t.Id = a.TopicId
                  WHERE a.UserId = @p0 GROUP BY t.Name ORDER BY t.Name",
                r => new StudentTopicVm
                {
                    TopicName = r.StrOrEmpty("TopicName"),
                    Attempts = r.Int("Attempts"),
                    Average = (int)Math.Round(r.Dbl("Average")),
                    Best = r.Int("Best")
                }, studentId);

            phProgress.Visible = true;
            rptAttempts.DataSource = ViewAttempts;
            rptAttempts.DataBind();
            phNoAttempts.Visible = ViewAttempts.Count == 0;

            ViewCount = Db.Count("SELECT COUNT(*) FROM QuizAttempts WHERE UserId = @p0", studentId);
            if (ViewCount > 0)
            {
                ViewAverage = (int)Math.Round(Db.Average("SELECT AVG(CAST(ScorePercent AS float)) FROM QuizAttempts WHERE UserId = @p0", studentId));
                ViewBest = Db.Count("SELECT MAX(ScorePercent) FROM QuizAttempts WHERE UserId = @p0", studentId);
            }
        }

        // ---------- helpers used by the .aspx ----------
        protected static string When(DateTime utc)
        {
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("d MMM yyyy, HH:mm");
        }

        protected string ScoreBadge(int score)
        {
            if (score < 0) return "<span class=\"badge-status\">No attempts</span>";
            string cls = score >= PassMark ? "status-green" : "status-orange";
            return "<span class=\"badge-status " + cls + "\">" + score + "%</span>";
        }

        protected string ConfirmDelete(object name, object attempts)
        {
            return "return confirm('Delete the student \"" + Util.JsString(Convert.ToString(name)) + "\" and " +
                   Convert.ToString(attempts) + " quiz attempt(s)? This cannot be undone.');";
        }
    }
}
