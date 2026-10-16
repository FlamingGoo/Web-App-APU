const form = document.getElementById("loginForm");
const username = document.getElementById("username");
const password = document.getElementById("password");
const roleInput = document.getElementById("role");
const userError = document.getElementById("userError");
const pwError = document.getElementById("pwError");
const remember = document.getElementById("remember");
const toggleBtn = document.getElementById("togglePw");

// ---- Role tabs ----
document.querySelectorAll(".tab").forEach(tab => {
    tab.addEventListener("click", () => {
        document.querySelectorAll(".tab").forEach(t => t.classList.remove("active"));
        tab.classList.add("active");
        roleInput.value = tab.dataset.role;
    });
});

// Keep the selected tab after a failed login
const savedTab = document.querySelector(`.tab[data-role="${roleInput.value}"]`);
if (savedTab) savedTab.click();

// ---- Show / hide password ----
toggleBtn.addEventListener("click", () => {
    const hidden = password.type === "password";
    password.type = hidden ? "text" : "password";
    toggleBtn.textContent = hidden ? "Hide" : "Show";
});

// ---- Demo accounts ----
function setRole(role) {
    document.querySelector(`.tab[data-role="${role}"]`).click();
}
document.getElementById("pupilDemo").addEventListener("click", e => {
    e.preventDefault();
    setRole("pupil");
    username.value = "danial_spm24";
    password.value = "demo1234";
});
document.getElementById("teacherDemo").addEventListener("click", e => {
    e.preventDefault();
    setRole("teacher");
    username.value = "arif@aiswa.edu.my";
    password.value = "demo1234";
});

// ---- Remember my username ----
if (!username.value && localStorage.getItem("rememberedId")) {
    username.value = localStorage.getItem("rememberedId");
    remember.checked = true;
}

// ---- Client-side validation ----
function validate() {
    let ok = true;
    userError.textContent = "";
    pwError.textContent = "";
    username.classList.remove("invalid");
    password.classList.remove("invalid");

    if (username.value.trim().length < 3) {
        userError.textContent = "Please enter your username or email (minimum 3 characters).";
        username.classList.add("invalid");
        ok = false;
    }
    if (password.value.length < 6) {
        pwError.textContent = "Password must be at least 6 characters.";
        password.classList.add("invalid");
        ok = false;
    }
    return ok;
}

form.addEventListener("submit", e => {
    if (!validate()) {
        e.preventDefault();
        return;
    }
    if (remember.checked) localStorage.setItem("rememberedId", username.value.trim());
    else localStorage.removeItem("rememberedId");
});