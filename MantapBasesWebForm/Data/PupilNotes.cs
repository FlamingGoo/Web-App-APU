using System;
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
                case "Question": return "❓ Question to ask";
                default: return "📝 Personal note";
            }
        }
    }
}
