<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginPage.aspx.cs" Inherits="MantapBasesWebForm.LoginPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Sign In | MantapBases</title>
    <link rel="stylesheet" runat="server" href="~/css/loginpage.css" />
</head>
<body>
    <main class="container">

        <!-- LEFT PANEL -->
        <section class="left">
            <div class="brand">
                <a href="Default.aspx" style="text-decoration:none; display:flex; align-items:center; gap:10px;">
                    <span class="logo">M</span>
                    <span class="brand-name">MantapBases</span>
                </a>
            </div>

            <div class="hero">
                <span class="tag">Form 4 Mathematics</span>
                <h1>Master Number Bases with Confidence</h1>
                <p class="sub">Learn conversions between Base 2, 5, 8 and 10 through interactive quizzes and clear, step-by-step solutions.</p>
            </div>

            <ul class="features">
                <li>
                    <span class="check">&#10003;</span>
                    <div>
                        <strong>Interactive Quizzes</strong>
                        <small>Practise base conversions with instant feedback</small>
                    </div>
                </li>
                <li>
                    <span class="check">&#10003;</span>
                    <div>
                        <strong>Step-by-Step Solutions</strong>
                        <small>See the full working behind every answer</small>
                    </div>
                </li>
                <li>
                    <span class="check">&#10003;</span>
                    <div>
                        <strong>Progress Tracking</strong>
                        <small>Monitor your results and work towards your target grade</small>
                    </div>
                </li>
            </ul>

            <p class="left-footer">Aligned with the Malaysian secondary school mathematics syllabus</p>
        </section>

        <!-- RIGHT PANEL -->
        <section class="right">
            <div class="form-box">
                <h2>Welcome back</h2>
                <p class="muted">Sign in to continue your learning.</p>

                <div class="tabs" role="tablist">
                    <button type="button" class="tab active" data-role="pupil">Student</button>
                    <button type="button" class="tab" data-role="staff">Admin</button>
                </div>
                <% if (ShowClosed) { %>
                <p class="error">New registrations are currently closed. Please contact your school administrator.</p>
                <% } %>
                <% if (ShowRegistered) { %>
                <p class="success">Account created successfully. Please sign in.</p>
                <% } %>

                <form id="loginForm" runat="server" novalidate="novalidate">
                    <input type="hidden" name="Role" id="role" value="<%: Role %>">

                    <div class="field">
                        <label for="username">Username or email</label>
                        <input type="text" id="username" name="Username" value="<%: Username %>"
                               placeholder="Enter your username or email" autocomplete="username">
                        <small class="error" id="userError"></small>
                    </div>

                    <div class="field">
                        <div class="label-row">
                            <label for="password">Password</label>
                            <a href="#" class="link">Forgot password?</a>
                        </div>
                        <div class="pw-wrap">
                            <input type="password" id="password" name="Password"
                                   placeholder="Enter your password" autocomplete="current-password">
                            <button type="button" id="togglePw" class="toggle">Show</button>
                        </div>
                        <small class="error" id="pwError"></small>
                    </div>

                    <label class="remember">
                        <input type="checkbox" name="Remember" id="remember" value="true">
                        Remember me on this device
                    </label>

                    <asp:Button ID="btnLogin" runat="server" CssClass="btn-primary" Text="Sign In" OnClick="btnLogin_Click" />
                    <p class="server-error"><%: ErrorMessage %></p>
                </form>

                <div class="demo-box">
                    <span>Demo accounts</span>
                    <div>
                        <a href="#" id="pupilDemo">Student</a>
                        <a href="#" id="adminDemo">Admin</a>
                    </div>
                </div>

                <p class="signup">Don't have an account? <a href="Register.aspx" class="link">Create one</a></p>
            </div>
        </section>

    </main>
    <script src="js/login.js"></script>
</body>
</html>
