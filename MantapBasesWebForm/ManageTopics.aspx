<%@ Page Title="Manage Topics | MantapBases" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeBehind="ManageTopics.aspx.cs" Inherits="MantapBasesWebForm.ManageTopicsPage" %>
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
                            <h2>Topics</h2>
                            <p>Create and organise the Number Bases modules students practise.</p>
                        </div>
                        <button type="button" class="mg-btn primary" data-open-form
                                data-title="New topic" data-submit="Create topic"
                                data-id="0" data-name="" data-label="" data-base=""
                                data-sort="<%: NextSort %>" data-active="true">
                            + New topic
                        </button>
                    </div>

                    <div class="table-responsive">
                        <table class="data-table">
                            <thead>
                                <tr>
                                    <th>ORDER</th>
                                    <th>TOPIC</th>
                                    <th>BASE</th>
                                    <th>QUESTIONS</th>
                                    <th>ATTEMPTS</th>
                                    <th>STATUS</th>
                                    <th style="text-align:right;">ACTIONS</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptTopics" runat="server" OnItemCommand="rptTopics_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("SortOrder") %></td>
                                            <td>
                                                <span class="base-badge <%#: Eval("BadgeClass") %>"><%#: Eval("BadgeLabel") %></span>
                                                <strong style="margin-left:8px;"><%#: Eval("Name") %></strong>
                                            </td>
                                            <td><%#: BaseText(Eval("BaseNumber")) %></td>
                                            <td><%# Eval("QuestionCount") %></td>
                                            <td><%# Eval("AttemptCount") %></td>
                                            <td>
                                                <%# (bool)Eval("IsActive")
                                                    ? "<span class=\"badge-status status-green\">Active</span>"
                                                    : "<span class=\"badge-status status-orange\">Archived</span>" %>
                                            </td>
                                            <td>
                                                <div class="mg-actions">
                                                    <button type="button" class="mg-btn sm" data-open-form
                                                            data-title="Edit topic" data-submit="Save changes"
                                                            data-id="<%# Eval("Id") %>" data-name="<%#: Eval("Name") %>" data-label="<%#: Eval("BadgeLabel") %>"
                                                            data-base="<%# Eval("BaseNumber") %>" data-sort="<%# Eval("SortOrder") %>"
                                                            data-active="<%# (bool)Eval("IsActive") ? "true" : "false" %>">
                                                        Edit
                                                    </button>

                                                    <asp:LinkButton runat="server" CssClass="mg-btn sm" CausesValidation="false"
                                                        CommandName="toggle" CommandArgument='<%# Eval("Id") %>'
                                                        Text='<%# (bool)Eval("IsActive") ? "Archive" : "Restore" %>' />

                                                    <asp:LinkButton runat="server" CssClass="mg-btn sm danger" CausesValidation="false"
                                                        CommandName="delete" CommandArgument='<%# Eval("Id") %>'
                                                        OnClientClick='<%# ConfirmDelete(Eval("Name")) %>' Text="Delete" />
                                                </div>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
                                    <tr><td colspan="7" class="mg-empty">No topics yet. Click “New topic” to create the first one.</td></tr>
                                </asp:PlaceHolder>
                            </tbody>
                        </table>
                    </div>
                </section>
            </div>
</asp:Content>

<%-- ======================= ADD / EDIT TOPIC MODAL ======================= --%>
<asp:Content ID="ContentModals" ContentPlaceHolderID="Modals" runat="server">
    <div class="modal-overlay" id="formModal" data-open="<%: ShowForm ? "true" : "false" %>" aria-hidden="true">
        <div class="modal-card" role="dialog" aria-modal="true" aria-labelledby="formTitle">
            <button type="button" class="modal-close" data-close-modal aria-label="Close">&times;</button>

            <div class="modal-header">
                <div>
                    <h2 id="formTitle"><%: InputId > 0 ? "Edit topic" : "New topic" %></h2>
                    <p>Topics group questions and appear on the dashboard.</p>
                </div>
            </div>

            <% if (!string.IsNullOrEmpty(FormError)) { %>
            <div class="pm-alert error"><%: FormError %></div>
            <% } %>

            <div id="modalFields" data-enter="true">
                <input type="hidden" name="Input.Id" data-field="id" value="<%: InputId %>">

                <div class="pm-field">
                    <label for="fName">Topic name</label>
                    <input type="text" id="fName" name="Input.Name" data-field="name" value="<%: InputName %>"
                           placeholder="e.g. Base 5 (Quinary)"
                           data-required data-label="Topic name" data-minlen="2" data-maxlen="100">
                    <small class="pm-error" data-error-for="fName"></small>
                </div>

                <div class="pm-field-row">
                    <div class="pm-field">
                        <label for="fBase">Number base <span class="pm-hint">(optional)</span></label>
                        <input type="number" id="fBase" name="Input.BaseNumber" data-field="base" value="<%: InputBaseNumber %>"
                               min="2" max="16" placeholder="2 – 16" data-label="Number base">
                        <small class="pm-error" data-error-for="fBase"></small>
                    </div>
                    <div class="pm-field">
                        <label for="fSort">Display order</label>
                        <input type="number" id="fSort" name="Input.SortOrder" data-field="sort" value="<%: InputSortOrder %>"
                               min="1" max="99" data-required data-label="Display order">
                        <small class="pm-error" data-error-for="fSort"></small>
                    </div>
                </div>

                <div class="pm-field">
                    <label for="fLabel">Badge label <span class="pm-hint">(optional – defaults to “Base N”)</span></label>
                    <input type="text" id="fLabel" name="Input.BadgeLabel" data-field="label" value="<%: InputBadgeLabel %>"
                           placeholder="e.g. Base 5" data-label="Badge label" data-maxlen="40">
                    <small class="pm-error" data-error-for="fLabel"></small>
                </div>

                <div class="pm-check-row">
                    <label class="pm-check">
                        <input type="checkbox" name="Input.IsActive" value="true" data-field="active" <%= Checked(InputIsActive) %>>
                        <span>Active (visible on the dashboard)</span>
                    </label>
                </div>

                <div class="pm-actions">
                    <button type="button" class="pm-btn ghost" data-close-modal>Cancel</button>
                    <asp:LinkButton ID="formSubmit" runat="server" ClientIDMode="Static" CssClass="pm-btn primary"
                        CausesValidation="false" OnClientClick="return validateModalForm();" OnClick="formSubmit_Click" Text="Create topic" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="Scripts" runat="server">
    <script src="js/managecontent.js"></script>
</asp:Content>
