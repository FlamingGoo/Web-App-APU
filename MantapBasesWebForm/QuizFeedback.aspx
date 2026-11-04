<%@ Page Title="Quiz Feedback | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="QuizFeedback.aspx.cs" Inherits="MantapBasesWebForm.QuizFeedbackPage" %>
<%@ MasterType VirtualPath="~/Pupil.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
            <div class="dashboard-body">

                <% if (!Found) { %>
                <!-- ============ NOTHING TO SHOW ============ -->
                <section class="section-card">
                    <div class="mg-header">
                        <div>
                            <h2>No feedback to show</h2>
                            <p>This quiz attempt was not found, or you have not attempted any quiz yet.</p>
                        </div>
                        <a href="PupilProgress.aspx" class="mg-btn">&larr; Back to My Progress</a>
                    </div>
                </section>
                <% } else { %>

                <!-- ============ RESULT BANNER ============ -->
                <section class="welcome-banner">
                    <div class="banner-content">
                        <span class="banner-tag"><%: BadgeLabel.ToUpper() %> • <%: When(AttemptedAt).ToUpper() %></span>
                        <h1><%: Headline %></h1>
                        <p><%: Message %></p>
                    </div>
                    <div class="banner-actions">
                        <a href="PupilProgress.aspx" class="btn btn-banner-outline">&larr; My Progress</a>
                    </div>
                </section>

                <% if (IsPending) { %>
                <div class="pm-alert success">⏳ This attempt is <strong>pending review</strong>. Your teacher will go through it and may contact you about it.</div>
                <% } %>

                <!-- ============ SCORE SUMMARY ============ -->
                <section class="stats-grid">
                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Your Score</span>
                            <span class="stat-icon icon-purple">🎯</span>
                        </div>
                        <div class="stat-value"><%: Score %>% <small><%: QuizTitle %></small></div>
                        <div class="stat-footer <%: ChangeClass %>"><span><%: ChangeText %></span></div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Level</span>
                            <span class="stat-icon icon-blue">⭐</span>
                        </div>
                        <div class="stat-value level-value <%: "text-" + LevelColor %>"><%: Level %></div>
                        <div class="progress-bar-bg"><div class="progress-fill <%: "fill-" + LevelColor %>" style="width: <%: Score %>%;"></div></div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Correct Answers</span>
                            <span class="stat-icon icon-green">✅</span>
                        </div>
                        <div class="stat-value"><%: CorrectCount %> / <%: Questions.Count %> <small>questions</small></div>
                        <div class="stat-footer"><%: WrongCount %> to review</div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Result</span>
                            <span class="stat-icon icon-orange">📋</span>
                        </div>
                        <div class="stat-value"><span class="badge-status <%: Passed ? "status-green" : "status-orange" %> result-badge"><%: Passed ? "PASSED" : "NOT PASSED" %></span></div>
                        <div class="stat-footer">Pass mark: <%: PassMark %>%</div>
                    </div>
                </section>

                <!-- ============ TIPS ============ -->
                <% if (Tips.Count > 0) { %>
                <section class="section-card">
                    <div class="section-header">
                        <div class="section-title">
                            <span class="title-icon">💡</span>
                            <div>
                                <h2>How to improve</h2>
                                <p>Tips based on the questions you got wrong in <%: TopicName %>.</p>
                            </div>
                        </div>
                    </div>
                    <ul class="fb-tips">
                        <% foreach (var tip in Tips) { %>
                        <li><%: tip %></li>
                        <% } %>
                    </ul>
                </section>
                <% } %>

                <!-- ============ QUESTION-BY-QUESTION FEEDBACK ============ -->
                <section class="section-card">
                    <div class="section-header">
                        <div class="section-title">
                            <span class="title-icon">🧾</span>
                            <div>
                                <h2>Question feedback</h2>
                                <p><%: ShowAnswers ? "Check each question and the correct answer." : "Your teacher has hidden the correct answers for now." %></p>
                            </div>
                        </div>
                        <span class="sub-text"><span class="base-badge <%: BadgeClass %>"><%: TopicName %></span></span>
                    </div>

                    <div class="fb-list">
                        <% foreach (var q in Questions) { %>
                        <article class="fb-item <%: q.IsCorrect ? "correct" : "wrong" %>">
                            <div class="fb-num"><%: q.Number %></div>
                            <div class="fb-body">
                                <div class="fb-top">
                                    <span class="diff-pill <%: q.DiffClass %>"><%: q.Difficulty %></span>
                                    <small class="text-muted"><%: q.Code %></small>
                                    <span class="badge-status <%: q.IsCorrect ? "status-green" : "status-orange" %> fb-result">
                                        <%: q.IsCorrect ? "✓ Correct" : "✗ Incorrect" %>
                                    </span>
                                </div>
                                <p class="fb-question"><%: q.QuestionText %></p>

                                <% if (ShowAnswers) { %>
                                <div class="fb-answer">Correct answer: <strong><%: q.CorrectAnswer %></strong></div>
                                <% } %>

                                <% if (!q.IsCorrect && !string.IsNullOrEmpty(q.CommonMistake)) { %>
                                <div class="fb-mistake">⚠️ <strong>Common mistake:</strong> <%: q.CommonMistake %></div>
                                <% } %>
                            </div>
                        </article>
                        <% } %>

                        <% if (Questions.Count == 0) { %>
                        <p class="mg-empty">No question details were saved for this attempt.</p>
                        <% } %>
                    </div>
                </section>

                <!-- ============ MY NOTES & QUESTIONS (insert / update / delete) ============ -->
                <section class="section-card" id="notes">
                    <div class="section-header">
                        <div class="section-title">
                            <span class="title-icon">🗒️</span>
                            <div>
                                <h2>My notes &amp; questions</h2>
                                <p>Write what you learned, what you need to revise, or what to ask your teacher about this quiz.</p>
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
                                <option value="Question" <%= SelectedIf(InputCategory == "Question") %>>❓ Ask my teacher</option>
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
                            <a class="pm-btn ghost" href="QuizFeedback.aspx?attempt=<%: AttemptId %>#notes">Cancel</a>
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
                            <div class="mg-actions">
                                <a class="mg-btn sm" href="QuizFeedback.aspx?attempt=<%: AttemptId %>&amp;edit=<%: n.Id %>#notes">Edit</a>
                                <button type="submit" class="mg-btn sm danger" name="DeleteNote" value="<%: n.Id %>"
                                        formnovalidate="formnovalidate"
                                        onclick="return confirm('Delete this note? This cannot be undone.');">Delete</button>
                            </div>
                        </article>
                        <% } %>
                        <% if (Notes.Count == 0) { %>
                        <p class="mg-empty">No notes yet. Add one above. For example, write down the mistake you made in a question so you remember it next time.</p>
                        <% } %>
                    </div>
                </section>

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
