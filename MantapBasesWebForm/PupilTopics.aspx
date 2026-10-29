<%@ Page Title="Topics | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="PupilTopics.aspx.cs" Inherits="MantapBasesWebForm.PupilTopicsPage" %>
<%@ MasterType VirtualPath="~/Pupil.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">

    <div class="page-title">
        <h1>Topics: Number Bases</h1>
        <p class="muted">Pick a topic to start or continue its lesson.</p>
    </div>

    <div class="toolbar">
        <input type="search" name="q" value="<%: Search %>" placeholder="🔍 Search topics..." />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" CausesValidation="false" />
        <% foreach (var f in Filters) { %>
            <a href="PupilTopics.aspx?filter=<%= f[0] %>&amp;q=<%: Server.UrlEncode(Search) %>" class="chip <%= Filter == f[0] ? "active" : "" %>"><%: f[1] %></a>
        <% } %>
    </div>

    <% if (Topics.Count == 0) { %>
        <p class="muted">No topics match your search.</p>
    <% } %>

    <div class="topic-grid wide">
        <% foreach (var t in Topics) { %>
            <div class="topic-card">
                <div class="topic-top">
                    <span class="base-badge"><%: t.BadgeLabel %></span>
                    <span class="badge <%= t.Status %>"><%: t.StatusLabel %></span>
                </div>
                <h3><%: t.Name %></h3>
                <p class="muted small grow"><%: t.Description %></p>
                <div class="bar"><div style="width:<%= t.Percent %>%"></div></div>
                <div class="topic-foot">
                    <span><%= Math.Min(t.DoneCount, t.LessonCount) %>/<%= t.LessonCount %> lessons · <%= t.QuestionCount %> questions</span>
                    <span><%= t.Percent %>%</span>
                </div>
                <a href="PupilLesson.aspx?topicId=<%= t.Id %>" class="btn <%= t.Status == "done" ? "btn-soft" : "btn-primary" %> btn-block">
                    <%= t.Status == "done" ? "↻ Review lesson" : t.Status == "progress" ? "▶ Continue" : "▶ Start lesson" %>
                </a>
            </div>
        <% } %>
    </div>
</asp:Content>
