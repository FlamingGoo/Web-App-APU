<%@ Page Title="How to Improve | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="QuizImprove.aspx.cs" Inherits="MantapBasesWebForm.QuizImprovePage" Async="true" AsyncTimeout="120" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="quiz-shell improvement-shell">
<% if (Result == null) { %>
    <section class="quiz-panel"><h1>No attempt to review</h1><p>Complete a quiz for this topic first. Reports are only available for your own attempts.</p><a class="quiz-button secondary" href="AttemptQuiz.aspx">Back to quizzes</a></section>
<% } else { %>
    <div class="quiz-page-heading"><div><span class="quiz-eyebrow">PERSONALISED REVISION</span><h1>How to improve</h1><p><%: Result.Title %></p></div><a class="quiz-button secondary" href="AttemptQuiz.aspx?topicId=<%: Result.TopicId %>">← Back to quizzes</a></div>
    <div class="improvement-attempt"><span><strong><%: Result.Score %>%</strong> score</span><span>Attempt #<%: Result.Id %></span><span><%: DateTime.SpecifyKind(Result.AttemptedAt,DateTimeKind.Utc).ToLocalTime().ToString("d MMM yyyy, HH:mm") %></span><a href="AnswerReview.aspx?attempt=<%: Result.Id %>">Review answers →</a></div>
    <% if (!string.IsNullOrEmpty(Notice)) { %><div class="quiz-alert" role="status"><%: Notice %></div><% } %>
    <% if (!AllowAdvice) { %><section class="quiz-panel"><h2>Answer review is hidden</h2><p>Personalised reports are unavailable while the administrator has hidden answers.</p></section>
    <% } else if (!Completed) { %><section class="quiz-panel"><h2>Awaiting review</h2><p>Your report will be available when this attempt has been marked as completed.</p></section>
    <% } else if (Report != null && Report.Status == "Ready" && Report.Advice != null) { %>
    <div class="improvement-saved"><span>AI improvement report</span><span>Saved <%: DateTime.SpecifyKind(Report.UpdatedUtc,DateTimeKind.Utc).ToLocalTime().ToString("d MMM, HH:mm") %> · Based on the attempt above</span></div>
    <div class="improvement-grid">
        <section class="quiz-panel"><span class="improvement-number">01</span><h2>Did well</h2><ul><% foreach (var item in Report.Advice.DidWell) { %><li><%: item %></li><% } %></ul></section>
        <section class="quiz-panel"><span class="improvement-number">02</span><h2><%: PerfectScore ? "Areas to improve" : "Needs practice" %></h2><ul><% foreach (var item in Report.Advice.NeedsPractice) { %><li><%: item %></li><% } %></ul></section>
        <section class="quiz-panel"><span class="improvement-number">03</span><h2><%: PerfectScore ? "Next challenge" : "Improvement plan" %></h2><ol><% foreach (var item in Report.Advice.ImprovementPlan) { %><li><%: item %></li><% } %></ol></section>
        <section class="quiz-panel"><span class="improvement-number">04</span><h2><%: PerfectScore ? "Recommended next topic" : "What to revise" %></h2><ul><% foreach (var item in Report.Advice.Revise) { %><li><%: item %></li><% } %></ul></section>
    </div>
    <% } else { %>
    <section class="quiz-panel improvement-intro"><h2>Your next steps</h2><p>Get a short report on what you did well, what needs practice, and which parts of this topic to revise. It uses the answers in this attempt and is saved for future visits.</p>
        <% if (Report != null && Report.Status == "Generating") { %><div class="quiz-alert" role="status">Your report is being prepared. Check again shortly.</div><a class="quiz-button secondary" href="QuizImprove.aspx?attempt=<%: Result.Id %>">Check report</a>
        <% } else { %>
            <% if (Report != null && Report.Status == "Failed") { %><div class="quiz-alert" role="status">The report could not be completed. Your results are safe, and the revision tips below are still available.<% if (Report.Requests >= 3) { %> Generation is unavailable for this attempt after repeated failures.<% } else if (!CanGenerate && Configured) { %> Wait 30 seconds, then reload to try again.<% } %></div><% } %>
            <% if (!Configured) { %><p class="quiz-caption">Personalised reports are not configured on this server yet.</p><% } %>
            <% if (CanGenerate) { %><button class="quiz-button" type="submit" name="GenerateReport" value="1" id="generateReport" onclick="this.textContent='Preparing your report…';this.setAttribute('aria-disabled','true');"><%: Report == null ? "Generate improvement report" : "Try generating again" %></button><p class="quiz-caption improvement-wait">This may take a little time. Once saved, the report is available immediately on later visits.</p><% } %>
        <% } %>
        <div class="improvement-basic"><h3>Revision tips</h3><ul><% foreach (var tip in BasicTips) { %><li><%: tip %></li><% } %></ul></div>
    </section>
    <% } %>
    <section class="quiz-panel improvement-revise"><div><h2>Revisit the topic</h2><p>Review a lesson, then put the method into practice.</p></div><div class="improvement-lessons"><% for (int i=0;i<Lessons.Count;i++) { %><a href="PupilLesson.aspx?topicId=<%: Result.TopicId %>&amp;step=<%: i %>"><%: Lessons[i].Title %> <span aria-hidden="true">↗</span></a><% } %></div></section>
    <div class="improvement-footer"><a class="quiz-button secondary" href="PupilLesson.aspx?topicId=<%: Result.TopicId %>">Revise topic</a><div><p class="quiz-caption"><%: MaxAttempts == 0 ? "Unlimited attempts" : Math.Max(0,MaxAttempts-Attempts) + " attempts remaining" %></p><% if (CanRetry) { %><button class="quiz-button" type="submit" name="RetryQuiz" value="1">Retry quiz →</button><% } else if (Active != null) { %><a class="quiz-button" href="QuizQuestion.aspx?run=<%: Active.Token %>">Continue current quiz</a><% } else { %><button class="quiz-button" type="button" disabled><%: AtLimit ? "Attempt limit reached" : "Complete lessons to retry" %></button><% } %></div></div>
    <input type="hidden" name="AttemptId" value="<%: Result.Id %>" />
<% } %>
</div>
</asp:Content>
