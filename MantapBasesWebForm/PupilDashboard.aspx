<%@ Page Title="Dashboard | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="PupilDashboard.aspx.cs" Inherits="MantapBasesWebForm.PupilDashboardPage" %>
<%@ MasterType VirtualPath="~/Pupil.master" %>
<%@ Import Namespace="System.Linq" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">

    <section class="welcome-banner">
        <div>
            <span class="banner-tag"><%: SiteInfo.CurriculumLabel %> KSSM • FORM 4 MATHEMATICS</span>
            <h1>Welcome back, <%: PupilName %>! 👋</h1>
            <p>Let's keep learning number bases today.</p>
        </div>
        <a href="PupilTopics.aspx" class="btn btn-white">📚 Browse topics</a>
    </section>

    <section class="stats-grid">
        <div class="stat-card"><span class="stat-label">Topics completed</span><div class="stat-value"><%= CompletedTopics %><small>/ <%= Topics.Count %></small></div></div>
        <div class="stat-card"><span class="stat-label">Topics in progress</span><div class="stat-value"><%= InProgressTopics %></div></div>
        <div class="stat-card"><span class="stat-label">Quizzes taken</span><div class="stat-value"><%= QuizzesTaken %></div></div>
        <div class="stat-card"><span class="stat-label">Average score</span><div class="stat-value"><%= AverageScore %><small>%</small></div></div>
    </section>

    <div class="two-col">
        <div>
            <section class="section-card">
                <h2>Continue learning</h2>
                <% if (ContinueTopic != null) { %>
                    <span class="base-badge mt"><%: ContinueTopic.BadgeLabel %></span>
                    <h3 class="mt-sm"><%: ContinueTopic.Name %></h3>
                    <p class="muted small"><%: ContinueTopic.Description %></p>
                    <div class="bar"><div style="width:<%= ContinueTopic.Percent %>%"></div></div>
                    <p class="muted small"><%= Math.Min(ContinueTopic.DoneCount, ContinueTopic.LessonCount) %> of <%= ContinueTopic.LessonCount %> lessons done</p>
                    <a href="PupilLesson.aspx?topicId=<%= ContinueTopic.Id %>" class="btn btn-primary mt">▶ Continue lesson</a>
                <% } else if (Topics.Count == 0) { %>
                    <p class="muted mt">No topics are available yet. Please check again later.</p>
                <% } else { %>
                    <p class="mt">🎉 You have finished every topic! Try a quiz to test yourself.</p>
                    <a href="<%: MantapBasesWebForm.PupilLinks.Quiz %>" class="btn btn-green mt">📝 Attempt a quiz</a>
                <% } %>
            </section>

            <div class="section-head">
                <h2>Your topics</h2>
                <a href="PupilTopics.aspx" class="link">View all →</a>
            </div>
            <div class="topic-grid">
                <% foreach (var t in Topics.Take(4)) { %>
                    <a href="PupilLesson.aspx?topicId=<%= t.Id %>" class="topic-card">
                        <div class="topic-top">
                            <span class="base-badge"><%: t.BadgeLabel %></span>
                            <span class="badge <%= t.Status %>"><%: t.StatusLabel %></span>
                        </div>
                        <h3><%: t.Name %></h3>
                        <div class="bar"><div style="width:<%= t.Percent %>%"></div></div>
                        <div class="topic-foot"><span><%= t.LessonCount %> lessons</span><span><%= t.Percent %>%</span></div>
                    </a>
                <% } %>
            </div>
        </div>

        <div class="side-col">
            <section class="section-card">
                <h2>Overall progress</h2>
                <div class="bar mt"><div style="width:<%= OverallPercent %>%"></div></div>
                <p class="muted small"><%= DoneLessons %> of <%= TotalLessons %> lessons completed (<%= OverallPercent %>%)</p>
            </section>

            <section class="section-card">
                <h2>Recent quizzes</h2>
                <% if (RecentAttempts.Count == 0) { %>
                    <p class="muted small mt">You haven't taken a quiz yet.</p>
                <% } %>
                <ul class="list">
                    <% foreach (var a in RecentAttempts) { %>
                        <li>
                            <a href="PupilFeedback.aspx?attemptId=<%= a.Id %>">
                                <strong><%: a.QuizTitle %></strong>
                                <small><%: a.TopicName %> · <%: a.AttemptedAtLocal.ToString("d MMM yyyy") %></small>
                            </a>
                            <span class="badge <%= a.ScoreClass %>"><%= a.ScorePercent %>%</span>
                        </li>
                    <% } %>
                </ul>
            </section>

            <section class="section-card">
                <h2>Quick actions</h2>
                <div class="stack mt">
                    <a href="PupilTopics.aspx" class="btn btn-primary">📚 Browse topics</a>
                    <a href="<%: MantapBasesWebForm.PupilLinks.Quiz %>" class="btn btn-soft">📝 Attempt a quiz</a>
                    <a href="PupilFeedback.aspx" class="btn btn-soft">💬 View feedback</a>
                </div>
            </section>
        </div>
    </div>
</asp:Content>
