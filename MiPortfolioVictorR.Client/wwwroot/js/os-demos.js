// Carrusel de demos: botones, y scroll nativo para táctil y rueda horizontal.
export function init(root) {
    const track = root?.querySelector('.os-demos__track');
    if (!track) return;

    const slides = [...track.children];
    const buttons = root.querySelectorAll('[data-step]');
    const offset = index => slides[index].offsetLeft - slides[0].offsetLeft;
    const nearest = () => slides.reduce((best, _, index) =>
        Math.abs(offset(index) - track.scrollLeft) < Math.abs(offset(best) - track.scrollLeft) ? index : best, 0);
    const goTo = (index, behavior) => track.scrollTo({ left: offset(index), behavior });

    let current = slides.length - 1; // Empieza en la demo más reciente.
    const update = () => buttons.forEach(button => {
        button.disabled = !slides[current + Number(button.dataset.step)];
    });

    buttons.forEach(button => button.addEventListener('click', () => {
        current += Number(button.dataset.step);
        update();
        goTo(current, matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth');
    }));

    // Al terminar de moverse, se actualizan los botones y se pausa el vídeo que ya no se ve.
    let settleTimer;
    track.addEventListener('scroll', () => {
        clearTimeout(settleTimer);
        settleTimer = setTimeout(() => {
            if (document.fullscreenElement) return;
            current = nearest();
            update();
            slides.forEach((slide, index) => { if (index !== current) slide.querySelector('video')?.pause(); });
        }, 120);
    }, { passive: true });

    // Si cambia el ancho (o se sale de pantalla completa), se mantiene la misma demo.
    let width = 0;
    new ResizeObserver(() => {
        if (track.clientWidth === width || document.fullscreenElement) return;
        width = track.clientWidth;
        goTo(current, 'instant');
    }).observe(track);
    update();
}
