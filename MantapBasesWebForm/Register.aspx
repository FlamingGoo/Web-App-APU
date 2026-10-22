<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MantapBasesWebForm.RegisterPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Create Account | MantapBases</title>
    <link rel="stylesheet" runat="server" href="~/css/register.css" />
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
                <h1>Start Your Number Bases Journey</h1>
                <p class="sub">Master conversions between Base 2, 5, 8 and 10 with visual explanations and guided practice.</p>
            </div>

            <div class="examples">
                <div class="example"><span>Base 2 to 10</span><strong>1101<sub>2</sub> = 13<sub>10</sub></strong></div>
                <div class="example"><span>Base 5 to 10</span><strong>403<sub>5</sub> = 103<sub>10</sub></strong></div>
                <div class="example"><span>Base 8 to 2</span><strong>74<sub>8</sub> = 111100<sub>2</sub></strong></div>
            </div>

            <ul class="features">
                <li>
                    <span class="check">&#10003;</span>
                    <div><strong>Gamified Quizzes</strong><small>Fast-paced challenges with instant scoring</small></div>
                </li>
                <li>
                    <span class="check">&#10003;</span>
                    <div><strong>Real-Time Performance Reports</strong><small>Track your strengths and weak areas</small></div>
                </li>
                <li>
                    <span class="check">&#10003;</span>
                    <div><strong>Step-by-Step Workings</strong><small>Learn the method, not just the answer</small></div>
                </li>
            </ul>
        </section>

        <!-- RIGHT PANEL -->
        <section class="right">
            <div class="form-box wide">
                <h2>Create your account</h2>
                <p class="muted">Join the platform and start learning today.</p>

                <form id="registerForm" runat="server" novalidate="novalidate">
                    <input type="hidden" name="Role" id="role" value="<%: Role %>">
                    <input type="hidden" id="minPw" value="<%: MinPasswordLength %>">

                    <div class="field">
                        <label for="fullName">Full name</label>
                        <input type="text" id="fullName" name="FullName" value="<%: FullName %>"
                               placeholder="e.g. Aisyah Razak" autocomplete="name">
                        <small class="error" id="fullNameError"></small>
                    </div>

                    <div class="row-2">
                        <div class="field">
                            <label for="username">Username</label>
                            <input type="text" id="username" name="Username" value="<%: Username %>"
                                   placeholder="e.g. aisyah_spm" autocomplete="username">
                            <small class="error" id="usernameError"></small>
                        </div>
                        <div class="field">
                            <label for="email">Email address</label>
                            <input type="email" id="email" name="Email" value="<%: Email %>"
                                   placeholder="name@school.edu.my" autocomplete="email">
                            <small class="error" id="emailError"></small>
                        </div>
                    </div>

                    <div class="field">
                        <label for="school">School and class</label>
                        <input type="text" id="school" name="School" value="<%: School %>"
                               placeholder="e.g. Seri Bintang Secondary School, Form 4 A">
                        <small class="error" id="schoolError"></small>
                    </div>

                    <div class="row-2">
                        <div class="field">
                            <label for="password">Password</label>
                            <div class="pw-wrap">
                                <input type="password" id="password" name="Password"
                                       placeholder="Minimum <%: MinPasswordLength %> characters" autocomplete="new-password">
                                <button type="button" class="toggle" data-target="password">Show</button>
                            </div>
                            <small class="error" id="pwError"></small>
                        </div>
                        <div class="field">
                            <label for="confirmPassword">Confirm password</label>
                            <div class="pw-wrap">
                                <input type="password" id="confirmPassword" name="ConfirmPassword"
                                       placeholder="Re-enter password" autocomplete="new-password">
                                <button type="button" class="toggle" data-target="confirmPassword">Show</button>
                            </div>
                            <small class="error" id="confirmError"></small>
                        </div>
                    </div>

                    <div class="strength">
                        <div class="bars"><span></span><span></span><span></span><span></span></div>
                        <small id="strengthText">Password strength</small>
                    </div>

                    <label class="remember terms">
                        <input type="checkbox" name="AcceptTerms" id="terms" value="true">
                        I agree to the Terms of Service and Privacy Policy
                    </label>
                    <small class="error" id="termsError"></small>

                    <asp:Button ID="btnRegister" runat="server" CssClass="btn-primary" Text="Create Account" OnClick="btnRegister_Click" />
                    <p class="server-error"><%: ErrorMessage %></p>
                </form>

                <p class="signup">Already have an account? <a href="LoginPage.aspx" class="link">Sign in</a></p>
            </div>
        </section>

    </main>
    <script src="js/register.js"></script>
</body>
</html>
