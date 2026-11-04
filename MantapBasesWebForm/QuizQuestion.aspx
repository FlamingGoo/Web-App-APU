<%@ Page Title="Quiz | MantapBases" Language="C#" MasterPageFile="~/Pupil.master" AutoEventWireup="true" CodeBehind="QuizQuestion.aspx.cs" Inherits="MantapBasesWebForm.QuizQuestionPage" %>
<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
<div class="quiz-shell" id="activeQuiz" data-deadline="<%: Run.DeadlineUtc.HasValue ? Run.DeadlineUtc.Value.ToString("o") : "" %>">
    <div class="quiz-page-heading compact"><div><a class="quiz-back" href="AttemptQuiz.aspx">← Quiz selection</a><h1><%: Run.Title %></h1></div><div class="quiz-timer"><span>Time remaining</span><strong id="quizClock" role="timer"><%: Run.DeadlineUtc.HasValue ? "—:—" : "No limit" %></strong></div></div>
    <div class="quiz-workspace">
        <div>
            <section class="quiz-question-progress"><div><span>Question <strong><%: Run.Step + 1 %></strong> of <%: Run.Questions.Count %></span><span><%: Run.Answers.Count %> answers saved</span></div><div class="quiz-progress-track"><div style="width:<%= (Run.Step + 1) * 100 / Run.Questions.Count %>%"></div></div></section>
            <section class="quiz-panel quiz-question-card">
                <div class="quiz-card-top"><span class="quiz-label">QUESTION <%: Run.Step + 1 %></span><span class="quiz-difficulty"><%: Current.Difficulty %></span></div>
                <h2><%: Current.Text %></h2><p class="quiz-caption"><%: Current.Options.Count > 0 ? "Choose one answer." : "Enter your answer using the same base notation as the question." %></p>
                <% if (!string.IsNullOrEmpty(ErrorMessage)) { %><div class="quiz-alert error" role="alert"><%: ErrorMessage %></div><% } %>
                <fieldset class="quiz-options"><legend class="quiz-sr-only">Your answer</legend>
                <% for (int i = 0; i < Current.Options.Count; i++) { %>
                    <label class="quiz-option"><input type="radio" name="Answer" value="<%: Current.Options[i] %>" <%= Checked(SelectedAnswer == Current.Options[i]) %> /><span class="quiz-option-letter"><%: (char)('A' + i) %></span><span><%: Current.Options[i] %></span><span class="quiz-option-dot" aria-hidden="true"></span></label>
                <% } %>
                <% if (Current.Options.Count == 0) { %><label for="textAnswer" class="quiz-sr-only">Your answer</label><input class="quiz-text-answer" id="textAnswer" name="Answer" maxlength="200" value="<%: SelectedAnswer %>" autocomplete="off" /><% } %>
                </fieldset>
            </section>
            <div class="quiz-question-actions"><button class="quiz-button secondary" name="Action" value="previous" <%= Run.Step == 0 ? "disabled" : "" %>>← Previous</button><span class="quiz-caption">Answers save when you move between questions.</span><% if (Run.Step < Run.Questions.Count - 1) { %><button class="quiz-button" name="Action" value="next">Save &amp; next →</button><% } else { %><button class="quiz-button" name="Action" value="finish">Submit quiz →</button><% } %></div>
        </div>
        <aside class="quiz-panel quiz-navigator"><h2>Question navigator</h2><p class="quiz-caption">Review your answers before submitting.</p><div class="quiz-nav-grid"><% for (int i = 0; i < Run.Questions.Count; i++) { %><button name="Action" value="<%: i %>" class="<%= i == Run.Step ? "current" : Run.Answers.ContainsKey(Run.Questions[i].Id) ? "answered" : "" %>" aria-label="Question <%: i + 1 %><%: Run.Answers.ContainsKey(Run.Questions[i].Id) ? ", answered" : ", unanswered" %>" <%= i == Run.Step ? "aria-current=\"step\"" : "" %>><%: i + 1 %></button><% } %></div><div class="quiz-nav-key"><span><i class="saved"></i>Answered</span><span><i class="current"></i>Current</span><span><i></i>Unanswered</span></div><div class="quiz-review-note"><strong>Check your working</strong><p>Keep track of place values and the base requested in each question. Correct answers and explanations appear after submission.</p></div><button class="quiz-button full" name="Action" value="finish" id="finishQuiz">Submit quiz</button></aside>
    </div>
    <input type="hidden" name="RunToken" value="<%: Run.Token %>" />
    <input type="hidden" name="QuestionId" value="<%: Current.Id %>" />
</div>
</asp:Content>
<asp:Content ID="Script" ContentPlaceHolderID="Scripts" runat="server"><script>
(function () {
    var root = document.getElementById('activeQuiz'), clock = document.getElementById('quizClock');
    if (!root || !root.dataset.deadline) return;
    var deadline = Date.parse(root.dataset.deadline), submitted = false;
    function tick() {
        var seconds = Math.max(0, Math.ceil((deadline - Date.now()) / 1000));
        clock.textContent = Math.floor(seconds / 60) + ':' + String(seconds % 60).padStart(2, '0');
        clock.parentElement.classList.toggle('urgent', seconds <= 60);
        if (seconds === 0 && !submitted) { submitted = true; document.getElementById('finishQuiz').click(); }
    }
    tick(); window.setInterval(tick, 1000);
})();
</script></asp:Content>
