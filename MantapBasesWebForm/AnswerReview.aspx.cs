using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class AnswerReviewPage : QuizPageBase
    {
        protected QuizResultRecord Result;
        protected bool WrongOnly;
        protected bool ShowAnswers;
        protected List<QuizReviewAnswer> Shown = new List<QuizReviewAnswer>();
        protected int CorrectCount;
        private int AttemptId { get { return Result.Id; } }

        protected List<PupilNoteVm> Notes = new List<PupilNoteVm>();
        protected int EditId;                       // > 0 while a note is being edited
        protected string InputCategory = "";
        protected string InputText = "";
        protected string NoteError;                 // server-side validation message
        protected bool NoteFocus;                   // scroll to the form after a failed save
        protected const int MinNote = PupilNotes.MinLength;
        protected const int MaxNote = PupilNotes.MaxLength;
        protected const int MaxNotes = PupilNotes.MaxPerAttempt;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked || InvalidQuizPost) return;
            ((PupilMaster)Master).ActiveNav = "quiz";
            ((PupilMaster)Master).PageHeading = "Answer review";
            int attemptId;
            int.TryParse(Request.QueryString["attempt"], out attemptId);
            Result = QuizData.FindResult(UserId, attemptId);
            if (Result == null) { Response.StatusCode = 404; Response.TrySkipIisCustomErrors = true; return; }
            WrongOnly = Request.QueryString["show"] == "wrong";
            ShowAnswers = SettingsService.Get().ShowAnswersAfterQuiz;
            CorrectCount = Result.Answers.Count(a => a.IsCorrect);
            Shown = WrongOnly ? Result.Answers.Where(a => !a.IsCorrect).ToList() : Result.Answers;
            PupilNotes.EnsureTable();
            if (IsPostBack && HandleNotePost(UserId)) return;

            if (!IsPostBack)
            {
                LoadFlash();
                int editId;
                if (int.TryParse(Request.QueryString["edit"], out editId)) LoadNoteForEdit(editId, UserId);
            }
            LoadNotes(UserId);
        }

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
            return "~/AnswerReview.aspx?attempt=" + AttemptId + (WrongOnly ? "&show=wrong" : "") + "#notes";
        }

        protected static string When(DateTime utc) { return PupilLevels.When(utc); }
        protected static string CategoryLabel(string category) { return PupilNotes.Label(category); }
    }
}
