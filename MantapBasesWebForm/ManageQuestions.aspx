<%@ Page Title="Manage Questions | MantapBases" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeBehind="ManageQuestions.aspx.cs" Inherits="MantapBasesWebForm.ManageQuestionsPage" %>
<%@ MasterType VirtualPath="~/Admin.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">
            <div class="dashboard-body">

                <% if (FlashSuccess != null) { %>
                <div class="pm-alert success mg-flash"><%: FlashSuccess %></div>
                <% } %>
                <% if (FlashError != null) { %>
                <div class="pm-alert error mg-flash"><%: FlashError %></div>
                <% } %>

                <section class="section-card">
                    <div class="mg-header">
                        <div>
                            <h2>Question Bank</h2>
                            <p>Showing <%: ShownCount %> of <%: TotalCount.ToString("N0") %> questions.</p>
                        </div>
                        <button type="button" class="mg-btn primary" data-open-form
                                data-title="Add question" data-submit="Add question"
                                data-id="0" data-topic="<%: FilterTopic.HasValue ? FilterTopic.Value.ToString() : "" %>"
                                data-text="" data-answer="" data-difficulty="Easy" data-mistake=""
                                data-active="true">+ Add question</button>
                    </div>

                    <!-- FILTERS (the page opens again with the chosen filters in the address) -->
                    <div class="mg-toolbar" id="filterForm">
                        <input type="search" name="Search" value="<%: Search %>" placeholder="Search question, code or answer…">

                        <select name="FilterTopic">
                            <option value="">All topics</option>
                            <% foreach (var t in AllTopics) { %>
                            <option value="<%: t.Id %>" <%= SelectedIf(FilterTopic == t.Id) %>><%: t.Name %></option>
                            <% } %>
                        </select>

                        <select name="FilterDifficulty">
                            <option value="">All difficulties</option>
                            <% foreach (var d in Difficulties) { %>
                            <option value="<%: d %>" <%= SelectedIf(FilterDifficulty == d) %>><%: d %></option>
                            <% } %>
                        </select>

                        <button type="button" class="mg-btn" id="filterBtn">Filter</button>
                        <a href="ManageQuestions.aspx" class="mg-btn">Clear</a>
                    </div>

                    <div class="table-responsive">
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <th>CODE</th>
                                    <th>QUESTION</th>
                                    <th>TOPIC</th>
                                    <th>LEVEL</th>
                                    <th>ANSWER</th>
                                    <th>STATUS</th>
                                    <th style="text-align:right;">ACTIONS</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptQuestions" runat="server" OnItemCommand="rptQuestions_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><strong><%#: Eval("Code") %></strong></td>
                                            <td class="mg-question-cell">
                                                <%#: Eval("QuestionText") %>
                                                <%# MistakeNote(Eval("CommonMistake")) %>
                                            </td>
                                            <td><span class="base-badge <%#: Eval("TopicBadgeClass") %>"><%#: Eval("TopicBadge") %></span></td>
                                            <td><span class="diff-pill diff-<%#: ((string)Eval("Difficulty")).ToLower() %>"><%#: Eval("Difficulty") %></span></td>
                                            <td><%#: Eval("CorrectAnswer") %></td>
                                            <td>
                                                <%# (bool)Eval("IsActive")
                                                    ? "<span class=\"badge-status status-green\">Active</span>"
                                                    : "<span class=\"badge-status status-orange\">Archived</span>" %>
                                            </td>
                                            <td>
                                                <div class="mg-actions">
                                                    <button type="button" class="mg-btn sm" data-open-form
                                                            data-title="Edit question" data-submit="Save changes"
                                                            data-id="<%# Eval("Id") %>" data-topic="<%# Eval("TopicId") %>"
                                                            data-text="<%#: Eval("QuestionText") %>" data-answer="<%#: Eval("CorrectAnswer") %>"
                                                            data-difficulty="<%#: Eval("Difficulty") %>" data-mistake="<%#: Eval("CommonMistake") %>"
                                                            data-active="<%# (bool)Eval("IsActive") ? "true" : "false" %>">Edit</button>

                                                    <asp:LinkButton runat="server" CssClass="mg-btn sm" CausesValidation="false"
                                                        CommandName="toggle" CommandArgument='<%# Eval("Id") %>'
                                                        Text='<%# (bool)Eval("IsActive") ? "Archive" : "Restore" %>' />

                                                    <asp:LinkButton runat="server" CssClass="mg-btn sm danger" CausesValidation="false"
                                                        CommandName="delete" CommandArgument='<%# Eval("Id") %>'
                                                        OnClientClick='<%# ConfirmDelete(Eval("Code"), Eval("ResponseCount")) %>' Text="Delete" />
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                                    <tr><td colspan="7" class="mg-empty">No questions found. Try clearing the filters or add a new question.</td></tr>
                                </asp:PlaceHolder>
                            </tbody>
                        </table>
                    </div>
                </section>
            </div>
</asp:Content>

<%-- ======================= ADD / EDIT QUESTION MODAL ======================= --%>
<asp:Content ID="ContentModals" ContentPlaceHolderID="Modals" runat="server">
    <div class="modal-overlay" id="formModal" data-open="<%: ShowForm ? "true" : "false" %>" aria-hidden="true">
        <div class="modal-card wide" role="dialog" aria-modal="true" aria-labelledby="formTitle">
            <button type="button" class="modal-close" data-close-modal aria-label="Close">&times;</button>

            <div class="modal-header">
                <div>
                    <h2 id="formTitle"><%: InputId > 0 ? "Edit question" : "Add question" %></h2>
                    <p>Questions feed the quizzes and the dashboard statistics.</p>
                </div>
            </div>

            <% if (!string.IsNullOrEmpty(FormError)) { %>
            <div class="pm-alert error"><%: FormError %></div>
            <% } %>

            <div id="modalFields" data-enter="true">
                <input type="hidden" name="Input.Id" data-field="id" value="<%: InputId %>">

                <div class="pm-field-row">
                    <div class="pm-field">
                        <label for="fTopic">Topic</label>
                        <select id="fTopic" name="Input.TopicId" data-field="topic" data-required data-label="Topic">
                            <option value="">Select a topic…</option>
                            <% foreach (var t in AllTopics) { %>
                            <option value="<%: t.Id %>" <%= SelectedIf(InputTopicId == t.Id.ToString()) %>><%: t.Name %><%: t.IsActive ? "" : " (archived)" %></option>
                            <% } %>
                        </select>
                        <small class="pm-error" data-error-for="fTopic"></small>
                    </div>

                    <div class="pm-field">
                        <label for="fDifficulty">Difficulty</label>
                        <select id="fDifficulty" name="Input.Difficulty" data-field="difficulty" data-required data-label="Difficulty">
                            <% foreach (var d in Difficulties) { %>
                            <option value="<%: d %>" <%= SelectedIf(InputDifficulty == d) %>><%: d %></option>
                            <% } %>
                        </select>
                        <small class="pm-error" data-error-for="fDifficulty"></small>
                    </div>
                </div>

                <div class="pm-field">
                    <label for="fText">Question</label>
                    <textarea id="fText" name="Input.QuestionText" data-field="text" rows="3"
                              placeholder="e.g. Convert 403₅ to base 10."
                              data-required data-label="Question" data-minlen="5" data-maxlen="500"><%: InputQuestionText %></textarea>
                    <small class="pm-error" data-error-for="fText"></small>
                </div>

                <div class="pm-field">
                    <label for="fAnswer">Correct answer</label>
                    <input type="text" id="fAnswer" name="Input.CorrectAnswer" data-field="answer" value="<%: InputCorrectAnswer %>"
                           placeholder="e.g. 103" data-required data-label="Correct answer" data-maxlen="200">
                    <small class="pm-error" data-error-for="fAnswer"></small>
                </div>

                <div class="pm-field">
                    <label for="fMistake">Common mistake <span class="pm-hint">(optional – shown on the dashboard alert)</span></label>
                    <textarea id="fMistake" name="Input.CommonMistake" data-field="mistake" rows="2"
                              placeholder="What do students usually get wrong?"
                              data-label="Common mistake" data-maxlen="500"><%: InputCommonMistake %></textarea>
                    <small class="pm-error" data-error-for="fMistake"></small>
                </div>

                <div class="pm-check-row">
                    <label class="pm-check">
                        <input type="checkbox" name="Input.IsActive" value="true" data-field="active" <%= Checked(InputIsActive) %>>
                        <span>Active (counted in the question bank)</span>
                    </label>
                </div>

                <div class="pm-actions">
                    <button type="button" class="pm-btn ghost" data-close-modal>Cancel</button>
                    <asp:LinkButton ID="formSubmit" runat="server" ClientIDMode="Static" CssClass="pm-btn primary"
                        CausesValidation="false" OnClientClick="return validateModalForm();" OnClick="formSubmit_Click" Text="Add question" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script src="js/managecontent.js"></script>
</asp:Content>
