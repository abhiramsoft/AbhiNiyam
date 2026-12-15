// Shared behaviour: data grids, confirmations, loading indicator, AJAX helper with anti-forgery token.
(function () {
    const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value;
    window.erp = {
        post: (url, data) => fetch(url, { method: 'POST', headers: { 'RequestVerificationToken': token(), 'Content-Type': 'application/x-www-form-urlencoded' }, body: new URLSearchParams(data || {}) })
            .then(async r => { const body = await r.json().catch(() => ({})); if (!r.ok || body.ok === false) throw new Error(body.error || 'Something went wrong.'); return body; }),
        toast: (msg, kind) => {
            const el = document.createElement('div');
            el.className = `alert alert-${kind || 'success'} erp-toast position-fixed bottom-0 end-0 m-4 shadow`; el.style.zIndex = 3000; el.textContent = msg;
            document.body.appendChild(el); setTimeout(() => el.remove(), 3500);
        },
        money: (v) => Number(v || 0).toLocaleString('en-IN', { maximumFractionDigits: 0 }),
    };
    if (window.Chart) {
        Chart.defaults.font.family = "'Inter', system-ui, sans-serif"; Chart.defaults.font.size = 12;
        Chart.defaults.color = '#64748b'; Chart.defaults.borderColor = '#eef0f3';
        Chart.defaults.plugins.legend.labels.boxWidth = 10; Chart.defaults.plugins.legend.labels.boxHeight = 10;
    }
    document.addEventListener('keydown', e => {
        if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') { const s = document.getElementById('erpSearch'); if (s) { e.preventDefault(); s.focus(); s.select(); } }
    });
    document.addEventListener('DOMContentLoaded', () => {
        const bar = document.querySelector('.erp-topbar');
        if (bar) { const f = () => bar.classList.toggle('scrolled', window.scrollY > 8); f(); window.addEventListener('scroll', f, { passive: true }); }
        // Stepper forms: <div class="stepper" data-stepper> with .steps li and .step-pane, buttons [data-step-next]/[data-step-back].
        document.querySelectorAll('[data-stepper]').forEach(st => {
            const panes = [...st.querySelectorAll('.step-pane')], items = [...st.querySelectorAll('.steps li')];
            const counter = st.querySelector('[data-step-counter]'), next = st.querySelector('[data-step-next]'), back = st.querySelector('[data-step-back]'), submit = st.querySelector('[data-step-submit]');
            let i = Math.max(0, panes.findIndex(p => p.querySelector('.input-validation-error, .is-invalid')));
            const valid = p => [...p.querySelectorAll('input,select,textarea')].every(x => x.checkValidity() || (x.reportValidity(), false));
            const show = n => {
                i = n; panes.forEach((p, k) => p.classList.toggle('on', k === i));
                items.forEach((li, k) => { li.classList.toggle('on', k === i); li.classList.toggle('done', k < i); });
                if (counter) counter.textContent = String(i + 1).padStart(2, '0') + ' / ' + String(panes.length).padStart(2, '0');
                if (back) back.disabled = i === 0;
                if (next) next.classList.toggle('d-none', i === panes.length - 1);
                if (submit) submit.classList.toggle('d-none', i !== panes.length - 1);
                panes[i].querySelector('input:not([type=hidden]),select,textarea')?.focus({ preventScroll: true });
            };
            next?.addEventListener('click', () => { if (valid(panes[i])) show(Math.min(i + 1, panes.length - 1)); });
            back?.addEventListener('click', () => show(Math.max(i - 1, 0)));
            items.forEach((li, k) => li.addEventListener('click', () => { if (k < i || panes.slice(i, k).every(valid)) show(k); }));
            st.querySelector('form')?.addEventListener('submit', ev => { if (i !== panes.length - 1) { ev.preventDefault(); next?.click(); } });
            show(i);
        });
        document.getElementById('navMinToggle')?.addEventListener('click', e => { e.preventDefault();
            const min = document.body.classList.toggle('nav-min');
            localStorage.setItem('erp-nav-min', min ? '1' : '0');
        });
        document.querySelectorAll('table.js-grid').forEach(t => {
            if (!window.DataTable) return;
            new DataTable(t, { pageLength: 25, order: [], language: { search: '', searchPlaceholder: 'Filter…', emptyTable: t.dataset.empty || 'Nothing here yet.' } });
        });
        document.querySelectorAll('[data-confirm]').forEach(el => el.addEventListener('click', e => { if (!confirm(el.dataset.confirm)) e.preventDefault(); }));
        document.querySelectorAll('form:not(.no-spinner)').forEach(f => f.addEventListener('submit', () => { if (f.checkValidity()) document.getElementById('erpLoading')?.classList.add('show'); }));
        document.querySelectorAll('.erp-toast').forEach(t => setTimeout(() => t.classList.remove('show'), 6000));
    });
})();
