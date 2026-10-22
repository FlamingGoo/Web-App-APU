(function () {
    const form = document.getElementById("settingsForm");
    const dataPane = document.getElementById("dataPane");
    const tabs = document.querySelectorAll(".set-tab");
    const activeTabInput = document.getElementById("activeTab");
    const saveBar = document.getElementById("saveBar");
    if (!form) return;

    // ---------- Tabs ----------
    function showTab(name, pushUrl) {
        tabs.forEach(t => t.classList.toggle("active", t.dataset.tab === name));

        const isData = name === "data";
        form.hidden = isData;
        if (dataPane) dataPane.hidden = !isData;
        form.querySelectorAll(".set-pane").forEach(p => (p.hidden = p.dataset.pane !== name));
        if (activeTabInput && !isData) activeTabInput.value = name;

        if (pushUrl) {
            const url = new URL(window.location.href);
            url.searchParams.set("tab", name);
            if (!isData) url.searchParams.delete("table");
            window.history.replaceState({}, "", url);
        }
    }

    tabs.forEach(tab => tab.addEventListener("click", () => {
        // The data tab is built on the server (counts, previews), so load it with a normal request
        if (tab.dataset.tab === "data" && !(dataPane && dataPane.children.length)) {
            window.location.href = "Settings.aspx?tab=data";
            return;
        }
        showTab(tab.dataset.tab, true);
    }));

    // ---------- Unsaved changes bar ----------
    function markDirty() { if (saveBar) saveBar.hidden = false; }
    form.addEventListener("input", markDirty);
    form.addEventListener("change", markDirty);
    const discard = document.getElementById("discardBtn");
    if (discard) discard.addEventListener("click", () => { window.location.href = "Settings.aspx?tab=" + (activeTabInput ? activeTabInput.value : "general"); });

    // ---------- Client-side validation ----------
    function check(el) {
        if (el.type === "checkbox" || el.type === "hidden") return "";
        const label = el.dataset.label || "This field";
        const v = el.value.trim();

        if ("required" in el.dataset && !v) return label + " is required.";
        if (!v) return "";

        if (el.dataset.minlen && v.length < Number(el.dataset.minlen))
            return label + " must be at least " + el.dataset.minlen + " characters.";
        if (el.dataset.maxlen && v.length > Number(el.dataset.maxlen))
            return label + " must be " + el.dataset.maxlen + " characters or fewer.";

        if (el.dataset.pattern && !new RegExp(el.dataset.pattern).test(v))
            return el.dataset.patternmsg || label + " is not in the right format.";

        if (el.type === "number") {
            const n = Number(v);
            if (!Number.isInteger(n)) return label + " must be a whole number.";
            if (el.min !== "" && n < Number(el.min)) return label + " must be at least " + el.min + ".";
            if (el.max !== "" && n > Number(el.max)) return label + " must be at most " + el.max + ".";
        }
        return "";
    }

    // Called by the Save button (OnClientClick). Returning false stops the postback.
    window.validateSettings = function () {
        let firstBadTab = null;
        form.querySelectorAll("input, textarea").forEach(el => {
            const msg = check(el);
            const target = el.id ? form.querySelector('[data-error-for="' + el.id + '"]') : null;
            if (target) target.textContent = msg;
            el.classList.toggle("invalid", msg !== "");
            if (msg && !firstBadTab) {
                const pane = el.closest(".set-pane");
                firstBadTab = pane ? pane.dataset.pane : null;
            }
        });
        if (firstBadTab) {
            showTab(firstBadTab, true);
            return false;
        }
        return true;
    };

    // Enter in a text box saves instead of submitting the whole page by accident
    form.addEventListener("keydown", e => {
        if (e.key === "Enter" && e.target.tagName === "INPUT" && e.target.type !== "checkbox") {
            e.preventDefault();
            const save = document.getElementById("saveBar");
            const btn = save ? save.querySelector("a.pm-btn.primary") : null;
            if (btn) btn.click();
        }
    });
})();
