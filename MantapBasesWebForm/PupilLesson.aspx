<%@ Page Title="Lesson | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="PupilLesson.aspx.cs" Inherits="MantapBasesWebForm.PupilLessonPage" %>
<%@ MasterType VirtualPath="~/Pupil.master" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="server">

    <div class="breadcrumb"><a href="PupilTopics.aspx">Topics</a> › <%: Topic.Name %></div>
    <div class="page-title">
        <h1><%: Topic.Name %></h1>
        <p class="muted"><%: MantapBasesWebForm.PupilData.DescribeTopic(Topic.BaseNumber) %></p>
    </div>

    <% if (FlashSuccess != null) { %>
        <div class="alert-success"><%: FlashSuccess %></div>
    <% } %>

    <div class="two-col">
        <section class="section-card lesson">
            <% if (Current == null) { %>
                <p class="muted">This topic has no lessons yet. Please check again later.</p>
            <% } else { %>
                <span class="muted small">Lesson <%= Step + 1 %> of <%= Lessons.Count %></span>
                <h2 class="lesson-title"><%: Current.Title %></h2>

                <%-- Lesson content is HTML stored in the Lessons table --%>
                <div class="lesson-body"><%= Current.Content %></div>

                <div class="converter-box">
                    <h3>🔢 Base converter</h3>
                    <div class="converter">
                        <div><label for="cNum">Number</label><input id="cNum" type="text" value="<%: DefaultNumber %>" /></div>
                        <div><label for="cFrom">From base</label><select id="cFrom" data-default="<%= DefaultFrom %>"></select></div>
                        <div><label for="cTo">To base</label><select id="cTo" data-default="10"></select></div>
                    </div>
                    <div class="conv-out" id="cOut"></div>
                </div>

                <div class="lesson-nav">
                    <% if (Step > 0) { %>
                        <a href="PupilLesson.aspx?topicId=<%= Topic.Id %>&amp;step=<%= Step - 1 %>" class="btn btn-soft">← Previous</a>
                    <% } else { %>
                        <span></span>
                    <% } %>
                    <asp:Button ID="btnComplete" runat="server" CssClass="btn btn-primary" OnClick="btnComplete_Click" CausesValidation="false" />
                </div>
            <% } %>
        </section>

        <div class="side-col">
            <section class="section-card">
                <h2>Lessons in this topic</h2>
                <div class="side-list">
                    <% for (int i = 0; i < Lessons.Count; i++) { %>
                        <a href="PupilLesson.aspx?topicId=<%= Topic.Id %>&amp;step=<%= i %>" class="<%= i == Step ? "current" : "" %>">
                            <%= Completed.Contains(Lessons[i].Id) ? "✅" : "○" %> <%= i + 1 %>. <%: Lessons[i].Title %>
                        </a>
                    <% } %>
                </div>
                <div class="bar mt"><div style="width:<%= TopicPercent %>%"></div></div>
                <p class="muted small"><%= TopicPercent %>% complete</p>
            </section>

            <section class="section-card">
                <h2>Ready to test yourself?</h2>
                <p class="muted small">Finish the lessons, then attempt the quiz for this topic.</p>
                <a href="<%: MantapBasesWebForm.PupilLinks.Quiz %>?topicId=<%= Topic.Id %>" class="btn btn-green btn-block mt">📝 Attempt quiz</a>
            </section>
        </div>
    </div>
</asp:Content>
