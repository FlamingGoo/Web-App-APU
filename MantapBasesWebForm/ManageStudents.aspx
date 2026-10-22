<%@ Page Title="Manage Students | MantapBases" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeBehind="ManageStudents.aspx.cs" Inherits="MantapBasesWebForm.ManageStudentsPage" %>
<%@ MasterType VirtualPath="~/Admin.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
            <div class="dashboard-body">

                <% if (FlashSuccess != null) { %>
                <div class="pm-alert success mg-flash"><%: FlashSuccess %></div>
                <% } %>
                <% if (FlashError != null) { %>
                <div class="pm-alert error mg-flash"><%: FlashError %></div>
                <% } %>

                <asp:PlaceHolder ID="phProgress" runat="server" Visible="false">
                <!-- ============ PROGRESS RECORD OF ONE STUDENT ============ -->
                <section class="section-card">
                    <div class="mg-header">
                        <div>
                            <h2>Progress record: <%: ViewStudent.FullName %></h2>
                            <p><%: ViewStudent.Username %> &middot; <%: ViewStudent.Email %><%: string.IsNullOrEmpty(ViewStudent.School) ? "" : " · " + ViewStudent.School %></p>
                        </div>
                        <a href="ManageStudents.aspx" class="mg-btn">&larr; Back to students</a>
                    </div>

                    <div class="sys-grid">
                        <div><span>Quiz attempts</span><strong><%: ViewCount %></strong></div>
                        <div><span>Average score</span><strong><%: ViewCount == 0 ? "—" : ViewAverage + "%" %></strong></div>
                        <div><span>Best score</span><strong><%: ViewCount == 0 ? "—" : ViewBest + "%" %></strong></div>
                    </div>

                    <h3 class="set-group">By topic</h3>
                    <div class="table-responsive">
                        <table class="data-table">
                            <thead><tr><th>TOPIC</th><th>ATTEMPTS</th><th>AVERAGE</th><th>BEST</th></tr></thead>
                            <tbody>
                                <% foreach (var tv in ViewTopics) { %>
                                <tr>
                                    <td><strong><%: tv.TopicName %></strong></td>
                                    <td><%: tv.Attempts %></td>
                                    <td><%= ScoreBadge(tv.Average) %></td>
                                    <td><%: tv.Best %>%</td>
                                </tr>
                                <% } %>
                                <% if (ViewTopics.Count == 0) { %>
                                <tr><td colspan="4" class="mg-empty">This student has not attempted any quiz yet.</td></tr>
                                <% } %>
                            </tbody>
                        </table>
                    </div>

                    <h3 class="set-group">Latest quiz attempts</h3>
                    <div class="table-responsive">
                        <table class="data-table">
                            <thead><tr><th>DATE</th><th>TOPIC</th><th>QUIZ</th><th>SCORE</th><th>STATUS</th><th style="text-align:right;">ACTION</th></tr></thead>
                            <tbody>
                                <asp:Repeater ID="rptAttempts" runat="server" OnItemCommand="rptAttempts_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#: When((DateTime)Eval("AttemptedAt")) %></td>
                                            <td><%#: Eval("TopicName") %></td>
                                            <td><%#: Eval("QuizTitle") %></td>
                                            <td><%# ScoreBadge((int)Eval("Score")) %></td>
                                            <td><%#: Eval("Status") %></td>
                                            <td>
                                                <div class="mg-actions">
                                                    <asp:LinkButton runat="server" CssClass="mg-btn sm primary" CausesValidation="false"
                                                        CommandName="review" CommandArgument='<%# Eval("Id") %>'
                                                        Visible='<%# (bool)Eval("IsPending") %>' Text="Mark reviewed" />
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:PlaceHolder ID="phNoAttempts" runat="server" Visible="false">
                                    <tr><td colspan="6" class="mg-empty">No attempts to show.</td></tr>
                                </asp:PlaceHolder>
                            </tbody>
                        </table>
                    </div>
                </section>
                </asp:PlaceHolder>

                <section class="section-card">
                    <div class="mg-header">
                        <div>
                            <h2>Students</h2>
                            <p>Showing <%: ShownCount %> of <%: TotalCount.ToString("N0") %> student accounts. Create, edit, reset passwords and view progress.</p>
                        </div>
                        <button type="button" class="mg-btn primary" data-open-form
                                data-title="New student" data-submit="Create account"
                                data-id="0" data-name="" data-username="" data-email="" data-school="">
                            + New student
                        </button>
                    </div>

                    <div class="mg-toolbar" id="filterForm">
                        <input type="search" name="Search" value="<%: Search %>" placeholder="Search name, username, email or class…">
                        <button type="button" class="mg-btn" id="filterBtn">Search</button>
                        <a href="ManageStudents.aspx" class="mg-btn">Clear</a>
                    </div>

                    <div class="table-responsive">
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <th>STUDENT</th>
                                    <th>EMAIL</th>
                                    <th>CLASS</th>
                                    <th>ATTEMPTS</th>
                                    <th>AVERAGE</th>
                                    <th>JOINED</th>
                                    <th style="text-align:right;">ACTIONS</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptStudents" runat="server" OnItemCommand="rptStudents_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <strong><%#: Eval("FullName") %></strong><br />
                                                <small style="color:#64748b;"><%#: Eval("Username") %></small>
                                            </td>
                                            <td><%#: Eval("Email") %></td>
                                            <td><%#: Eval("School") %></td>
                                            <td><%# Eval("AttemptCount") %></td>
                                            <td><%# ScoreBadge((int)Eval("AverageScore")) %></td>
                                            <td><%#: When((DateTime)Eval("CreatedAt")) %></td>
                                            <td>
                                                <div class="mg-actions">
                                                    <a class="mg-btn sm" href="ManageStudents.aspx?view=<%# Eval("Id") %>">Progress</a>

                                                    <button type="button" class="mg-btn sm" data-open-form
                                                            data-title="Edit student" data-submit="Save changes"
                                                            data-id="<%# Eval("Id") %>" data-name="<%#: Eval("FullName") %>"
                                                            data-username="<%#: Eval("Username") %>" data-email="<%#: Eval("Email") %>"
                                                            data-school="<%#: Eval("School") %>">
                                                        Edit
                                                    </button>

                                                    <asp:LinkButton runat="server" CssClass="mg-btn sm danger" CausesValidation="false"
                                                        CommandName="delete" CommandArgument='<%# Eval("Id") %>'
                                                        OnClientClick='<%# ConfirmDelete(Eval("FullName"), Eval("AttemptCount")) %>' Text="Delete" />
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                                    <tr><td colspan="7" class="mg-empty">No students found.</td></tr>
                                </asp:PlaceHolder>
                            </tbody>
                        </table>
                    </div>
                </section>
            </div>
</asp:Content>

<%-- ======================= ADD / EDIT STUDENT MODAL ======================= --%>
<asp:Content ID="ContentModals" ContentPlaceHolderID="Modals" runat="server">
    <div class="modal-overlay" id="formModal" data-open="<%: ShowForm ? "true" : "false" %>" aria-hidden="true">
        <div class="modal-card" role="dialog" aria-modal="true" aria-labelledby="formTitle">
            <button type="button" class="modal-close" data-close-modal aria-label="Close">&times;</button>

            <div class="modal-header">
                <div>
                    <h2 id="formTitle"><%: InputId > 0 ? "Edit student" : "New student" %></h2>
                    <p>Student accounts can log in on the Student tab of the login page.</p>
                </div>
            </div>

            <% if (!string.IsNullOrEmpty(FormError)) { %>
            <div class="pm-alert error"><%: FormError %></div>
            <% } %>

            <div id="modalFields" data-enter="true">
                <input type="hidden" name="Input.Id" data-field="id" value="<%: InputId %>">

                <div class="pm-field">
                    <label for="fName">Full name</label>
                    <input type="text" id="fName" name="Input.FullName" data-field="name" value="<%: InputFullName %>"
                           placeholder="e.g. Aisyah binti Rahman" data-required data-label="Full name" data-minlen="2" data-maxlen="100">
                    <small class="pm-error" data-error-for="fName"></small>
                </div>

                <div class="pm-field-row">
                    <div class="pm-field">
                        <label for="fUsername">Username</label>
                        <input type="text" id="fUsername" name="Input.Username" data-field="username" value="<%: InputUsername %>"
                               placeholder="e.g. aisyah_f4" data-required data-label="Username" data-minlen="3" data-maxlen="50">
                        <small class="pm-error" data-error-for="fUsername"></small>
                    </div>
                    <div class="pm-field">
                        <label for="fSchool">Class <span class="pm-hint">(optional)</span></label>
                        <input type="text" id="fSchool" name="Input.School" data-field="school" value="<%: InputSchool %>"
                               placeholder="e.g. Form 4 A" data-label="Class" data-maxlen="150">
                        <small class="pm-error" data-error-for="fSchool"></small>
                    </div>
                </div>

                <div class="pm-field">
                    <label for="fEmail">Email</label>
                    <input type="text" id="fEmail" name="Input.Email" data-field="email" value="<%: InputEmail %>"
                           placeholder="name@school.edu.my" data-required data-label="Email" data-maxlen="100">
                    <small class="pm-error" data-error-for="fEmail"></small>
                </div>

                <div class="pm-field">
                    <label for="fPassword">Password <span class="pm-hint">(new account: required &middot; edit: leave empty to keep the current one)</span></label>
                    <input type="password" id="fPassword" name="Input.Password" data-field="password" value=""
                           placeholder="At least <%: MinPassword %> characters" autocomplete="new-password"
                           data-label="Password" data-minlen="<%: MinPassword %>" data-maxlen="100">
                    <small class="pm-error" data-error-for="fPassword"></small>
                </div>

                <div class="pm-actions">
                    <button type="button" class="pm-btn ghost" data-close-modal>Cancel</button>
                    <asp:LinkButton ID="formSubmit" runat="server" ClientIDMode="Static" CssClass="pm-btn primary"
                        CausesValidation="false" OnClientClick="return validateModalForm();" OnClick="formSubmit_Click" Text="Create account" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script src="js/managecontent.js"></script>
</asp:Content>
