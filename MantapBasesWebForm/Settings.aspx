<%@ Page Title="Settings | MantapBases" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="MantapBasesWebForm.SettingsPage" %>
<%@ MasterType VirtualPath="~/Admin.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
            <div class="dashboard-body">

                <% if (FlashSuccess != null) { %>
                <div class="pm-alert success mg-flash"><%: FlashSuccess %></div>
                <% } %>
                <% if (FlashError != null) { %>
                <div class="pm-alert error mg-flash"><%: FlashError %></div>
                <% } %>

                <section class="section-card set-card">
                    <div class="mg-header">
                        <div>
                            <h2>Settings</h2>
                            <p>Control how MantapBases looks and behaves. Saved changes apply across the portal straight away.</p>
                        </div>
                    </div>

                    <div class="set-tabs" role="tablist">
                        <button type="button" role="tab" class="set-tab <%= ActiveTab == "general" ? "active" : "" %>" data-tab="general">General</button>
                        <button type="button" role="tab" class="set-tab <%= ActiveTab == "learning" ? "active" : "" %>" data-tab="learning">Learning &amp; quizzes</button>
                        <button type="button" role="tab" class="set-tab <%= ActiveTab == "access" ? "active" : "" %>" data-tab="access">Access &amp; security</button>
                        <button type="button" role="tab" class="set-tab <%= ActiveTab == "dashboard" ? "active" : "" %>" data-tab="dashboard">Dashboard</button>
                        <button type="button" role="tab" class="set-tab <%= ActiveTab == "data" ? "active" : "" %>" data-tab="data">Data &amp; system</button>
                    </div>

                    <!-- ============ SETTINGS FORM (first four tabs) ============ -->
                    <div id="settingsForm" data-enter <%= HiddenIf(ActiveTab == "data") %>>
                        <input type="hidden" name="activeTab" id="activeTab" value="<%: ActiveTab %>">

                        <% if (FormErrors.Count > 0) { %>
                        <div class="pm-alert error set-errors">
                            <strong>Please fix the following:</strong>
                            <ul>
                                <% foreach (string err in FormErrors) { %>
                                <li><%: err %></li>
                                <% } %>
                            </ul>
                        </div>
                        <% } %>

                        <!-- GENERAL -->
                        <div class="set-pane" data-pane="general" <%= HiddenIf(ActiveTab != "general") %>>
                            <div class="set-item">
                                <div class="set-info"><strong>School or organisation</strong><span>Shown in reports and exports.</span></div>
                                <div class="set-control">
                                    <input type="text" id="SchoolName" name="Input.SchoolName" value="<%: Input.SchoolName %>" data-required data-label="School name" data-minlen="2" data-maxlen="100">
                                    <small class="pm-error" data-error-for="SchoolName"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Portal subtitle</strong><span>The small text under the MantapBases name in the sidebar.</span></div>
                                <div class="set-control">
                                    <input type="text" id="PortalSubtitle" name="Input.PortalSubtitle" value="<%: Input.PortalSubtitle %>" data-required data-label="Portal subtitle" data-minlen="2" data-maxlen="40">
                                    <small class="pm-error" data-error-for="PortalSubtitle"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Curriculum label</strong><span>The badge in the sidebar and the banner, for example SPM 2025.</span></div>
                                <div class="set-control">
                                    <input type="text" id="CurriculumLabel" name="Input.CurriculumLabel" value="<%: Input.CurriculumLabel %>" data-required data-label="Curriculum label" data-minlen="2" data-maxlen="30">
                                    <small class="pm-error" data-error-for="CurriculumLabel"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Academic year</strong><span>For example 2026 or 2026/2027. Printed on the summary report.</span></div>
                                <div class="set-control">
                                    <input type="text" id="AcademicYear" name="Input.AcademicYear" value="<%: Input.AcademicYear %>" data-required data-label="Academic year" data-pattern="^\d{4}(/\d{4})?$" data-patternmsg="Academic year must look like 2026 or 2026/2027.">
                                    <small class="pm-error" data-error-for="AcademicYear"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Support email</strong><span>Optional. Where students can ask for help.</span></div>
                                <div class="set-control">
                                    <input type="email" id="SupportEmail" name="Input.SupportEmail" value="<%: Input.SupportEmail %>" placeholder="support@school.edu.my" data-label="Support email" data-pattern="^[^@\s]+@[^@\s]+\.[^@\s]+$" data-patternmsg="Support email must be a valid email address.">
                                    <small class="pm-error" data-error-for="SupportEmail"></small>
                                </div>
                            </div>
                        </div>

                        <!-- LEARNING -->
                        <div class="set-pane" data-pane="learning" <%= HiddenIf(ActiveTab != "learning") %>>
                            <p class="set-note">Target mastery and the alert rules already drive the dashboard. The quiz defaults are used when students take a quiz.</p>

                            <h3 class="set-group">Mastery targets</h3>
                            <div class="set-item">
                                <div class="set-info"><strong>Target mastery</strong><span>The dashboard says “Above target” or “Below target” against this average score.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="TargetMastery" name="Input.TargetMastery" value="<%: Input.TargetMastery %>" min="1" max="100" data-required data-label="Target mastery"><em>%</em>
                                    <small class="pm-error" data-error-for="TargetMastery"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Pass mark</strong><span>The lowest quiz score that counts as a pass.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="PassMark" name="Input.PassMark" value="<%: Input.PassMark %>" min="1" max="100" data-required data-label="Pass mark"><em>%</em>
                                    <small class="pm-error" data-error-for="PassMark"></small>
                                </div>
                            </div>

                            <h3 class="set-group">Quiz defaults</h3>
                            <div class="set-item">
                                <div class="set-info"><strong>Questions per quiz</strong><span>How many questions each quiz picks from the question bank.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="QuestionsPerQuiz" name="Input.QuestionsPerQuiz" value="<%: Input.QuestionsPerQuiz %>" min="3" max="50" data-required data-label="Questions per quiz"><em>questions</em>
                                    <small class="pm-error" data-error-for="QuestionsPerQuiz"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Time limit</strong><span>Minutes allowed for one quiz. Use 0 for no limit.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="TimeLimitMinutes" name="Input.TimeLimitMinutes" value="<%: Input.TimeLimitMinutes %>" min="0" max="180" data-required data-label="Time limit"><em>minutes</em>
                                    <small class="pm-error" data-error-for="TimeLimitMinutes"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Attempts allowed</strong><span>How many times a student can retake the same quiz. Use 0 for unlimited.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="MaxAttempts" name="Input.MaxAttempts" value="<%: Input.MaxAttempts %>" min="0" max="20" data-required data-label="Attempts allowed"><em>attempts</em>
                                    <small class="pm-error" data-error-for="MaxAttempts"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Shuffle questions</strong><span>Show the questions in a different order for each student.</span></div>
                                <div class="set-control">
                                    <label class="switch"><input type="checkbox" name="Input.ShuffleQuestions" value="true" <%= Checked(Input.ShuffleQuestions) %>><span class="slider"></span></label>
                                    <input type="hidden" name="Input.ShuffleQuestions" value="false">
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Show correct answers after a quiz</strong><span>Students see the right answer for each question they missed.</span></div>
                                <div class="set-control">
                                    <label class="switch"><input type="checkbox" name="Input.ShowAnswersAfterQuiz" value="true" <%= Checked(Input.ShowAnswersAfterQuiz) %>><span class="slider"></span></label>
                                    <input type="hidden" name="Input.ShowAnswersAfterQuiz" value="false">
                                </div>
                            </div>

                            <h3 class="set-group">High-error question alert</h3>
                            <div class="set-item">
                                <div class="set-info"><strong>Flag a question below</strong><span>The dashboard alert appears when a question’s pass rate falls to this level or lower.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="AlertPassRate" name="Input.AlertPassRate" value="<%: Input.AlertPassRate %>" min="1" max="100" data-required data-label="Alert pass rate"><em>% pass rate</em>
                                    <small class="pm-error" data-error-for="AlertPassRate"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Minimum answers before flagging</strong><span>Stops a question being flagged after only one or two answers.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="AlertMinResponses" name="Input.AlertMinResponses" value="<%: Input.AlertMinResponses %>" min="1" max="500" data-required data-label="Minimum answers"><em>answers</em>
                                    <small class="pm-error" data-error-for="AlertMinResponses"></small>
                                </div>
                            </div>
                        </div>

                        <!-- ACCESS -->
                        <div class="set-pane" data-pane="access" <%= HiddenIf(ActiveTab != "access") %>>
                            <h3 class="set-group">Registration</h3>
                            <div class="set-item">
                                <div class="set-info"><strong>Allow new registrations</strong><span>When off, the Register page is closed and visitors are sent to the login page.</span></div>
                                <div class="set-control">
                                    <label class="switch"><input type="checkbox" name="Input.AllowRegistration" value="true" <%= Checked(Input.AllowRegistration) %>><span class="slider"></span></label>
                                    <input type="hidden" name="Input.AllowRegistration" value="false">
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Restrict sign-ups to one email domain</strong><span>Optional. For example school.edu.my. Leave empty to allow any email address.</span></div>
                                <div class="set-control">
                                    <input type="text" id="AllowedEmailDomain" name="Input.AllowedEmailDomain" value="<%: Input.AllowedEmailDomain %>" placeholder="school.edu.my" data-label="Email domain" data-pattern="^@?[A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?(\.[A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?)+$" data-patternmsg="Email domain must look like school.edu.my (without the @).">
                                    <small class="pm-error" data-error-for="AllowedEmailDomain"></small>
                                </div>
                            </div>

                            <h3 class="set-group">Passwords and sessions</h3>
                            <div class="set-item">
                                <div class="set-info"><strong>Minimum password length</strong><span>Applies to new registrations and to password changes.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="MinPasswordLength" name="Input.MinPasswordLength" value="<%: Input.MinPasswordLength %>" min="6" max="32" data-required data-label="Minimum password length"><em>characters</em>
                                    <small class="pm-error" data-error-for="MinPasswordLength"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Sign out after</strong><span>How long a login lasts when “Remember me” is not ticked. Applies to the next sign-in.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="SessionTimeoutMinutes" name="Input.SessionTimeoutMinutes" value="<%: Input.SessionTimeoutMinutes %>" min="5" max="1440" data-required data-label="Sign-out time"><em>minutes</em>
                                    <small class="pm-error" data-error-for="SessionTimeoutMinutes"></small>
                                </div>
                            </div>
                        </div>

                        <!-- DASHBOARD -->
                        <div class="set-pane" data-pane="dashboard" <%= HiddenIf(ActiveTab != "dashboard") %>>
                            <div class="set-item">
                                <div class="set-info"><strong>Rows in recent quiz activity</strong><span>How many of the latest quiz attempts the dashboard table shows.</span></div>
                                <div class="set-control inline">
                                    <input type="number" id="RecentRows" name="Input.RecentRows" value="<%: Input.RecentRows %>" min="3" max="20" data-required data-label="Rows in recent activity"><em>rows</em>
                                    <small class="pm-error" data-error-for="RecentRows"></small>
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Show the teaching tip card</strong><span>The green tip card beside the recent activity table.</span></div>
                                <div class="set-control">
                                    <label class="switch"><input type="checkbox" name="Input.ShowTeachingTips" value="true" <%= Checked(Input.ShowTeachingTips) %>><span class="slider"></span></label>
                                    <input type="hidden" name="Input.ShowTeachingTips" value="false">
                                </div>
                            </div>
                            <div class="set-item">
                                <div class="set-info"><strong>Teaching tip text</strong><span>The message shown on the card. Up to 300 characters.</span></div>
                                <div class="set-control">
                                    <textarea id="TeachingTip" name="Input.TeachingTip" rows="3" data-label="Teaching tip" data-maxlen="300"><%: Input.TeachingTip %></textarea>
                                    <small class="pm-error" data-error-for="TeachingTip"></small>
                                </div>
                            </div>
                        </div>

                        <div class="set-savebar" id="saveBar" hidden>
                            <span>You have unsaved changes.</span>
                            <div>
                                <button type="button" class="pm-btn ghost" id="discardBtn">Discard</button>
                                <asp:LinkButton ID="lnkSave" runat="server" CssClass="pm-btn primary" CausesValidation="false"
                                    OnClientClick="return validateSettings();" OnClick="lnkSave_Click" Text="Save changes" />
                            </div>
                        </div>
                    </div>

                    <!-- ============ DATA & SYSTEM TAB ============ -->
                    <div class="set-pane" data-pane="data" id="dataPane">
                        <asp:PlaceHolder ID="phData" runat="server" Visible="false">
                            <h3 class="set-group">Database tables</h3>
                            <p class="set-note">Click a table to see its latest rows. Passwords are never shown.</p>
                            <div class="chip-row">
                                <% foreach (string tn in TableNames) { %>
                                <a href="Settings.aspx?tab=data&amp;table=<%: tn %>" class="chip <%= Preview != null && Preview.Name == tn ? "active" : "" %>">
                                    <span><%: tn %></span><strong><%: Counts[tn] %></strong>
                                </a>
                                <% } %>
                            </div>

                            <% if (Preview != null) { %>
                            <div class="preview-box">
                                <div class="preview-head">
                                    <strong><%: Preview.Name %></strong>
                                    <span>Showing <%: Preview.Rows.Count %> of <%: Preview.Total.ToString("N0") %> rows</span>
                                    <a href="Settings.aspx?export=<%: Preview.Name %>" class="mg-btn sm">Download CSV</a>
                                </div>
                                <div class="table-responsive">
                                    <table class="data-table preview-table">
                                        <thead>
                                            <tr>
                                                <% foreach (string h in Preview.Headers) { %>
                                                <th><%: h %></th>
                                                <% } %>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <% foreach (string[] row in Preview.Rows) { %>
                                            <tr>
                                                <% foreach (string cell in row) { %>
                                                <td title="<%: cell %>"><%: cell %></td>
                                                <% } %>
                                            </tr>
                                            <% } %>
                                            <% if (Preview.Rows.Count == 0) { %>
                                            <tr><td colspan="<%: Preview.Headers.Length %>" class="mg-empty">This table is empty.</td></tr>
                                            <% } %>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <% } %>

                            <h3 class="set-group">Download data</h3>
                            <p class="set-note">CSV files open in Excel. The summary report is the file behind the dashboard&rsquo;s Download Report button.</p>
                            <div class="btn-row">
                                <a href="Settings.aspx?report=1" class="mg-btn primary">Summary report</a>
                                <a href="Settings.aspx?export=Users" class="mg-btn">Users</a>
                                <a href="Settings.aspx?export=Topics" class="mg-btn">Topics</a>
                                <a href="Settings.aspx?export=Questions" class="mg-btn">Questions</a>
                                <a href="Settings.aspx?export=QuizAttempts" class="mg-btn">QuizAttempts</a>
                            </div>

                            <h3 class="set-group">System</h3>
                            <div class="sys-grid">
                                <div><span>Database</span><strong><%: DatabaseName %></strong></div>
                                <div><span>Server</span><strong><%: ServerName %></strong></div>
                                <div><span>Framework</span><strong><%: FrameworkText %></strong></div>
                                <div><span>Environment</span><strong><%: EnvironmentName %></strong></div>
                                <div><span>Server time</span><strong><%: ServerTime %></strong></div>
                                <div><span>Demo data at startup</span><strong><%: DemoDataEnabled ? "On" : "Off" %></strong></div>
                            </div>

                            <h3 class="set-group">Demo data and clean-up</h3>
                            <p class="set-note">The demo students and quiz attempts make the dashboard look full while you build. Clear them before you hand the project in.</p>
                            <div class="danger-list">
                                <div class="set-item">
                                    <div class="set-info"><strong>Regenerate demo quiz attempts</strong><span>Replaces all quiz attempts with a fresh set of 80 sample attempts.</span></div>
                                    <div class="set-control">
                                        <asp:LinkButton ID="lnkRegenerate" runat="server" CssClass="mg-btn" CausesValidation="false"
                                            OnClientClick="return confirm('Replace all quiz attempts with new demo data?');" OnClick="lnkRegenerate_Click" Text="Regenerate" />
                                    </div>
                                </div>
                                <div class="set-item">
                                    <div class="set-info"><strong>Remove demo students</strong><span>Deletes the 10 sample students and their quiz attempts. Real registered students are kept.</span></div>
                                    <div class="set-control">
                                        <asp:LinkButton ID="lnkRemoveDemoStudents" runat="server" CssClass="mg-btn danger" CausesValidation="false"
                                            OnClientClick="return confirm('Delete the 10 demo students and all of their quiz attempts?');" OnClick="lnkRemoveDemoStudents_Click" Text="Remove students" />
                                    </div>
                                </div>
                                <div class="set-item">
                                    <div class="set-info"><strong>Clear all quiz attempts</strong><span>Deletes every quiz attempt and answer, and stops demo data being recreated at startup.</span></div>
                                    <div class="set-control">
                                        <asp:LinkButton ID="lnkClearAttempts" runat="server" CssClass="mg-btn danger" CausesValidation="false"
                                            OnClientClick="return confirm('Delete ALL quiz attempts? This cannot be undone.');" OnClick="lnkClearAttempts_Click" Text="Clear attempts" />
                                    </div>
                                </div>
                            </div>
                        </asp:PlaceHolder>
                    </div>
                </section>
            </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script src="js/settings.js"></script>
</asp:Content>
