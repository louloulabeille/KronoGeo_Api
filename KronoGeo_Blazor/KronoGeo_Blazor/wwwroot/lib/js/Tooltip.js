// -- affichage des tooltips de boostrap // -- mis en place par claude sur le body
// -- intéger au body pour la prise en charge du Z-index au niveau de card photo sinon elle se
// -- trouve derrière la card
window.initTooltips = () => {
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        bootstrap.Tooltip.getOrCreateInstance(el, { container: 'body' });
    });
};
// -- suppression des tooltips de boostrap claude
/*window.disposeTooltips = () => {
    document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        const instance = bootstrap.Tooltip.getInstance(el);
        if (instance) instance.dispose();
    });
};*/
window.disposeTooltips = (selector) => {
    const root = selector ? document.querySelector(selector) : document;
    if (!root) return Promise.resolve();

    const attente = [];
    root.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        const instance = bootstrap.Tooltip.getInstance(el);
        if (!instance) return;

        attente.push(new Promise(resolve => {
            try { instance.hide(); } catch (e) { /* ignoré */ }
            // on laisse la transition de fermeture se terminer avant de détruire
            setTimeout(() => {
                try { instance.dispose(); } catch (e) { /* ignoré */ }
                resolve();
            }, 250);
        }));
    });

    return Promise.all(attente);
};

// -- fermeture du menu de navigation sur mobile
function toggleNavMenu() {
    const toggler = document.querySelector('.navbar-toggler');
    if (toggler instanceof HTMLElement) {
        toggler.click();
    }
}