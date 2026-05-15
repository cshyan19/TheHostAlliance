// Pure JS scroll handler — no Blazor roundtrip
// Toggles a CSS class on body when scrolled past 50px
window.registerScrollListener = function () {
    if (window.__landingScrollRegistered) return;
    window.__landingScrollRegistered = true;

    let ticking = false;
    let lastScrolled = false;

    function onScroll() {
        if (!ticking) {
            window.requestAnimationFrame(function () {
                const scrolled = window.scrollY > 50;
                if (scrolled !== lastScrolled) {
                    lastScrolled = scrolled;
                    document.body.classList.toggle('is-scrolled', scrolled);
                }
                ticking = false;
            });
            ticking = true;
        }
    }

    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll(); // initial check
};
