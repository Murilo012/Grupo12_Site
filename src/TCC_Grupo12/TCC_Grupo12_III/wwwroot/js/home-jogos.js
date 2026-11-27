(() => {
    'use strict';
    // A capa é decorativa: somente hover/foco, sem clique ou reprodução automática.
    const preference = matchMedia('(prefers-reduced-motion: reduce)');
    function update() {
        let reduced = preference.matches;
        try { reduced ||= localStorage.getItem('ecocanta.gameMotion') === 'off'; } catch {}
        document.documentElement.dataset.previewReduced = String(reduced);
    }
    update();
    preference.addEventListener('change', update);
    window.addEventListener('storage', update);
})();
