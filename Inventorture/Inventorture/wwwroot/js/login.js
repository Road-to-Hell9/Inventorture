(function () {
    const btn = document.querySelector('.login-button');
    const form = document.getElementById('loginForm');
    const pw = document.getElementById('password');
    let user = null;

    function render() {
        btn.textContent = user ? 'Logout (' + user + ')' : 'Login';
    }

    fetch('/api/auth/me', { credentials: 'same-origin' })
        .then(r => r.ok ? r.json() : null)
        .then(d => { user = d ? d.username : null; render(); });

    document.addEventListener('click', async e => {
        if (user && e.target.closest('.login-button')) {
            e.stopPropagation();
            await fetch('/api/auth/logout', { method: 'POST', credentials: 'same-origin' });
            user = null; render();
        }
    }, true);

    form.addEventListener('submit', async e => {
        e.preventDefault();
        pw.setCustomValidity('');
        const res = await fetch('/api/auth/login', {
            method: 'POST',
            credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                username: document.getElementById('username').value,
                password: pw.value
            })
        });
        if (res.ok) {
            user = (await res.json()).username;
            pw.value = '';
            render();
            closeLogin();
        } else {
            pw.setCustomValidity('Wrong username or password');
            pw.reportValidity();
            pw.addEventListener('input', () => pw.setCustomValidity(''), { once: true });
        }
    });
})();