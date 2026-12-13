// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Dark mode prekidač
(function () {
    const dugme = document.getElementById('dugmeTema');
    const html = document.documentElement;

    function primeniTemu(tamna) {
        if (tamna) {
            html.setAttribute('data-tema', 'tamna');
            html.setAttribute('data-bs-theme', 'dark');
        } else {
            html.removeAttribute('data-tema');
            html.setAttribute('data-bs-theme', 'light');
        }
        if (dugme) dugme.textContent = tamna ? 'Light mode' : 'Dark mode';
    }

    //učitaj sačuvnu temu pri otvaranju stranice
    primeniTemu(localStorage.getItem('tema') === 'tamna');

    if (dugme) {
        dugme.addEventListener('click', function () {
            const postajeTamna = html.getAttribute('data-tema') !== 'tamna';
            localStorage.setItem('tema', postajeTamna ? 'tamna' : 'svetla');
            primeniTemu(postajeTamna);
        });
    }
})();
//vrsta tabele sa data-href vodi na tu adresu kad se klikne bilo gde u vrsti
// Linkovi, dugmad i forme unutar vrste rade svoje plati dugme
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('tr[data-href]').forEach(function (vrsta) {
        vrsta.style.cursor = 'pointer';
        vrsta.addEventListener('click', function (e) {
            if (e.target.closest('a, button, form, input, select, label')) return;
            window.location.href = vrsta.dataset.href;
        });
    });
});

// Forme sa data-poruka traze potvrdu u modalnom prozoru pre slanja.
// Opciono: data-naslov (naslov), data-dugme (tekst dugmeta), data-stil (npr. btn-danger)
document.addEventListener('DOMContentLoaded', function () {
    const modalEl = document.getElementById('potvrdaModal');
    if (!modalEl) return;

    const modal = new bootstrap.Modal(modalEl);
    const naslov = document.getElementById('potvrdaNaslov');
    const tekst = document.getElementById('potvrdaTekst');
    const dugme = document.getElementById('potvrdaDugme');
    let formaNaCekanju = null;

    document.addEventListener('submit', function (e) {
        const forma = e.target;
        if (!forma.dataset || !forma.dataset.poruka) return;
        if (forma.dataset.potvrdjeno === 'da') return;   //vec potvrdjeno,pusti slanje

        e.preventDefault();
        formaNaCekanju = forma;

        // textContent (ne innerHTML)  tekst iz baze ostaje obican tekst
        naslov.textContent = forma.dataset.naslov || 'Potvrda';
        tekst.textContent = forma.dataset.poruka;
        dugme.textContent = forma.dataset.dugme || 'Potvrdi';
        dugme.className = 'btn ' + (forma.dataset.stil || 'btn-success');
        modal.show();
    });

    dugme.addEventListener('click', function () {
        if (!formaNaCekanju) return;
        const forma = formaNaCekanju;
        formaNaCekanju = null;

        forma.dataset.potvrdjeno = 'da';
        modal.hide();
        forma.requestSubmit();
        // sprecava dupli klik na dugme posle potvrde
        forma.querySelectorAll('button[type="submit"]').forEach(function (b) { b.disabled = true; });
    });

    modalEl.addEventListener('shown.bs.modal', function () { dugme.focus(); });
    modalEl.addEventListener('hidden.bs.modal', function () { formaNaCekanju = null; });
});