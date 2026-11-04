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
    <div class="quiz-actions review-footer"><a class="quiz-button secondary" href="QuizFeedback.aspx?attempt=<%: Result.Id %>">Feedback &amp; personal notes</a><a class="quiz-button" href="AttemptQuiz.aspx?topicId=<%: Result.TopicId %>">Back to quiz selection →</a></div>
<% } %>
</div>
</asp:Content>
