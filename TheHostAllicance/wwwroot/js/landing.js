window.registerScrollListener = function (dotNetRef) {
    let last = false;
    window.addEventListener('scroll', function () {
        var scrolled = window.scrollY > 50;
        if (scrolled !== last) {
            last = scrolled;
            dotNetRef.invokeMethodAsync('OnScroll', scrolled);
        }
    });
};
