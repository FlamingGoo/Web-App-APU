// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const form = document.getElementById("registerForm");
const f = {
    fullName: document.getElementById("fullName"),
    username: document.getElementById("username"),
    email: document.getElementById("email"),
    school: document.getElementById("school"),
    password: document.getElementById("password"),
    confirm: document.getElementById("confirmPassword"),
    terms: document.getElementById("terms")
};
const err = {
    fullName: document.getElementById("fullNameError"),
    username: document.getElementById("usernameError"),
    email: document.getElementById("emailError"),
    school: document.getElementById("schoolError"),
    password: document.getElementById("pwError"),
    confirm: document.getElementById("confirmError"),
    terms: document.getElementById("termsError")
};
const roleInput = document.getElementById("role");

// ---- Role tabs ----
document.querySelectorAll(".tab").forEach(tab => {
    tab.addEventListener("click", () => {
        document.querySelectorAll(".tab").forEach(t => t.classList.remove("active"));
        tab.classList.add("active");
        roleInput.value = tab.dataset.role;
    });
});
const savedTab = document.querySelector(`.tab[data-role="${roleInput.value}"]`);
if (savedTab) savedTab.click();

// ---- Show / hide password ----
document.querySelectorAll(".toggle").forEach(btn => {
    btn.addEventListener("click", () => {
        const input = document.getElementById(btn.dataset.target);
        const hidden = input.type === "password";
        input.type = hidden ? "text" : "password";
        btn.textContent = hidden ? "Hide" : "Show";
    });
});

// ---- Password strength meter ----
const bars = document.querySelector(".bars");
const strengthText = document.getElementById("strengthText");

f.password.addEventListener("input", () => {
    const v = f.password.value;
    let score = 0;
    if (v.length >= 8) score++;
    if (/[a-z]/.test(v) && /[A-Z]/.test(v)) score++;
    if (/\d/.test(v)) score++;
    if (/[^A-Za-z0-9]/.test(v)) score++;

    bars.className = "bars";
    if (!v) { strengthText.textContent = "Password strength"; return; }

    const levels = [
        ["weak", "Weak"], ["weak", "Weak"], ["fair", "Fair"], ["good", "Good"], ["strong", "Strong"]
    ];
    bars.classList.add(levels[score][0]);
    strengthText.textContent = levels[score][1];
});

// ---- Validation ----
function setError(key, message) {
    err[key].textContent = message;
    if (f[key] && f[key].classList) f[key].classList.toggle("invalid", message !== "");
}

function validate() {
    let ok = true;
    const check = (key, condition, message) => {
        if (condition) setError(key, "");
        else { setError(key, message); ok = false; }
    };

    check("fullName", f.fullName.value.trim().length >= 2, "Please enter your full name.");
    check("username", /^[A-Za-z0-9_.]{3,30}$/.test(f.username.value.trim()),
        "3-30 characters: letters, numbers, underscore or dot.");
    check("email", /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(f.email.value.trim()),
        "Please enter a valid email address.");
    check("school", f.school.value.trim().length >= 2, "Please enter your school and class.");
    check("password", f.password.value.length >= 8, "Password must be at least 8 characters.");
    check("confirm", f.confirm.value === f.password.value && f.confirm.value !== "",
        "Passwords do not match.");

    if (f.terms.checked) err.terms.textContent = "";
    else { err.terms.textContent = "You must accept the terms to continue."; ok = false; }

    return ok;
}

form.addEventListener("submit", e => {
    if (!validate()) e.preventDefault();
});