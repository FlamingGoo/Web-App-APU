<%@ Page Title="Answer Review | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="AnswerReview.aspx.cs" Inherits="MantapBasesWebForm.AnswerReviewPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="quiz-shell">
<% if (Result == null) { %><section class="quiz-panel"><h1>Review not found</h1><p>This attempt is unavailable or belongs to another student.</p><a class="quiz-button secondary" href="PupilProgress.aspx">My progress</a></section>
<% } else { %>
    <div class="quiz-page-heading"><div><span class="quiz-eyebrow">RESULTS &amp; REVIEW</span><h1>Review your answers</h1><p><%: Result.Title %> · <%: CorrectCount %> of <%: Result.Answers.Count %> correct</p></div><a class="quiz-button secondary" href="QuizResult.aspx?attempt=<%: Result.Id %>">← Back to result</a></div>
    <nav class="quiz-filter" aria-label="Filter answers"><a href="AnswerReview.aspx?attempt=<%: Result.Id %>" class="<%= !WrongOnly ? "active" : "" %>">All answers (<%: Result.Answers.Count %>)</a><a href="AnswerReview.aspx?attempt=<%: Result.Id %>&amp;show=wrong" class="<%= WrongOnly ? "active" : "" %>">Incorrect / unanswered (<%: Result.Answers.Count - CorrectCount %>)</a></nav>
    <% if (!ShowAnswers) { %><div class="quiz-alert">Correct answers and worked explanations are currently hidden by the administrator.</div><% } %>
    <% foreach (var answer in Shown) { %>
    <article class="quiz-panel quiz-review-card <%= answer.IsCorrect ? "correct" : "incorrect" %>">
        <div class="quiz-card-top"><span class="quiz-label">QUESTION <%: Result.Answers.IndexOf(answer) + 1 %></span><span class="quiz-verdict <%= answer.IsCorrect ? "correct" : "incorrect" %>"><%: answer.IsCorrect ? "✓ Correct" : "✕ Incorrect" %></span></div>
        <h2><%: answer.Question %></h2><div class="quiz-answer-comparison"><div><span>Your answer</span><strong><%: answer.Submitted ?? (Result.DurationSeconds.HasValue ? "Not answered" : "Not recorded for this older attempt") %></strong></div><% if (ShowAnswers && !answer.IsCorrect) { %><div class="expected"><span>Correct answer</span><strong><%: answer.Correct %></strong></div><% } %></div>
        <% if (ShowAnswers && !answer.IsCorrect) { %><div class="quiz-explanation"><h3><%: answer.Submitted == null ? "How to solve it" : "Why this answer is incorrect" %></h3><p><%: answer.Explanation %></p></div><% } %>
    </article>
    <% } %>
    <% if (Shown.Count == 0) { %><section class="quiz-panel"><h2><%: WrongOnly ? "No incorrect answers" : "No recorded answers" %></h2><p><%: WrongOnly ? "You answered every question correctly." : "There are no question records for this attempt." %></p></section><% } %>
    <section class="quiz-panel review-notes" id="notes">
        <div class="section-header">
            <div class="section-title">
                <span class="title-icon">🗒️</span>
                <div>
                    <h2>Personal notes</h2>
                    <p>Keep private notes about this attempt and questions to ask later.</p>
                </div>
            </div>
            <span class="sub-text"><%: Notes.Count %> / <%: MaxNotes %> notes</span>
        </div>

        <% if (FlashSuccess != null) { %>
        <div class="pm-alert success" role="status">✓ <%: FlashSuccess %></div>
        <% } %>
        <% if (FlashError != null) { %>
        <div class="pm-alert error" role="alert"><%: FlashError %></div>
        <% } %>

        <div class="note-form" id="noteForm" data-min="<%: MinNote %>" data-max="<%: MaxNote %>">
            <h3 class="note-form-title"><%: EditId > 0 ? "✏️ Edit note" : "➕ Add a note" %></h3>

            <% if (NoteError != null) { %>
            <div class="pm-alert error" role="alert"><%: NoteError %></div>
            <% } %>

            <input type="hidden" name="NoteId" value="<%: EditId %>" />

            <div class="pm-field">
                <label for="noteCategory">Type</label>
                <select id="noteCategory" name="NoteCategory" required="required" aria-describedby="noteCategoryError">
                    <option value="">-- Choose a type --</option>
                    <option value="Note" <%= SelectedIf(InputCategory == "Note") %>>📝 Personal note</option>
                    <option value="Revise" <%= SelectedIf(InputCategory == "Revise") %>>🔁 Need to revise</option>
                    <option value="Question" <%= SelectedIf(InputCategory == "Question") %>>❓ Question to ask</option>
                </select>
                <small class="pm-error" id="noteCategoryError"></small>
            </div>

            <div class="pm-field">
                <label for="noteText">Note <span class="pm-hint">(<%: MinNote %>–<%: MaxNote %> characters)</span></label>
                <textarea id="noteText" name="NoteText" rows="4" required="required"
                          minlength="<%: MinNote %>" maxlength="<%: MaxNote %>" aria-describedby="noteTextError"
                          placeholder="e.g. I keep borrowing 10 instead of 5. Revise Base 5 subtraction before the next quiz."><%: InputText %></textarea>
                <div class="note-meta">
                    <small class="pm-error" id="noteTextError"></small>
                    <small class="note-counter" id="noteCounter">0 / <%: MaxNote %></small>
                </div>
            </div>

            <div class="pm-actions">
                <% if (EditId > 0) { %>
                <a class="pm-btn ghost" href="AnswerReview.aspx?attempt=<%: Result.Id %><%= WrongOnly ? "&amp;show=wrong" : "" %>#notes">Cancel</a>
                <% } %>
                <button type="submit" class="pm-btn primary" id="saveNote" name="SaveNote" value="1">
                    <%: EditId > 0 ? "Save changes" : "Add note" %>
                </button>
            </div>
        </div>

        <div class="note-list">
            <% foreach (var n in Notes) { %>
            <article class="note-item <%: n.Id == EditId ? "editing" : "" %>">
                <div class="note-top">
                    <span class="note-type <%: n.CssClass %>"><%: CategoryLabel(n.Category) %></span>
                    <small class="text-muted">
                        <%: When(n.CreatedAt) %><%: n.UpdatedAt.HasValue ? " · edited " + When(n.UpdatedAt.Value) : "" %>
                    </small>
                </div>
                <p class="note-text"><%: n.Text %></p>
                <div class="quiz-actions">
                    <a class="quiz-button secondary" href="AnswerReview.aspx?attempt=<%: Result.Id %><%= WrongOnly ? "&amp;show=wrong" : "" %>&amp;edit=<%: n.Id %>#notes">Edit</a>
                    <button type="submit" class="quiz-button secondary" name="DeleteNote" value="<%: n.Id %>"
                            formnovalidate="formnovalidate"
                            onclick="return confirm('Delete this note? This cannot be undone.');">Delete</button>
                </div>
            </article>
            <% } %>
            <% if (Notes.Count == 0) { %>
            <p class="quiz-caption">No notes yet. Add one above. For example, write down the mistake you made in a question so you remember it next time.</p>
            <% } %>
        </div>
    </section>
    <div class="quiz-actions review-footer"><a class="quiz-button secondary" href="QuizImprove.aspx?attempt=<%: Result.Id %>">How to improve</a><a class="quiz-button" href="AttemptQuiz.aspx?topicId=<%: Result.TopicId %>">Back to quiz selection →</a></div>
<% } %>
</div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script>
        // Client-side validation for the "My notes" form (the server checks the same rules again)
        (function () {
            var form = document.getElementById('noteForm');
            if (!form) return;
            var category = document.getElementById('noteCategory');
            var text = document.getElementById('noteText');
            var counter = document.getElementById('noteCounter');
            var save = document.getElementById('saveNote');
            var min = parseInt(form.getAttribute('data-min'), 10);
            var max = parseInt(form.getAttribute('data-max'), 10);

            function showError(field, errorId, message) {
                document.getElementById(errorId).textContent = message || '';
                field.classList.toggle('invalid', !!message);
                field.setAttribute('aria-invalid', message ? 'true' : 'false');
            }

            function updateCounter() {
                var length = text.value.trim().length;
                counter.textContent = length + ' / ' + max;
                counter.classList.toggle('over', length > max);
            }

            function validate() {
                var ok = true;
                if (!category.value) { showError(category, 'noteCategoryError', 'Please choose a note type.'); ok = false; }
                else showError(category, 'noteCategoryError', '');

                var value = text.value.trim(), message = '';
                if (value.length === 0) message = 'Please write your note.';
                else if (value.length < min) message = 'Your note must be at least ' + min + ' characters (' + value.length + ' so far).';
                else if (value.length > max) message = 'Your note must be ' + max + ' characters or fewer.';
                else if (!/[A-Za-z0-9]/.test(value)) message = 'Your note must contain some letters or numbers.';
                showError(text, 'noteTextError', message);
                return ok && !message;
            }

            text.addEventListener('input', function () {
                updateCounter();
                if (text.classList.contains('invalid')) validate();   // clear the error as soon as it is fixed
            });
            category.addEventListener('change', function () {
                if (category.classList.contains('invalid')) validate();
            });
            save.addEventListener('click', function (e) {
                if (!validate()) {
                    e.preventDefault();
                    (category.classList.contains('invalid') ? category : text).focus();
                }
            });

            updateCounter();
            <% if (NoteFocus || EditId > 0) { %>
            document.getElementById('notes').scrollIntoView();
            text.focus();
            <% } %>
        })();
    </script>
</asp:Content>
