<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MantapBasesWebForm.DefaultPage" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>MantapBases | Learn Number Bases Online</title>

    <!-- Google Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous">
    <link href="https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@500;700&family=Plus+Jakarta+Sans:wght@400;500;600;700;800&display=swap" rel="stylesheet">

    <link rel="stylesheet" runat="server" href="~/css/home.css" />
</head>
<body>
    <form id="form1" runat="server">

    <!-- NAVBAR -->
    <header class="navbar">
        <div class="nav-inner">
            <a class="brand" href="Default.aspx">
                <span class="logo">M</span>
                <span class="brand-name">MantapBases</span>
            </a>

            <nav class="nav-links">
                <a href="#home">Home</a>
                <a href="#features">Features</a>
                <a href="#how">How It Works</a>
            </nav>

            <div class="nav-actions">
                <asp:PlaceHolder ID="phSignedIn" runat="server">
                    <span class="welcome">Hi, <%: UserName %></span>
                    <asp:PlaceHolder ID="phAdminLink" runat="server">
                        <a href="AdminDashboard.aspx" class="btn btn-solid">Dashboard</a>
                    </asp:PlaceHolder>
                    <% if (!MantapBasesWebForm.Auth.IsAdmin) { %>
                    <a href="PupilProgress.aspx" class="btn btn-solid">My Progress</a>
                    <% } %>
                    <span class="inline-form">
                        <asp:LinkButton ID="lnkLogout" runat="server" CssClass="btn btn-outline" CausesValidation="false" OnClick="lnkLogout_Click">Logout</asp:LinkButton>
                    </span>
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="phGuest" runat="server">
                    <a href="LoginPage.aspx" class="btn btn-outline">Login</a>
                    <a href="Register.aspx" class="btn btn-solid">Sign Up</a>
                </asp:PlaceHolder>
            </div>
        </div>
    </header>

    <!-- HERO -->
    <section class="hero" id="home">
        <div class="hero-inner">
            <div class="hero-text">
                <span class="tag">Form 4 Mathematics</span>
                <h1>Learn Number Bases <span class="gradient">the Easy Way</span></h1>
                <p>Master conversions between Base 2, 5, 8, and 10 through interactive quizzes, clear visual explanations, and step-by-step solutions.</p>
                <div class="hero-buttons">
                    <asp:PlaceHolder ID="phHeroSignedIn" runat="server">
                        <asp:PlaceHolder ID="phHeroAdmin" runat="server">
                            <a href="AdminDashboard.aspx" class="btn btn-solid btn-lg">Go to Dashboard</a>
                        </asp:PlaceHolder>
                        <% if (!MantapBasesWebForm.Auth.IsAdmin) { %>
                        <a href="PupilProgress.aspx" class="btn btn-solid btn-lg">View My Progress</a>
                        <% } %>
                        <a href="#features" class="btn btn-ghost btn-lg">Explore Features</a>
                    </asp:PlaceHolder>
                    <asp:PlaceHolder ID="phHeroGuest" runat="server">
                        <a href="Register.aspx" class="btn btn-solid btn-lg">Get Started Free</a>
                        <a href="LoginPage.aspx" class="btn btn-ghost btn-lg">I Already Have an Account</a>
                    </asp:PlaceHolder>
                </div>
            </div>

            <div class="hero-card">
                <p class="card-label">Example: Convert 1101<sub>2</sub> to Base 10</p>
                <div class="working">
                    <div class="row"><span>1 &times; 2<sup>3</sup></span><strong>8</strong></div>
                    <div class="row"><span>1 &times; 2<sup>2</sup></span><strong>4</strong></div>
                    <div class="row"><span>0 &times; 2<sup>1</sup></span><strong>0</strong></div>
                    <div class="row"><span>1 &times; 2<sup>0</sup></span><strong>1</strong></div>
                    <div class="row total"><span>Total</span><strong>13<sub>10</sub></strong></div>
                </div>
                <div class="bases">
                    <span>Base 2</span><span>Base 5</span><span>Base 8</span><span>Base 10</span>
                </div>
            </div>
        </div>
    </section>

    <!-- FEATURES -->
    <section class="section" id="features">
        <div class="section-inner">
            <h2>Everything You Need to Master Number Bases</h2>
            <p class="section-sub">Practise, understand, and track your progress in one place.</p>

            <div class="cards">
                <article class="card">
                    <div class="icon">1</div>
                    <h3>Interactive Quizzes</h3>
                    <p>Test your skills with conversion questions and get instant scoring and feedback.</p>
                </article>
                <article class="card">
                    <div class="icon">2</div>
                    <h3>Step-by-Step Solutions</h3>
                    <p>See the full working behind every answer so you learn the method, not just the result.</p>
                </article>
                <article class="card">
                    <div class="icon">3</div>
                    <h3>Progress Reports</h3>
                    <p>Track your results over time and discover which topics need more practice.</p>
                </article>
            </div>
        </div>
    </section>

    <!-- HOW IT WORKS -->
    <section class="section alt" id="how">
        <div class="section-inner">
            <h2>How It Works</h2>
            <p class="section-sub">Get started in three simple steps.</p>

            <div class="steps">
                <div class="step">
                    <span class="num">1</span>
                    <h3>Create an Account</h3>
                    <p>Sign up for free as a student.</p>
                </div>
                <div class="step">
                    <span class="num">2</span>
                    <h3>Practise Conversions</h3>
                    <p>Work through quizzes across Base 2, 5, 8, and 10.</p>
                </div>
                <div class="step">
                    <span class="num">3</span>
                    <h3>Track Your Progress</h3>
                    <p>Review your scores and improve with every attempt.</p>
                </div>
            </div>
        </div>
    </section>

    <!-- CALL TO ACTION -->
    <asp:PlaceHolder ID="phCta" runat="server">
        <section class="cta">
            <h2>Ready to start learning?</h2>
            <p>Create your free account and begin practising today.</p>
            <a href="Register.aspx" class="btn btn-white btn-lg">Create Free Account</a>
        </section>
    </asp:PlaceHolder>

    <!-- FOOTER -->
    <footer class="footer">
        <div class="footer-inner">
            <span>&copy; 2026 MantapBases. All rights reserved.</span>
            <span>Form 4 Mathematics Learning Platform</span>
        </div>
    </footer>

    </form>
</body>
</html>
