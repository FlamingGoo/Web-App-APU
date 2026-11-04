<%@ Page Title="Quiz Result | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="QuizResult.aspx.cs" Inherits="MantapBasesWebForm.QuizResultPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="quiz-shell">
<% if (Result == null) { %><section class="quiz-panel"><h1>Result not found</h1><p>This result is unavailable or belongs to another student.</p><a class="quiz-button secondary" href="PupilProgress.aspx">My progress</a></section>
<% } else { %>
    <div class="quiz-page-heading"><div><span class="quiz-eyebrow">QUIZ COMPLETE</span><h1>Your result</h1><p><%: Result.Title %></p></div><a class="quiz-button secondary" href="PupilProgress.aspx">My progress</a></div>
    <section class="quiz-result-card"><div><span class="quiz-label <%= Passed ? "positive" : "" %>"><%: Passed ? "Passed" : "Below pass mark" %></span><h2><%: Passed ? "A solid step forward." : "Review, then try again." %></h2><p><%: Passed ? "Your answers have been saved. Review your working to strengthen your understanding." : "Use the answer review to see the correct answers and work through the explanations." %></p><p class="quiz-caption">Pass mark: <%: PassMark %>% · Completed <%: DateTime.SpecifyKind(Result.AttemptedAt,DateTimeKind.Utc).ToLocalTime().ToString("d MMM yyyy, HH:mm") %></p></div><div class="quiz-score"><strong><%: Result.Score %><small>%</small></strong><span>Final score</span></div></section>
    <div class="quiz-result-stats"><section class="quiz-panel"><span>Correct answers</span><strong><%: CorrectCount %><small> / <%: Result.Answers.Count %></small></strong></section><section class="quiz-panel"><span>Incorrect / unanswered</span><strong><%: Result.Answers.Count - CorrectCount %></strong></section><section class="quiz-panel"><span>Time taken</span><strong><%: TimeTaken %></strong></section></div>
    <section class="quiz-panel quiz-result-next"><div><h2>Understand your answers</h2><p>Check each answer and see the method behind the correct result.</p></div><div class="quiz-actions"><a class="quiz-button" href="AnswerReview.aspx?attempt=<%: Result.Id %>">Review answers →</a><a class="quiz-button secondary" href="AttemptQuiz.aspx?topicId=<%: Result.TopicId %>">Choose another quiz</a></div></section>
<% } %>
</div>
</asp:Content>
