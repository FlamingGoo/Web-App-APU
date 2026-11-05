<%@ Page Title="Attempt a Quiz | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="AttemptQuiz.aspx.cs" Inherits="MantapBasesWebForm.AttemptQuizPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="quiz-shell">
    <div class="quiz-page-heading"><div><span class="quiz-eyebrow">NUMBER BASES · PRACTICE</span><h1>Choose your quiz</h1><p>Put what you have learnt into practice. Complete a topic's lessons to unlock its quiz.</p></div><a class="quiz-button secondary" href="PupilTopics.aspx">Browse lessons</a></div>
    <% if (!string.IsNullOrEmpty(ErrorMessage) || FlashError != null) { %><div class="quiz-alert error" role="alert"><%: ErrorMessage.Length > 0 ? ErrorMessage : FlashError %></div><% } %>
    <% if (Active != null) { %>
    <section class="quiz-resume"><div><strong>You have a quiz in progress</strong><p><%: Active.Title %> · <%: Active.Answers.Count %> of <%: Active.Questions.Count %> answers saved</p></div><div class="quiz-actions"><a class="quiz-button" href="QuizQuestion.aspx?run=<%: Active.Token %>">Continue quiz</a><input type="hidden" name="RunToken" value="<%: Active.Token %>" /><button class="quiz-button secondary" name="Action" value="cancel" onclick="return confirm('Discard your unfinished quiz? It will not count as an attempt.');">Discard quiz</button></div></section>
    <% } %>
    <div class="quiz-rules"><span><strong><%: Settings.PassMark %>%</strong> pass mark</span><span><strong><%: Settings.TimeLimitMinutes == 0 ? "No" : Settings.TimeLimitMinutes.ToString() + " min" %></strong> time limit</span><span><strong><%: Settings.MaxAttempts == 0 ? "Unlimited" : Settings.MaxAttempts.ToString() %></strong> attempts per topic</span><span>Results and answer review after submission</span></div>
    <div class="quiz-topic-grid">
    <% foreach (var topic in Topics) { %>
        <section class="quiz-topic-card <%= topic.Id == SelectedTopic ? "highlight" : "" %>">
            <div class="quiz-card-top"><span class="quiz-label"><%: topic.BadgeLabel %></span><span class="quiz-status <%= Ready(topic) ? "ready" : "" %>"><%: Ready(topic) ? "Lessons complete" : "Complete lessons to unlock" %></span></div>
            <h2><%: topic.Name %></h2><p><%: topic.Description %></p>
            <div class="quiz-topic-meta"><span><%: Math.Min(topic.QuestionCount, Math.Max(1, Settings.QuestionsPerQuiz)) %> questions</span><span><%: Attempts[topic.Id] %> attempt<%= Attempts[topic.Id] == 1 ? "" : "s" %> taken</span></div>
            <div class="quiz-progress-track"><div style="width:<%= topic.Percent %>%"></div></div><p class="quiz-caption"><%: Math.Min(topic.DoneCount,topic.LessonCount) %> of <%: topic.LessonCount %> lessons completed</p>
            <% if (!Ready(topic)) { %><a class="quiz-button secondary full" href="PupilLesson.aspx?topicId=<%: topic.Id %>">Continue learning</a>
            <% } else if (topic.QuestionCount == 0) { %><p class="quiz-caption">Questions are being prepared for this topic.</p>
            <% } else if (AtLimit(topic)) { %><p class="quiz-caption">Attempt limit reached. You can still review your results in My Progress.</p><a class="quiz-button secondary full" href="PupilProgress.aspx">View progress</a>
            <% } else if (Active != null) { %><button type="button" class="quiz-button full" disabled>Another quiz is in progress</button>
            <% } else { %><button class="quiz-button full" name="TopicId" value="<%: topic.Id %>" type="submit">Start quiz <span aria-hidden="true">→</span></button><% } %>
            <% if (Attempts[topic.Id] > 0) { %><a class="quiz-improve-link" href="QuizImprove.aspx?topicId=<%: topic.Id %>">How to improve <span aria-hidden="true">↗</span></a><% } else { %><p class="quiz-caption">Complete a quiz to get personalised tips.</p><% } %>
        </section>
    <% } %>
    </div>
    <% if (Topics.Count == 0) { %><section class="quiz-panel"><h2>No quizzes available</h2><p>Your topics will appear here when they are published.</p></section><% } %>
</div>
</asp:Content>
