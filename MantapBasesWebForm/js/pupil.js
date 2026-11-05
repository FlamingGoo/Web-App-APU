// MantapBases – pupil pages script

// Mobile menu: open/close the sidebar
document.querySelectorAll('.menu-btn').forEach(function (btn) {
    btn.addEventListener('click', function () {
        document.getElementById('sidebar').classList.toggle('open');
    });
});

// Student account menu and profile dialog
(function () {
    var menu = document.getElementById('pupilProfileMenu');
    if (!menu) return;

    var toggle = document.getElementById('pupilProfileToggle');
    var dropdown = document.getElementById('pupilProfileDropdown');
    var dialog = document.getElementById('pupilProfileDialog');

    function setExpanded(expanded) {
        dropdown.classList.toggle('open', expanded);
        toggle.setAttribute('aria-expanded', String(expanded));
    }

    toggle.addEventListener('click', function () {
        setExpanded(!dropdown.classList.contains('open'));
    });
    document.addEventListener('click', function (event) {
        if (!menu.contains(event.target)) setExpanded(false);
    });
    menu.addEventListener('keydown', function (event) {
        if (event.key === 'Escape' && dropdown.classList.contains('open')) {
            setExpanded(false);
            toggle.focus();
        }
    });
    function showTab(name) {
        dialog.querySelectorAll('.modal-tab').forEach(function (tab) {
            tab.classList.toggle('active', tab.dataset.tab === name);
        });
        dialog.querySelectorAll('.modal-pane').forEach(function (pane) {
            var active = pane.dataset.pane === name;
            pane.classList.toggle('active', active);
            pane.querySelectorAll('input').forEach(function (input) {
                input.disabled = !active;
            });
        });
    }

    function openProfile(name) {
        setExpanded(false);
        showTab(name);
        dialog.showModal();
    }
    menu.querySelectorAll('[data-pupil-profile-tab]').forEach(function (button) {
        button.addEventListener('click', function () {
            openProfile(button.dataset.pupilProfileTab);
        });
    });
    dialog.querySelectorAll('.modal-tab').forEach(function (tab) {
        tab.addEventListener('click', function () { showTab(tab.dataset.tab); });
    });
    dialog.querySelectorAll('[data-close-modal], #pupilProfileClose').forEach(function (button) {
        button.addEventListener('click', function () { dialog.close(); });
    });
    dialog.addEventListener('close', function () {
        dialog.querySelectorAll('input[type="password"]').forEach(function (input) {
            input.value = '';
        });
        toggle.focus();
    });
    if (dialog.dataset.openTab) openProfile(dialog.dataset.openTab);
})();

// Base converter on the lesson page
(function () {
    var num = document.getElementById('cNum');
    var from = document.getElementById('cFrom');
    var to = document.getElementById('cTo');
    var out = document.getElementById('cOut');
    if (!num || !from || !to || !out) return;

    for (var b = 2; b <= 10; b++) {
        from.add(new Option('Base ' + b, b));
        to.add(new Option('Base ' + b, b));
    }
    from.value = from.getAttribute('data-default') || 2;
    to.value = to.getAttribute('data-default') || 10;

    function convert() {
        var value = num.value.trim();
        var f = parseInt(from.value, 10);
        var t = parseInt(to.value, 10);
        if (!value) { out.textContent = ''; return; }

        for (var i = 0; i < value.length; i++) {
            var d = parseInt(value[i], 10);
            if (isNaN(d) || d >= f) {
                out.textContent = '⚠ "' + value[i] + '" is not a valid digit in base ' + f;
                return;
            }
        }
        var result = parseInt(value, f).toString(t);
        out.textContent = value + '(' + f + ') = ' + result + '(' + t + ')';
    }

    num.addEventListener('input', convert);
    from.addEventListener('change', convert);
    to.addEventListener('change', convert);
    convert();
})();
