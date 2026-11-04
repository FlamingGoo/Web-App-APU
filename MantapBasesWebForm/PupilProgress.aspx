<%@ Page Title="My Progress | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="PupilProgress.aspx.cs" Inherits="MantapBasesWebForm.PupilProgressPage" %>
<%@ MasterType VirtualPath="~/Pupil.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
            <div class="dashboard-body">

                <!-- BANNER -->
                <section class="welcome-banner">
                    <div class="banner-content">
                        <span class="banner-tag">KSSM • FORM 4 NUMBER BASES</span>
                        <h1>Your progress, <%: FirstName %> 📈</h1>
                        <p>See your quiz history, which topics you have completed and your current score level.</p>
                    </div>
                    <% if (History.Count > 0) { %>
                    <div class="banner-actions">
                        <a href="QuizFeedback.aspx?attempt=<%: History[0].Id %>" class="btn btn-banner-solid">View latest feedback →</a>
                    </div>
                    <% } %>
                </section>

                <!-- SCORE (LEVEL) -->
                <section class="stats-grid">
                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Quizzes Taken</span>
                            <span class="stat-icon icon-purple">📝</span>
                        </div>
                        <div class="stat-value"><%: QuizCount %> <small>attempts</small></div>
                        <div class="stat-footer <%: ThisWeekCount > 0 ? "trend-up" : "" %>">
                            <% if (ThisWeekCount > 0) { %><span>↗ <%: ThisWeekCount %></span> this week<% } else { %>No quizzes this week<% } %>
                        </div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Average Score</span>
                            <span class="stat-icon icon-blue">⭐</span>
                        </div>
                        <div class="stat-value"><%: QuizCount == 0 ? "—" : AverageScore + "%" %> <small>overall</small></div>
                        <div class="stat-footer">Pass mark: <%: PassMark %>%</div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Best Score</span>
                            <span class="stat-icon icon-green">🏆</span>
                        </div>
                        <div class="stat-value"><%: QuizCount == 0 ? "—" : BestScore + "%" %> <small>best</small></div>
                        <div class="stat-footer"><span class="badge-kssm"><%: CompletedCount %> / <%: TopicCount %></span> topics completed</div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Current Level</span>
                            <span class="stat-icon icon-orange">🎯</span>
                        </div>
                        <div class="stat-value level-value <%: "text-" + OverallColor %>"><%: OverallLevel %></div>
                        <div class="progress-bar-bg"><div class="progress-fill <%: "fill-" + OverallColor %>" style="width: <%: QuizCount == 0 ? 0 : AverageScore %>%;"></div></div>
                    </div>
                </section>

                <!-- COMPLETED TOPICS -->
                <section class="section-card">
                    <div class="section-header">
                        <div class="section-title">
                            <span class="title-icon">📚</span>
                            <div>
                                <h2>Completed Topics</h2>
                                <p>A topic is completed once your best score reaches the pass mark (<%: PassMark %>%).</p>
                            </div>
                        </div>
                        <span class="sub-text"><%: CompletedCount %> of <%: TopicCount %> completed</span>
                    </div>

                    <div class="bases-progress-grid">
                        <% foreach (var t in Topics) { %>
                        <div class="base-progress-card">
                            <div class="base-top">
                                <span class="base-badge <%: t.BadgeClass %>"><%: t.BadgeLabel %></span>
                                <span class="base-percent <%: t.Color == "red" ? "text-red" : "" %>"><%: t.HasData ? t.Average + "%" : "—" %></span>
                            </div>
                            <h3><%: t.Name %></h3>
                            <div class="base-meta">
                                <span><%: t.Attempts %> attempt<%: t.Attempts == 1 ? "" : "s" %><%: t.HasData ? " · best " + t.Best + "%" : "" %></span>
                                <span class="<%: t.TextClass %>"><%: t.Level %></span>
                            </div>
                            <div class="progress-bar-bg"><div class="progress-fill <%: t.FillClass %>" style="width: <%: t.WidthCss %>;"></div></div>
                            <div class="topic-state"><span class="badge-status <%: t.StateClass %>"><%: t.StateText %></span></div>
                        </div>
                        <% } %>
                        <% if (Topics.Count == 0) { %>
                        <p class="text-muted">No topics are available yet.</p>
                        <% } %>
                    </div>
                </section>

                <!-- QUIZ HISTORY -->
                <section class="section-card table-section">
                    <div class="table-header">
                        <div>
                            <h2>Quiz History</h2>
                            <p>Your latest <%: History.Count %> quiz attempts. Open any attempt to see its feedback.</p>
                        </div>
                        <div class="filter-pills">
                            <button type="button" class="filter-btn active" data-filter="all">All</button>
                            <button type="button" class="filter-btn" data-filter="completed">Completed</button>
                            <button type="button" class="filter-btn" data-filter="pending">Pending Review (<%: PendingCount %>)</button>
                        </div>
                    </div>

                    <div class="table-responsive">
                        <table class="data-table" id="historyTable">
                            <thead>
                                <tr>
                                    <th>DATE</th>
                                    <th>TOPIC</th>
                                    <th>QUIZ</th>
                                    <th>SCORE / LEVEL</th>
                                    <th>STATUS</th>
                                    <th style="text-align:right;">FEEDBACK</th>
                                </tr>
                            </thead>
                            <tbody>
                                <% foreach (var h in History) { %>
                                <tr data-status="<%: h.StatusKey %>">
                                    <td><%: When(h.AttemptedAt) %></td>
                                    <td><span class="base-badge <%: h.BadgeClass %>"><%: h.TopicName %></span></td>
                                    <td><strong><%: h.QuizTitle %></strong></td>
                                    <td><%= ScoreBadge(h.Score) %></td>
                                    <td>
                                        <% if (h.IsPending) { %>
                                        <span class="badge-status status-orange">⏳ Pending Review</span>
                                        <% } else { %>
                                        <span class="badge-status status-green">✓ Completed</span>
                                        <% } %>
                                    </td>
                                    <td>
                                        <div class="mg-actions">
                                            <% if (h.NoteCount > 0) { %><span class="note-count">🗒️ <%: h.NoteCount %> note<%: h.NoteCount == 1 ? "" : "s" %></span><% } %>
                                            <a class="mg-btn sm primary" href="QuizResult.aspx?attempt=<%: h.Id %>">View result</a>
                                            <a class="mg-btn sm" href="AnswerReview.aspx?attempt=<%: h.Id %>">Review answers</a>
                                        </div>
                                    </td>
                                </tr>
                                <% } %>
                                <% if (History.Count == 0) { %>
                                <tr><td colspan="6" class="mg-empty">You have not attempted any quiz yet. Pick a topic and try your first quiz!</td></tr>
                                <% } %>
                                <tr class="filter-empty" hidden="hidden"><td colspan="6" class="mg-empty">No attempts match this filter.</td></tr>
                            </tbody>
                        </table>
                    </div>
                </section>
            </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script>
        // Quiz History filter (All / Completed / Pending Review)
        (function () {
            var buttons = document.querySelectorAll('.filter-btn[data-filter]');
            var rows = document.querySelectorAll('#historyTable tbody tr[data-status]');
            var empty = document.querySelector('#historyTable .filter-empty');

            buttons.forEach(function (btn) {
                btn.addEventListener('click', function () {
                    var filter = btn.getAttribute('data-filter');
                    var shown = 0;
                    buttons.forEach(function (b) { b.classList.toggle('active', b === btn); });
                    rows.forEach(function (row) {
                        var match = filter === 'all' || row.getAttribute('data-status') === filter;
                        row.hidden = !match;
                        if (match) shown++;
                    });
                    if (empty) empty.hidden = shown > 0 || rows.length === 0;
                });
            });
        })();
    </script>
</asp:Content>
