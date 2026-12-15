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
    document.addEventListener('DOMContentLoaded', () => {
        document.querySelectorAll('table.js-grid').forEach(t => {
            if (!window.DataTable) return;
            new DataTable(t, { pageLength: 25, order: [], language: { search: '', searchPlaceholder: 'Filter…', emptyTable: t.dataset.empty || 'Nothing here yet.' } });
        });
        document.querySelectorAll('[data-confirm]').forEach(el => el.addEventListener('click', e => { if (!confirm(el.dataset.confirm)) e.preventDefault(); }));
        document.querySelectorAll('form:not(.no-spinner)').forEach(f => f.addEventListener('submit', () => { if (f.checkValidity()) document.getElementById('erpLoading')?.classList.add('show'); }));
        document.querySelectorAll('.erp-toast').forEach(t => setTimeout(() => t.classList.remove('show'), 6000));
    });
})();
