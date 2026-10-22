(function () {
    const modal = document.getElementById("formModal");
    if (!modal) return;

    // All the fields of the add / edit window live in this box (the page has one server form,
    // so the window is not a <form> of its own)
    const form = document.getElementById("modalFields") || modal;
    const title = document.getElementById("formTitle");
    const submit = document.getElementById("formSubmit");

    // ---------- Open / close ----------
    function openModal() {
        modal.classList.add("open");
        modal.setAttribute("aria-hidden", "false");
        document.body.classList.add("modal-lock");
        const first = form.querySelector("input[type=text], input[type=number], textarea, select");
        if (first) setTimeout(() => first.focus(), 50);
    }
    function closeModal() {
        modal.classList.remove("open");
        modal.setAttribute("aria-hidden", "true");
        document.body.classList.remove("modal-lock");
    }

    // Fill the fields from the data-* attributes of the clicked button
    function fillForm(btn) {
        form.querySelectorAll("[data-field]").forEach(el => {
            const value = btn.dataset[el.dataset.field] ?? "";
            if (el.type === "checkbox") el.checked = value === "true";
            else el.value = value;
        });
        form.querySelectorAll(".pm-error").forEach(e => (e.textContent = ""));
        form.querySelectorAll(".invalid").forEach(e => e.classList.remove("invalid"));
        const serverError = modal.querySelector(".modal-card > .pm-alert");
        if (serverError) serverError.remove();

        if (btn.dataset.title) title.textContent = btn.dataset.title;
        if (btn.dataset.submit && submit) submit.textContent = btn.dataset.submit;
    }

    document.querySelectorAll("[data-open-form]").forEach(btn =>
        btn.addEventListener("click", () => { fillForm(btn); openModal(); }));

    modal.querySelectorAll("[data-close-modal]").forEach(btn =>
        btn.addEventListener("click", closeModal));
    modal.addEventListener("click", e => { if (e.target === modal) closeModal(); });
    document.addEventListener("keydown", e => { if (e.key === "Escape") closeModal(); });

    // Re-open after a server-side validation error or when arriving via "+ Add"
    if (modal.dataset.open === "true") openModal();

    // ---------- Client-side validation ----------
    function check(el) {
        if (el.type === "checkbox" || el.type === "hidden") return "";
        const label = el.dataset.label || "This field";
        const v = el.value.trim();

        if ("required" in el.dataset && !v) return `${label} is required.`;
        if (!v) return "";

        if (el.dataset.minlen && v.length < Number(el.dataset.minlen))
            return `${label} must be at least ${el.dataset.minlen} characters.`;
        if (el.dataset.maxlen && v.length > Number(el.dataset.maxlen))
            return `${label} must be ${el.dataset.maxlen} characters or fewer.`;

        if (el.type === "number") {
            const n = Number(v);
            if (!Number.isInteger(n)) return `${label} must be a whole number.`;
            if (el.min !== "" && n < Number(el.min)) return `${label} must be at least ${el.min}.`;
            if (el.max !== "" && n > Number(el.max)) return `${label} must be at most ${el.max}.`;
        }
        return "";
    }

    // Called by the Save button (OnClientClick="return validateModalForm();").
    // Returning false stops the postback.
    window.validateModalForm = function () {
        let ok = true;
        form.querySelectorAll("[data-field]").forEach(el => {
            const msg = check(el);
            const target = form.querySelector(`[data-error-for="${el.id}"]`);
            if (target) target.textContent = msg;
            el.classList.toggle("invalid", msg !== "");
            if (msg) ok = false;
        });
        return ok;
    };

    // Pressing Enter in a single-line field clicks the Save button
    form.addEventListener("keydown", e => {
        if (e.key !== "Enter" || e.target.tagName !== "INPUT") return;
        e.preventDefault();
        if (submit) submit.click();
    });

    // ---------- Auto-apply filters (Manage Questions) ----------
    const filter = document.getElementById("filterForm");
    if (filter) {
        function applyFilters() {
            const params = new URLSearchParams();
            filter.querySelectorAll("input[name], select[name]").forEach(el => {
                if (el.value.trim() !== "") params.set(el.name, el.value.trim());
            });
            const query = params.toString();
            window.location.href = window.location.pathname + (query ? "?" + query : "");
        }

        filter.querySelectorAll("select").forEach(s => s.addEventListener("change", applyFilters));
        const filterBtn = document.getElementById("filterBtn");
        if (filterBtn) filterBtn.addEventListener("click", applyFilters);
        filter.addEventListener("keydown", e => {
            if (e.key === "Enter" && e.target.tagName === "INPUT") { e.preventDefault(); applyFilters(); }
        });
    }
})();
