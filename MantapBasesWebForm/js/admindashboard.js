(function () {
    // ---------- Recent activity filter ----------
    const filterButtons = document.querySelectorAll(".filter-btn");
    const activityRows = document.querySelectorAll("#activityTable tbody tr[data-status]");
    filterButtons.forEach(btn => {
        btn.addEventListener("click", () => {
            filterButtons.forEach(b => b.classList.toggle("active", b === btn));
            activityRows.forEach(row => {
                row.hidden = !(btn.dataset.filter === "all" || row.dataset.status === btn.dataset.filter);
            });
        });
    });

    const menu = document.getElementById("profileMenu");
    const toggle = document.getElementById("profileToggle");
    const dropdown = document.getElementById("profileDropdown");
    const modal = document.getElementById("profileModal");
    if (!menu || !modal) return;

    // ---------- Dropdown ----------
    function closeDropdown() {
        dropdown.classList.remove("open");
        toggle.setAttribute("aria-expanded", "false");
    }
    toggle.addEventListener("click", e => {
        e.stopPropagation();
        const open = dropdown.classList.toggle("open");
        toggle.setAttribute("aria-expanded", String(open));
    });
    document.addEventListener("click", e => {
        if (!menu.contains(e.target)) closeDropdown();
    });

    // ---------- Modal ----------
    function showTab(name) {
        modal.querySelectorAll(".modal-tab").forEach(t =>
            t.classList.toggle("active", t.dataset.tab === name));
        modal.querySelectorAll(".modal-pane").forEach(p =>
            p.classList.toggle("active", p.dataset.pane === name));
    }
    function openModal(tab) {
        showTab(tab || "profile");
        modal.classList.add("open");
        modal.setAttribute("aria-hidden", "false");
        document.body.classList.add("modal-lock");
        closeDropdown();
    }
    function closeModal() {
        modal.classList.remove("open");
        modal.setAttribute("aria-hidden", "true");
        document.body.classList.remove("modal-lock");
    }

    document.querySelectorAll("[data-open-profile]").forEach(btn =>
        btn.addEventListener("click", () => openModal(btn.dataset.openProfile)));
    document.getElementById("profileClose").addEventListener("click", closeModal);
    modal.querySelectorAll("[data-close-modal]").forEach(btn =>
        btn.addEventListener("click", closeModal));
    modal.querySelectorAll(".modal-tab").forEach(tab =>
        tab.addEventListener("click", () => showTab(tab.dataset.tab)));
    modal.addEventListener("click", e => { if (e.target === modal) closeModal(); });
    document.addEventListener("keydown", e => {
        if (e.key === "Escape") { closeModal(); closeDropdown(); }
    });

    // Re-open automatically after saving or after a server error
    if (modal.dataset.openTab) openModal(modal.dataset.openTab);

    // ---------- Client-side validation ----------
    // The save buttons are server LinkButtons whose OnClientClick calls these functions;
    // returning false stops the postback.
    function setError(id, message) {
        const el = document.getElementById(id);
        if (el) el.textContent = message;
        return message === "";
    }

    window.validateProfileForm = function () {
        const name = document.getElementById("editFullName").value.trim();
        const email = document.getElementById("editEmail").value.trim();
        const school = document.getElementById("editSchool").value.trim();

        return [
            setError("editFullNameError", name.length >= 2 ? "" : "Please enter your full name."),
            setError("editEmailError", /^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email) ? "" : "Please enter a valid email address."),
            setError("editSchoolError", school.length >= 2 ? "" : "Please enter your school or organisation.")
        ].every(Boolean);
    };

    window.validatePasswordForm = function () {
        const box = document.getElementById("passwordForm");
        const minLen = Number(box.dataset.minpw || 8);
        const current = document.getElementById("currentPassword").value;
        const next = document.getElementById("newPassword").value;
        const confirm = document.getElementById("confirmNewPassword").value;

        return [
            setError("currentPasswordError", current ? "" : "Enter your current password."),
            setError("newPasswordError", next.length >= minLen ? "" : "Password must be at least " + minLen + " characters."),
            setError("confirmNewPasswordError", next === confirm && confirm ? "" : "Passwords do not match.")
        ].every(Boolean);
    };

    // Pressing Enter inside a form box clicks its main button (the page has one server form,
    // so the browser would otherwise submit the wrong thing)
    document.querySelectorAll("[data-enter]").forEach(box =>
        box.addEventListener("keydown", e => {
            if (e.key !== "Enter" || e.target.tagName !== "INPUT") return;
            e.preventDefault();
            const primary = box.querySelector(".pm-btn.primary");
            if (primary) primary.click();
        }));
})();

// ---------- Count-up on load (one-time, skipped for reduced motion) ----------
(function () {
    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches) return;

    document.querySelectorAll(".stat-value, .base-percent").forEach(el => {
        const node = el.firstChild;
        if (!node || node.nodeType !== 3) return;

        const m = node.nodeValue.match(/^(\s*)([\d,]+(?:\.\d+)?)([\s\S]*)$/);
        if (!m) return;

        const lead = m[1], num = m[2], rest = m[3];
        const end = parseFloat(num.replace(/,/g, ""));
        if (!isFinite(end) || end === 0) return;

        const decimals = (num.split(".")[1] || "").length;
        const useComma = num.indexOf(",") !== -1;
        const fmt = v => useComma
            ? v.toLocaleString("en-US", { minimumFractionDigits: decimals, maximumFractionDigits: decimals })
            : v.toFixed(decimals);

        const duration = 900;
        const start = performance.now();
        node.nodeValue = lead + fmt(0) + rest;

        function tick(now) {
            const t = Math.min(1, (now - start) / duration);
            const eased = 1 - Math.pow(1 - t, 3);
            node.nodeValue = lead + fmt(end * eased) + rest;
            if (t < 1) requestAnimationFrame(tick);
        }
        requestAnimationFrame(tick);
    });
})();
