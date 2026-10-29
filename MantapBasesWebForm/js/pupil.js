// MantapBases – pupil pages script

// Mobile menu: open/close the sidebar
document.querySelectorAll('.menu-btn').forEach(function (btn) {
    btn.addEventListener('click', function () {
        document.getElementById('sidebar').classList.toggle('open');
    });
});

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
