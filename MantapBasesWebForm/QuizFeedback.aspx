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

                <% } %>
            </div>
</asp:Content>
