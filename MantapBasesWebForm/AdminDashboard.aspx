<%@ Page Title="Admin Portal | MantapBases" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="MantapBasesWebForm.AdminDashboardPage" %>
<%@ MasterType VirtualPath="~/Admin.master" %>

<%-- ======================= TOP BAR (dashboard version with search + profile menu) ======================= --%>
<asp:Content ID="ContentTopbar" ContentPlaceHolderID="TopbarContent" runat="server">
            <header class="topbar">
                <div class="topbar-left">
                    <span class="portal-title">Admin Portal</span>
                    <span class="portal-pill">SPM BASES 2-10</span>
                    <span class="online-indicator"></span>
                </div>

                <div class="topbar-center">
                    <div class="search-box">
                        <svg width="18" height="18" fill="none" stroke="#94a3b8" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" /></svg>
                        <input type="text" placeholder="Search bases, students, modules..." onkeydown="if (event.key === 'Enter') { return false; }" />
                    </div>
                </div>

                <div class="topbar-right">
                    <button type="button" class="icon-btn">
                        <svg width="20" height="20" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9" /></svg>
                        <span class="notif-dot"></span>
                    </button>
                    <div class="profile-menu" id="profileMenu">
                        <button type="button" class="user-profile" id="profileToggle" aria-haspopup="true" aria-expanded="false">
                            <div class="user-details">
                                <strong><%: DisplayName %></strong>
                                <small><%: RoleLabel %></small>
                            </div>
                            <div class="avatar"><%: Initials %></div>
                        </button>

                        <div class="profile-dropdown" id="profileDropdown" role="menu">
                            <div class="dropdown-head">
                                <div class="avatar avatar-lg"><%: Initials %></div>
                                <div>
                                    <strong><%: DisplayName %></strong>
                                    <small><%: Email %></small>
                                </div>
                            </div>
                            <button type="button" class="dropdown-item" data-open-profile="profile" role="menuitem">View Profile</button>
                            <button type="button" class="dropdown-item" data-open-profile="security" role="menuitem">Change Password</button>
                            <asp:LinkButton ID="lnkDropLogout" runat="server" CssClass="dropdown-item danger" role="menuitem"
                                CausesValidation="false" OnClick="lnkLogout_Click">Log Out</asp:LinkButton>
                        </div>
                    </div>
                </div>
            </header>
</asp:Content>

<%-- ======================= MAIN DASHBOARD CONTENT ======================= --%>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
            <div class="dashboard-body">

                <!-- WELCOME BANNER -->
                <section class="welcome-banner">
                    <div class="banner-content">
                        <span class="banner-tag"><%: CurriculumLabel %> KSSM • FORM 4 MATHEMATICS</span>
                        <h1>Welcome back, <%: FirstName %>! 👋</h1>
                        <p>Monitor Form 4 Number Bases topic mastery & real-time student quiz performance live.</p>
                    </div>
                    <div class="banner-actions">
                        <a href="ManageQuestions.aspx?add=true" class="btn btn-banner-outline">+ Add Question</a>
                        <a href="ManageTopics.aspx?add=true" class="btn btn-banner-outline">+ Create Topic</a>
                        <a href="Settings.aspx?report=1" class="btn btn-banner-solid">↓ Download Report</a>
                    </div>
                </section>

                <!-- STATS CARDS GRID (live from the database) -->
                <section class="stats-grid">
                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Total Registered Students</span>
                            <span class="stat-icon icon-purple">👥</span>
                        </div>
                        <div class="stat-value"><%: TotalStudents.ToString("N0") %> <small>students</small></div>
                        <div class="stat-footer trend-up">
                            <span>↗ +<%: NewStudentsThisWeek %></span> this week • <%: ClassCount %> classes
                        </div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Number Bases Modules</span>
                            <span class="stat-icon icon-green">📚</span>
                        </div>
                        <div class="stat-value"><%: ModuleCount %> Core <small>Modules</small></div>
                        <div class="stat-footer">
                            <% if (ModuleCount == 0) { %>
                            <span>No modules yet</span>
                            <% } else { %>
                            <span class="badge-kssm"><%: CoveragePercent %>% covered</span> <%: ModuleBases %>
                            <% } %>
                        </div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Question Bank Collection</span>
                            <span class="stat-icon icon-orange">📝</span>
                        </div>
                        <div class="stat-value"><%: TotalQuestions.ToString("N0") %> <small>Questions</small></div>
                        <div class="stat-footer">
                            <%: EasyCount %> Easy • <%: MediumCount %> Med. • <%: HotsCount %> HOTS
                        </div>
                    </div>

                    <div class="stat-card">
                        <div class="stat-header">
                            <span>Average Mastery Rate</span>
                            <span class="stat-icon icon-blue">⭐</span>
                        </div>
                        <div class="stat-value"><%: TotalAttempts == 0 ? "—" : AverageMastery.ToString("0.0") + "%" %> <small>Index Score</small></div>
                        <% if (HasTrend) { %>
                        <div class="stat-footer <%: MasteryTrend >= 0 ? "trend-up" : "trend-down" %>">
                            <span><%: (MasteryTrend >= 0 ? "↑ +" : "↓ −") + Math.Abs(MasteryTrend).ToString("0.0") + "%" %></span>
                            <%: AverageMastery >= TargetMastery ? "Above target" : "Below target" %>
                        </div>
                        <% } else { %>
                        <div class="stat-footer">Target: <%: TargetMastery.ToString("0") %>%</div>
                        <% } %>
                    </div>
                </section>

                <!-- CURRICULUM MASTERY CARDS -->
                <section class="section-card">
                    <div class="section-header">
                        <div class="section-title">
                            <span class="title-icon">📊</span>
                            <div>
                                <h2>Number Bases Curriculum Mastery</h2>
                                <p>Student efficiency statistics by Form 4 KSSM sub-topic</p>
                            </div>
                        </div>
                        <span class="sub-text">Based on <%: TotalAttempts.ToString("N0") %> quiz attempts</span>
                    </div>

                    <div class="bases-progress-grid">
                        <% foreach (var t in TopicCards) { %>
                        <div class="base-progress-card">
                            <div class="base-top">
                                <span class="base-badge <%: t.BadgeClass %>"><%: t.BadgeLabel %></span>
                                <span class="base-percent <%: t.PercentClass %>"><%: t.HasData ? t.Percent.ToString("0.0") + "%" : "—" %></span>
                            </div>
                            <h3><%: t.Name %></h3>
                            <div class="base-meta">
                                <span><%: t.ActiveQuestions %> Active Questions</span>
                                <span class="<%: t.TextClass %>"><%: t.Level %></span>
                            </div>
                            <div class="progress-bar-bg"><div class="progress-fill <%: t.FillClass %>" style="width: <%: t.WidthCss %>;"></div></div>
                        </div>
                        <% } %>
                        <% if (TopicCards.Count == 0) { %>
                        <p class="text-muted">No topics have been created yet.</p>
                        <% } %>
                    </div>
                </section>

                <!-- BOTTOM ROW GRID: TABLE & SIDE PANEL -->
                <div class="dashboard-grid-bottom">

                    <!-- RECENT QUIZ ACTIVITIES TABLE -->
                    <section class="section-card table-section">
                        <div class="table-header">
                            <div>
                                <h2>Recent Quiz Activity</h2>
                                <p>Live student participation and results for Form 4</p>
                            </div>
                            <div class="filter-pills">
                                <button type="button" class="filter-btn active" data-filter="all">All</button>
                                <button type="button" class="filter-btn" data-filter="completed">Completed</button>
                                <button type="button" class="filter-btn" data-filter="pending">Pending Review</button>
                            </div>
                        </div>

                        <div class="table-responsive">
                            <table class="data-table" id="activityTable">
                                <thead>
                                    <tr>
                                        <th>STUDENT NAME & CLASS</th>
                                        <th>NUMBER BASE TOPIC</th>
                                        <th>SCORE / LEVEL</th>
                                        <th>STATUS</th>
                                        <th>TIME</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <% foreach (var a in RecentAttempts) { %>
                                    <tr data-status="<%: a.StatusKey %>">
                                        <td>
                                            <div class="user-cell">
                                                <div class="user-avatar <%: a.AvatarClass %>"><%: a.Initials %></div>
                                                <div>
                                                    <strong><%: a.StudentName %></strong>
                                                    <small><%: a.ClassName %></small>
                                                </div>
                                            </div>
                                        </td>
                                        <td><span class="topic-pill <%: a.PillClass %>"><%: a.QuizTitle %></span></td>
                                        <td><strong><%: a.Score %>%</strong> <span class="badge-status <%: a.ScoreBadgeClass %>"><%: a.ScoreLabel %></span></td>
                                        <td><span class="status-indicator <%: a.StatusIconClass %>"><%: a.StatusText %></span></td>
                                        <td><small class="text-muted"><%: a.TimeAgo %></small></td>
                                    </tr>
                                    <% } %>
                                    <% if (RecentAttempts.Count == 0) { %>
                                    <tr>
                                        <td colspan="5" class="text-muted" style="text-align:center; padding: 24px;">No quiz activity yet.</td>
                                    </tr>
                                    <% } %>
                                </tbody>
                            </table>
                        </div>

                        <div class="table-footer">
                            <span>Showing latest <%: RecentAttempts.Count %> of <%: TotalAttempts.ToString("N0") %> quiz attempts</span>
                            <a href="#" class="link-more">View All Records →</a>
                        </div>
                    </section>

                    <!-- RIGHT WIDGETS COLUMN -->
                    <div class="widgets-column">

                        <!-- QUESTION ALERT CARD -->
                        <% if (AlertQuestion != null) { %>
                        <div class="widget-card widget-alert">
                            <div class="widget-header-row">
                                <span class="alert-pill">🚩 High Error Question (<%: AlertQuestion.Difficulty %>)</span>
                                <span class="fail-rate"><%: AlertQuestion.PassRate %>% Pass Rate</span>
                            </div>

                            <h3>Question <%: AlertQuestion.Code %>: <%: AlertQuestion.Text %></h3>
                            <p><%: AlertQuestion.CommonMistake %></p>

                            <div class="error-bar-info">
                                <span>Error Rate</span>
                                <strong class="text-red"><%: AlertQuestion.ErrorRate %>% Incorrect (<%: AlertQuestion.StudentsWrong %> <%: AlertQuestion.StudentsWrong == 1 ? "Student" : "Students" %>)</strong>
                            </div>

                            <div class="widget-actions">
                                <a href="ManageQuestions.aspx?Search=<%: Server.UrlEncode(AlertQuestion.Code) %>" class="btn btn-purple-solid">Review Question</a>
                                <button type="button" class="btn-icon-square">
                                    <svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8.684 13.342C8.886 12.938 9 12.482 9 12c0-.482-.114-.938-.316-1.342m0 2.684a3 3 0 110-2.684m0 2.684l6.632 3.316m-6.632-6l6.632-3.316m0 0a3 3 0 105.367-2.684 3 3 0 00-5.367 2.684zm0 9.316a3 3 0 105.368 2.684 3 3 0 00-5.368-2.684z" /></svg>
                                </button>
                            </div>
                        </div>
                        <% } else { %>
                        <div class="widget-card">
                            <h3>No flagged questions yet</h3>
                            <p>Questions are flagged here once students have answered them enough times to show a pattern.</p>
                        </div>
                        <% } %>

                        <!-- TEACHING TIPS CARD -->
                        <% if (ShowTips) { %>
                        <div class="widget-card widget-tips">
                            <div class="tips-header">
                                <span class="tips-icon">💡</span>
                                <h3>Teaching Tips</h3>
                            </div>
                            <p><%: TipText %></p>
                            <a href="#" class="tips-link">Open Teaching Resource Module →</a>
                        </div>
                        <% } %>

                    </div>

                </div>

            </div>
</asp:Content>

<%-- ======================= PROFILE MODAL ======================= --%>
<asp:Content ID="ContentModals" ContentPlaceHolderID="Modals" runat="server">
    <div class="modal-overlay" id="profileModal" data-open-tab="<%: OpenTab %>" aria-hidden="true">
        <div class="modal-card" role="dialog" aria-modal="true" aria-labelledby="profileTitle">
            <button type="button" class="modal-close" id="profileClose" aria-label="Close">&times;</button>

            <div class="modal-header">
                <div class="avatar avatar-xl"><%: Initials %></div>
                <div>
                    <h2 id="profileTitle"><%: DisplayName %></h2>
                    <p><%: Email %></p>
                </div>
            </div>

            <div class="modal-tabs">
                <button type="button" class="modal-tab active" data-tab="profile">Profile</button>
                <button type="button" class="modal-tab" data-tab="security">Security</button>
            </div>

            <!-- PROFILE TAB -->
            <div class="modal-pane active" data-pane="profile">
                <% if (OpenTab == "profile" && !string.IsNullOrEmpty(ProfileMessage)) { %>
                <div class="pm-alert success"><%: ProfileMessage %></div>
                <% } %>
                <% if (OpenTab == "profile" && !string.IsNullOrEmpty(ProfileError)) { %>
                <div class="pm-alert error"><%: ProfileError %></div>
                <% } %>

                <div class="pm-info">
                    <div><span>Username</span><strong><%: Username %></strong></div>
                    <div><span>Account type</span><strong><%: RoleLabel %></strong></div>
                    <div><span>Member since</span><strong><%: JoinedOn %></strong></div>
                </div>

                <div id="profileForm" data-enter="true">
                    <div class="pm-field">
                        <label for="editFullName">Full name</label>
                        <input type="text" id="editFullName" name="EditFullName" value="<%: EditFullName %>" autocomplete="name">
                        <small class="pm-error" id="editFullNameError"></small>
                    </div>
                    <div class="pm-field">
                        <label for="editEmail">Email address</label>
                        <input type="email" id="editEmail" name="EditEmail" value="<%: EditEmail %>" autocomplete="email">
                        <small class="pm-error" id="editEmailError"></small>
                    </div>
                    <div class="pm-field">
                        <label for="editSchool">School / organisation</label>
                        <input type="text" id="editSchool" name="EditSchool" value="<%: EditSchool %>">
                        <small class="pm-error" id="editSchoolError"></small>
                    </div>
                    <div class="pm-actions">
                        <button type="button" class="pm-btn ghost" data-close-modal>Cancel</button>
                        <asp:LinkButton ID="lnkSaveProfile" runat="server" CssClass="pm-btn primary" CausesValidation="false"
                            OnClientClick="return validateProfileForm();" OnClick="lnkSaveProfile_Click">Save changes</asp:LinkButton>
                    </div>
                </div>
            </div>

            <!-- SECURITY TAB -->
            <div class="modal-pane" data-pane="security">
                <% if (OpenTab == "security" && !string.IsNullOrEmpty(ProfileMessage)) { %>
                <div class="pm-alert success"><%: ProfileMessage %></div>
                <% } %>
                <% if (OpenTab == "security" && !string.IsNullOrEmpty(ProfileError)) { %>
                <div class="pm-alert error"><%: ProfileError %></div>
                <% } %>

                <div id="passwordForm" data-enter="true" data-minpw="<%: MinPasswordLength %>">
                    <div class="pm-field">
                        <label for="currentPassword">Current password</label>
                        <input type="password" id="currentPassword" name="CurrentPassword" autocomplete="current-password">
                        <small class="pm-error" id="currentPasswordError"></small>
                    </div>
                    <div class="pm-field">
                        <label for="newPassword">New password</label>
                        <input type="password" id="newPassword" name="NewPassword" placeholder="Minimum <%: MinPasswordLength %> characters" autocomplete="new-password">
                        <small class="pm-error" id="newPasswordError"></small>
                    </div>
                    <div class="pm-field">
                        <label for="confirmNewPassword">Confirm new password</label>
                        <input type="password" id="confirmNewPassword" name="ConfirmNewPassword" autocomplete="new-password">
                        <small class="pm-error" id="confirmNewPasswordError"></small>
                    </div>
                    <div class="pm-actions">
                        <button type="button" class="pm-btn ghost" data-close-modal>Cancel</button>
                        <asp:LinkButton ID="lnkChangePassword" runat="server" CssClass="pm-btn primary" CausesValidation="false"
                            OnClientClick="return validatePasswordForm();" OnClick="lnkChangePassword_Click">Update password</asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script src="js/admindashboard.js"></script>
</asp:Content>
