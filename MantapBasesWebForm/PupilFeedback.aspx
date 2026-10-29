<%@ Page Title="Quiz Feedback | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="PupilFeedback.aspx.cs" Inherits="MantapBasesWebForm.PupilFeedbackPage" %>
<%@ MasterType VirtualPath="~/Pupil.master" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">

    <% if (Attempt == null) { %>
        <div class="page-title">
            <h1>Quiz Feedback</h1>
            <p class="muted">You haven't attempted any quiz yet. Your results and feedback will appear here.</p>
        </div>
        <div><a href="<%: MantapBasesWebForm.PupilLinks.Quiz %>" class="btn btn-primary">📝 Attempt a quiz</a></div>
    <% } else { %>

        <div class="page-title">
            <h1>Quiz Feedback</h1>
            <p class="muted"><%: Attempt.QuizTitle %> · <%: Attempt.TopicName %> · <%: Attempt.AttemptedAtLocal.ToString("d MMM yyyy, h:mm tt") %></p>
        </div>

        <% if (FlashSuccess != null) { %>
            <div class="alert-success"><%: FlashSuccess %></div>
        <% } %>

        <div class="two-col">
            <div>
                <div class="section-head">
                    <h2>Question review</h2>
                    <div class="chips">
                        <a href="PupilFeedback.aspx?attemptId=<%= Attempt.Id %>" class="chip <%= WrongOnly ? "" : "active" %>">All</a>
                        <a href="PupilFeedback.aspx?attemptId=<%= Attempt.Id %>&amp;show=wrong" class="chip <%= WrongOnly ? "active" : "" %>">Wrong only</a>
                    </div>
                </div>

                <% if (Shown.Count == 0) { %>
                    <p class="muted"><%= Responses.Count == 0 ? "No question details were saved for this attempt." : "No wrong answers — well done! 🌟" %></p>
                <% } %>

                <% foreach (var r in Shown) { %>
                    <div class="q-review <%= r.IsCorrect ? "right" : "wrong" %>">
                        <div class="q-head">
                            <strong>Q<%= r.No %>. <%: r.QuestionText %></strong>
                            <span class="badge <%= r.IsCorrect ? "done" : "fail" %>"><%= r.IsCorrect ? "Correct" : "Wrong" %></span>
                        </div>
                        <div class="q-ans">
                            <span class="diff"><%: r.Difficulty %></span>
                            <% if (ShowAnswers || r.IsCorrect) { %>
                                Correct answer: <b class="text-green"><%: r.CorrectAnswer %></b>
                            <% } else { %>
                                <span class="muted">The correct answer is hidden by your teacher.</span>
                            <% } %>
                        </div>
                        <% if (!r.IsCorrect && !string.IsNullOrEmpty(r.CommonMistake)) { %>
                            <div class="q-exp">⚠ Common mistake: <%: r.CommonMistake %></div>
                        <% } %>
                    </div>
                <% } %>
            </div>

            <div class="side-col">
                <section class="section-card center">
                    <div class="score-ring" style="--pct:<%= Attempt.ScorePercent %>; --ring:var(--<%= ScoreColor %>)">
                        <div class="text-<%= ScoreColor %>"><%= Attempt.ScorePercent %>%</div>
                    </div>
                    <h3><%: Verdict %></h3>
                    <p class="muted small">
                        <%= Responses.Count > 0 ? Correct + " of " + Responses.Count + " correct · " : "" %>Pass mark <%= PassMark %>%
                    </p>
                </section>

                <section class="section-card">
                    <h2>Teacher's tips</h2>
                    <ul class="list">
                        <% foreach (var tip in Tips) { %>
                            <li>💡 <%: tip %></li>
                        <% } %>
                    </ul>
                </section>

                <section class="section-card">
                    <h2>Rate this topic</h2>
                    <div class="stars">
                        <% for (int s = 5; s >= 1; s--) { %>
                            <input type="radio" id="star<%= s %>" name="Rating" value="<%= s %>" <%= Checked(InputRating == s) %> />
                            <label for="star<%= s %>" title="<%= s %> star">★</label>
                        <% } %>
                    </div>
                    <label for="Comment" class="muted small">Tell your teacher what was easy or hard:</label>
                    <textarea id="Comment" name="Comment" maxlength="1000" placeholder="e.g. The repeated division example was very clear..."><%: InputComment %></textarea>
                    <% if (FormError.Length > 0) { %>
                        <p class="text-red small"><%: FormError %></p>
                    <% } %>
                    <asp:Button ID="btnSendFeedback" runat="server" Text="Submit feedback" CssClass="btn btn-primary btn-block mt"
                        OnClick="btnSendFeedback_Click" CausesValidation="false" />
                </section>

                <div class="btn-row">
                    <a href="PupilLesson.aspx?topicId=<%= Attempt.TopicId %>" class="btn btn-soft">↻ Review lesson</a>
                    <a href="<%: MantapBasesWebForm.PupilLinks.Quiz %>?topicId=<%= Attempt.TopicId %>" class="btn btn-green">Retry quiz</a>
                </div>

                <% if (AllAttempts.Count > 1) { %>
                <section class="section-card">
                    <h2>Your other quizzes</h2>
                    <ul class="list">
                        <% foreach (var a in AllAttempts) { if (a.Id == Attempt.Id) continue; %>
                            <li>
                                <a href="PupilFeedback.aspx?attemptId=<%= a.Id %>">
                                    <strong><%: a.QuizTitle %></strong>
                                    <small><%: a.AttemptedAtLocal.ToString("d MMM yyyy") %></small>
                                </a>
                                <span class="badge <%= a.ScoreClass %>"><%= a.ScorePercent %>%</span>
                            </li>
                        <% } %>
                    </ul>
                </section>
                <% } %>
            </div>
        </div>
    <% } %>
</asp:Content>
