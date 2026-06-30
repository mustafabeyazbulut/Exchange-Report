document.addEventListener('DOMContentLoaded', function () {
    // Loading overlay
    var overlay = document.getElementById('loading-overlay');
    if (overlay) {
        document.querySelectorAll('a[data-loading="true"]').forEach(function (link) {
            link.addEventListener('click', function () { overlay.classList.remove('d-none'); });
        });
        document.querySelectorAll('form[data-loading="true"]').forEach(function (form) {
            form.addEventListener('submit', function () { overlay.classList.remove('d-none'); });
        });
    }

    // Chart.js global dark defaults
    if (typeof Chart !== 'undefined') {
        Chart.defaults.color             = 'rgba(226,234,246,.5)';
        Chart.defaults.borderColor       = 'rgba(255,255,255,.06)';
        Chart.defaults.font.family       = "'Inter', system-ui, sans-serif";
        Chart.defaults.font.size         = 12;
        Chart.defaults.plugins.legend.labels.boxWidth  = 12;
        Chart.defaults.plugins.legend.labels.padding   = 16;
        Chart.defaults.plugins.tooltip.backgroundColor = '#0f2040';
        Chart.defaults.plugins.tooltip.borderColor     = 'rgba(255,255,255,.1)';
        Chart.defaults.plugins.tooltip.borderWidth     = 1;
        Chart.defaults.plugins.tooltip.titleColor      = '#e2eaf6';
        Chart.defaults.plugins.tooltip.bodyColor       = 'rgba(226,234,246,.7)';
        Chart.defaults.plugins.tooltip.padding         = 10;
        Chart.defaults.plugins.tooltip.cornerRadius    = 6;
    }

    // Count-up animation
    function erCountUp(el) {
        var raw = el.getAttribute('data-countup');
        if (!raw) return;
        var isFloat  = raw.indexOf('.') !== -1;
        var decimals = isFloat ? (raw.split('.')[1] || '').length : 0;
        var target   = parseFloat(raw);
        var duration = 750;
        var start    = performance.now();
        function tick(now) {
            var t    = Math.min((now - start) / duration, 1);
            var ease = 1 - Math.pow(1 - t, 3);
            var cur  = target * ease;
            el.textContent = isFloat
                ? cur.toFixed(decimals)
                : Math.round(cur).toLocaleString('tr-TR');
            if (t < 1) requestAnimationFrame(tick);
        }
        requestAnimationFrame(tick);
    }

    var io = ('IntersectionObserver' in window)
        ? new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    erCountUp(entry.target);
                    io.unobserve(entry.target);
                }
            });
          }, { threshold: 0.1 })
        : null;

    document.querySelectorAll('[data-countup]').forEach(function (el) {
        if (io) io.observe(el); else erCountUp(el);
    });
});

function exportTableToCsv(tableId, filename) {
    var table = document.getElementById(tableId);
    if (!table) return;
    var rows = table.querySelectorAll('tr');
    var csv  = [];
    rows.forEach(function (row) {
        var cols    = row.querySelectorAll('td, th');
        var rowData = Array.from(cols).map(function (col) {
            return '"' + col.textContent.replace(/"/g, '""') + '"';
        });
        csv.push(rowData.join(','));
    });
    var blob = new Blob(['﻿' + csv.join('\n')], { type: 'text/csv;charset=utf-8;' });
    var url  = URL.createObjectURL(blob);
    var a    = document.createElement('a');
    a.href = url; a.download = filename + '.csv';
    document.body.appendChild(a); a.click();
    document.body.removeChild(a); URL.revokeObjectURL(url);
}
