using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;

namespace MantapBasesWebForm
{
    /// <summary>One note a pupil wrote about a quiz attempt.</summary>
    public class PupilNoteVm
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string CssClass { get { return "note-" + (Category ?? "note").ToLowerInvariant(); } }

        public static PupilNoteVm FromRecord(IDataRecord r)
        {
            return new PupilNoteVm
            {
                Id = r.Int("Id"),
                Category = r.StrOrEmpty("Category"),
                Text = r.StrOrEmpty("NoteText"),
                CreatedAt = r.Date("CreatedAt"),
                UpdatedAt = r.Str("UpdatedAt") == null ? (DateTime?)null : r.Date("UpdatedAt")
            };
        }
    }

    /// <summary>
    /// The PupilNotes table: pupils' own notes on a quiz attempt (Insert / Update / Delete).
    /// The table is created the first time it is needed, so no other file has to change.
    /// </summary>
    public static class PupilNotes
    {
        public const int MinLength = 5;
        public const int MaxLength = 500;
        public const int MaxPerAttempt = 20;

        /// <summary>Allowed note types (also enforced by a CHECK constraint in the database).</summary>
        public static readonly string[] Categories = { "Note", "Revise", "Question" };

        private static readonly object Sync = new object();
        private static bool _ready;

        public static void EnsureTable()
        {
            if (_ready) return;
            lock (Sync)
            {
                if (_ready) return;
                Db.Execute(@"
                    IF OBJECT_ID('PupilNotes','U') IS NULL
                    CREATE TABLE PupilNotes (
                      Id INT IDENTITY(1,1) PRIMARY KEY,
                      AttemptId INT NOT NULL REFERENCES QuizAttempts(Id) ON DELETE CASCADE,
                      UserId INT NOT NULL,
                      Category NVARCHAR(20) NOT NULL DEFAULT 'Note',
                      NoteText NVARCHAR(500) NOT NULL,
                      CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
                      UpdatedAt DATETIME2 NULL,
                      CONSTRAINT CK_PupilNotes_Category CHECK (Category IN ('Note','Revise','Question')),
                      CONSTRAINT CK_PupilNotes_Length CHECK (LEN(NoteText) >= 5))");
                _ready = true;
            }
        }

        /// <summary>Server-side validation. Returns an error message, or null when the note is valid.</summary>
        public static string Validate(string category, string text)
        {
            if (Array.IndexOf(Categories, category) < 0) return "Please choose a note type.";
            if (string.IsNullOrWhiteSpace(text)) return "Please write your note.";
            if (text.Length < MinLength) return "Your note must be at least " + MinLength + " characters.";
            if (text.Length > MaxLength) return "Your note must be " + MaxLength + " characters or fewer.";
            if (!Regex.IsMatch(text, "[A-Za-z0-9]")) return "Your note must contain some letters or numbers.";
            return null;
        }

        public static string Label(string category)
        {
            switch (category)
            {
                case "Revise": return "🔁 Need to revise";
                case "Question": return "❓ Ask my teacher";
                default: return "📝 Personal note";
            }
        }
    }

    /// <summary>One answered question on the feedback page.</summary>
    public class FeedbackQuestionVm
    {
        public int Number { get; set; }
        public string Code { get; set; }
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public string Difficulty { get; set; }
        public string CommonMistake { get; set; }
        public bool IsCorrect { get; set; }

        public string DiffClass
        {
            get
            {
                switch (Difficulty)
                {
                    case "Easy": return "diff-easy";
                    case "Medium": return "diff-medium";
                    default: return "diff-hots";
                }
            }
        }
    }

    /// <summary>
    /// Feedback for one quiz attempt of the signed-in pupil.
    /// Navigation: Attempt Quiz → Quiz Result → Feedback, and from My Progress → Quiz History.
    /// Open with QuizFeedback.aspx?attempt=ID (without an id the latest attempt is shown).
    /// </summary>
    public partial class QuizFeedbackPage : PageBase
    {
        private class AttemptRow
        {
            public int Id;
            public int TopicId;
            public string QuizTitle;
            public int Score;
            public string Status;
            public DateTime AttemptedAt;
            public string TopicName;
            public string BadgeLabel;
            public string BadgeClass;
        }

        protected bool Found;
        protected int AttemptId;
        protected string QuizTitle = "";
        protected string TopicName = "";
        protected string BadgeLabel = "";
        protected string BadgeClass = "badge-base2";
        protected string Status = "";
        protected DateTime AttemptedAt;
        protected int Score;
        protected int PassMark = 50;
        protected bool Passed;

        protected string Level = "";
        protected string LevelColor = "muted";
        protected string ScoreLabel = "";
        protected string ScoreClass = "";

        protected bool HasPrevious;
        protected int Change;              // difference from the previous attempt on the same topic

        protected bool ShowAnswers = true;
        protected List<FeedbackQuestionVm> Questions = new List<FeedbackQuestionVm>();
        protected int CorrectCount;
        protected int WrongCount;

        protected string Headline = "";
        protected string Message = "";
        protected List<string> Tips = new List<string>();

        protected bool IsPending { get { return Status == "Pending Review"; } }

        // ---------- My notes (insert / update / delete) ----------
        protected List<PupilNoteVm> Notes = new List<PupilNoteVm>();
        protected int EditId;                       // > 0 while a note is being edited
        protected string InputCategory = "";
        protected string InputText = "";
        protected string NoteError;                 // server-side validation message
        protected bool NoteFocus;                   // scroll to the form after a failed save
        protected int MinNote = PupilNotes.MinLength;
        protected int MaxNote = PupilNotes.MaxLength;
        protected int MaxNotes = PupilNotes.MaxPerAttempt;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            // Ties the page's ViewState to the signed-in user, so a form posted from another site is rejected (CSRF protection)
            ViewStateUserKey = "pupil-" + Auth.CurrentUserId;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            NoCache();
            Master.ActiveNav = "progress";
            Master.PageHeading = "Quiz Feedback";

            AppUser pupil = PupilLevels.CurrentPupil();
            if (pupil == null)
            {
                Go(Auth.IsAdmin ? "~/ManageStudents.aspx" : "~/LoginPage.aspx");
                return;
            }

            SiteSettings site = SettingsService.Get();
            PassMark = site.PassMark;
            ShowAnswers = site.ShowAnswersAfterQuiz;

            int requestedId;
            if (!int.TryParse(Request.QueryString["attempt"], out requestedId))
            {
                object latest = Db.Scalar(
                    "SELECT TOP 1 Id FROM QuizAttempts WHERE UserId = @p0 ORDER BY AttemptedAt DESC", pupil.Id);
                requestedId = latest == null ? 0 : Convert.ToInt32(latest);
            }

            // The UserId check means a pupil can only open their own attempts
            AttemptRow a = Db.QueryOne(
                @"SELECT a.Id, a.TopicId, a.QuizTitle, a.ScorePercent, a.Status, a.AttemptedAt,
                         t.Name AS TopicName, t.BadgeLabel, t.BadgeClass
                  FROM QuizAttempts a
                  LEFT JOIN Topics t ON t.Id = a.TopicId
                  WHERE a.Id = @p0 AND a.UserId = @p1",
                r => new AttemptRow
                {
                    Id = r.Int("Id"),
                    TopicId = r.Int("TopicId"),
                    QuizTitle = r.StrOrEmpty("QuizTitle"),
                    Score = r.Int("ScorePercent"),
                    Status = r.StrOrEmpty("Status"),
                    AttemptedAt = r.Date("AttemptedAt"),
                    TopicName = r.Str("TopicName") ?? "Topic",
                    BadgeLabel = r.Str("BadgeLabel") ?? "Topic",
                    BadgeClass = r.Str("BadgeClass") ?? "badge-base2"
                },
                requestedId, pupil.Id);

            if (a == null) return;   // Found stays false: the page shows a "not found" message

            Found = true;
            AttemptId = a.Id;
            QuizTitle = a.QuizTitle;
            TopicName = a.TopicName;
            BadgeLabel = a.BadgeLabel;
            BadgeClass = a.BadgeClass;
            Status = a.Status;
            AttemptedAt = a.AttemptedAt;
            Score = a.Score;
            Passed = Score >= PassMark;

            // ----- My notes: handle Add / Save / Delete, or open a note for editing -----
            PupilNotes.EnsureTable();
            if (IsPostBack)
            {
                if (HandleNotePost(pupil.Id)) return;   // saved or deleted: redirected back to this page
            }
            else
            {
                LoadFlash();
                int editId;
                if (int.TryParse(Request.QueryString["edit"], out editId)) LoadNoteForEdit(editId, pupil.Id);
            }
            LoadNotes(pupil.Id);

            PupilLevels.MasteryLevel(Score, out Level, out LevelColor);
            PupilLevels.ScoreBadge(Score, out ScoreLabel, out ScoreClass);

            // Compare with the previous attempt on the same topic
            object previous = Db.Scalar(
                @"SELECT TOP 1 ScorePercent FROM QuizAttempts
                  WHERE UserId = @p0 AND TopicId = @p1 AND AttemptedAt < @p2 AND Id <> @p3
                  ORDER BY AttemptedAt DESC",
                pupil.Id, a.TopicId, a.AttemptedAt, a.Id);
            if (previous != null)
            {
                HasPrevious = true;
                Change = Score - Convert.ToInt32(previous);
            }

            LoadQuestions();
            BuildFeedback();
        }

        private void LoadQuestions()
        {
            int n = 0;
            Questions = Db.Query(
                @"SELECT q.Code, q.QuestionText, q.CorrectAnswer, q.Difficulty, q.CommonMistake, r.IsCorrect
                  FROM QuestionResponses r
                  INNER JOIN Questions q ON q.Id = r.QuestionId
                  WHERE r.AttemptId = @p0
                  ORDER BY r.Id",
                r => new FeedbackQuestionVm
                {
                    Number = ++n,
                    Code = r.StrOrEmpty("Code"),
                    QuestionText = r.StrOrEmpty("QuestionText"),
                    CorrectAnswer = r.StrOrEmpty("CorrectAnswer"),
                    Difficulty = r.StrOrEmpty("Difficulty"),
                    CommonMistake = r.Str("CommonMistake"),
                    IsCorrect = r.Bool("IsCorrect")
                },
                AttemptId);

            CorrectCount = Questions.FindAll(q => q.IsCorrect).Count;
            WrongCount = Questions.Count - CorrectCount;
        }

        private void BuildFeedback()
        {
            if (Score >= 90)
            {
                Headline = "Excellent work! 🎉";
                Message = "You have mastered " + TopicName + ". Try a HOTS challenge or move on to the next topic.";
            }
            else if (Score >= 75)
            {
                Headline = "Great job! 👏";
                Message = "You have a strong grasp of " + TopicName + ". Review the questions you missed to reach Excellent.";
            }
            else if (Passed)
            {
                Headline = "Good effort, you passed ✅";
                Message = "You reached the pass mark of " + PassMark + "%. Go through the feedback below and try again to improve your score.";
            }
            else
            {
                Headline = "Keep practising 💪";
                Message = "You scored below the pass mark of " + PassMark + "%. Re-read the " + TopicName +
                          " lesson, check the corrections below and attempt the quiz again.";
            }

            int wrongEasy = Questions.FindAll(q => !q.IsCorrect && q.Difficulty == "Easy").Count;
            int wrongMedium = Questions.FindAll(q => !q.IsCorrect && q.Difficulty == "Medium").Count;
            int wrongHots = Questions.FindAll(q => !q.IsCorrect && q.Difficulty == "HOTS").Count;

            if (wrongEasy > 0)
                Tips.Add("Revise the basic method: write the place values (base⁰, base¹, base²…) under each digit before converting.");
            if (wrongMedium > 0)
                Tips.Add("For addition and conversion between two bases, convert to base 10 first, then to the target base.");
            if (wrongHots > 0)
                Tips.Add("HOTS questions: when borrowing or carrying, use the value of the base (2, 5 or 8), not 10.");
            if (WrongCount == 0 && Questions.Count > 0)
                Tips.Add("Perfect score! Challenge yourself with a harder topic.");
            if (HasPrevious && Change < 0)
                Tips.Add("Your score dropped from your last attempt on this topic. Take your time and check each step.");
        }

        // =====================================================
        // My notes — Insert, Update, Delete (+ server-side validation)
        // =====================================================

        /// <summary>Handles the Add/Save and Delete buttons. Returns true when the page redirected.</summary>
        private bool HandleNotePost(int userId)
        {
            // ----- DELETE -----
            string deleteValue = Request.Form["DeleteNote"];
            if (!string.IsNullOrEmpty(deleteValue))
            {
                int noteId;
                int deleted = int.TryParse(deleteValue, out noteId)
                    ? Db.Execute("DELETE FROM PupilNotes WHERE Id = @p0 AND UserId = @p1 AND AttemptId = @p2",
                                 noteId, userId, AttemptId)
                    : 0;
                if (deleted > 0) Flash.Set("Success", "Your note was deleted.");
                else Flash.Set("Error", "That note no longer exists.");
                Go(NotesUrl());
                return true;
            }

            if (Request.Form["SaveNote"] == null) return false;   // some other postback (e.g. Log Out)

            int editId;
            int.TryParse(FormValue("NoteId"), out editId);
            EditId = editId;
            InputCategory = FormValue("NoteCategory");
            InputText = FormValue("NoteText");
            string text = InputText.Trim();

            // ----- server-side validation (never trust the browser checks alone) -----
            string error = PupilNotes.Validate(InputCategory, text);

            if (error == null && editId == 0 &&
                Db.Count("SELECT COUNT(*) FROM PupilNotes WHERE AttemptId = @p0 AND UserId = @p1", AttemptId, userId) >= MaxNotes)
                error = "You can keep up to " + MaxNotes + " notes for one quiz attempt. Delete an old note first.";

            if (error == null && editId > 0 &&
                Db.Count("SELECT COUNT(*) FROM PupilNotes WHERE Id = @p0 AND UserId = @p1 AND AttemptId = @p2", editId, userId, AttemptId) == 0)
                error = "That note no longer exists, so it could not be updated.";

            if (error != null)
            {
                NoteError = error;      // shown above the form; the typed values are kept
                NoteFocus = true;
                return false;
            }

            if (editId == 0)
            {
                // ----- INSERT -----
                Db.Execute(
                    "INSERT INTO PupilNotes (AttemptId, UserId, Category, NoteText) VALUES (@p0, @p1, @p2, @p3)",
                    AttemptId, userId, InputCategory, text);
                Flash.Set("Success", "Your note was added.");
            }
            else
            {
                // ----- UPDATE -----
                Db.Execute(
                    @"UPDATE PupilNotes SET Category = @p0, NoteText = @p1, UpdatedAt = SYSUTCDATETIME()
                      WHERE Id = @p2 AND UserId = @p3 AND AttemptId = @p4",
                    InputCategory, text, editId, userId, AttemptId);
                Flash.Set("Success", "Your note was updated.");
            }

            // Post/Redirect/Get: refreshing the page will not save the note twice
            Go(NotesUrl());
            return true;
        }

        private void LoadNoteForEdit(int noteId, int userId)
        {
            PupilNoteVm note = Db.QueryOne(
                "SELECT Id, Category, NoteText, CreatedAt, UpdatedAt FROM PupilNotes WHERE Id = @p0 AND UserId = @p1 AND AttemptId = @p2",
                PupilNoteVm.FromRecord, noteId, userId, AttemptId);
            if (note == null) return;   // not this pupil's note: stay in "add" mode
            EditId = note.Id;
            InputCategory = note.Category;
            InputText = note.Text;
        }

        private void LoadNotes(int userId)
        {
            Notes = Db.Query(
                @"SELECT Id, Category, NoteText, CreatedAt, UpdatedAt FROM PupilNotes
                  WHERE AttemptId = @p0 AND UserId = @p1
                  ORDER BY CreatedAt DESC",
                PupilNoteVm.FromRecord, AttemptId, userId);
        }

        private string NotesUrl()
        {
            return "~/QuizFeedback.aspx?attempt=" + AttemptId + "#notes";
        }

        // ---------- helpers used by the .aspx ----------
        protected static string When(DateTime utc) { return PupilLevels.When(utc); }
        protected static string CategoryLabel(string category) { return PupilNotes.Label(category); }

        protected string ChangeText
        {
            get
            {
                if (!HasPrevious) return "First attempt on this topic";
                if (Change > 0) return "↑ +" + Change + "% from your last attempt";
                if (Change < 0) return "↓ −" + Math.Abs(Change) + "% from your last attempt";
                return "Same score as your last attempt";
            }
        }

        protected string ChangeClass
        {
            get { return !HasPrevious || Change == 0 ? "" : Change > 0 ? "trend-up" : "trend-down"; }
        }
    }
}
