// Desplazamiento de la hoja de ruta: botones y arrastre con el ratón.
// El táctil, la rueda horizontal y el teclado usan el scroll nativo.
export function init(root) {
    const track = root?.querySelector('.os-roadmap__track');
    if (!track) return;

    const stops = track.querySelectorAll('.os-stop');
    const buttons = root.querySelectorAll('[data-step]');
    const smooth = () => matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth';
    const stepWidth = () => stops.length > 1 ? stops[1].offsetLeft - stops[0].offsetLeft : track.clientWidth;

    const updateButtons = () => {
        const max = track.scrollWidth - track.clientWidth;
        buttons.forEach(button => {
            button.disabled = button.dataset.step === '-1' ? track.scrollLeft <= 2 : track.scrollLeft >= max - 2;
        });
    };

    buttons.forEach(button => button.addEventListener('click', () =>
        track.scrollBy({ left: Number(button.dataset.step) * stepWidth(), behavior: smooth() })));
    track.addEventListener('scroll', updateButtons, { passive: true });
    new ResizeObserver(updateButtons).observe(track);

    let startX = null;
    let startLeft = 0;
    track.addEventListener('pointerdown', event => {
        if (event.pointerType !== 'mouse' || event.button !== 0) return;
        // Un clic en la barra de scroll no es un arrastre.
        if (event.offsetY > track.clientHeight && event.target === track) return;
        startX = event.clientX;
        startLeft = track.scrollLeft;
        track.setPointerCapture(event.pointerId);
        track.classList.add('os-roadmap__track--dragging');
    });
    track.addEventListener('pointermove', event => {
        if (startX !== null) track.scrollLeft = startLeft + startX - event.clientX;
    });
    const endDrag = event => {
        if (startX === null) return;
        const moved = startX - event.clientX;
        startX = null;
        // Avanza al punto más cercano en la dirección del arrastre.
        const width = stepWidth();
        const position = track.scrollLeft / width;
        const index = Math.abs(moved) < 40 ? Math.round(position) : moved > 0 ? Math.ceil(position) : Math.floor(position);
        track.scrollTo({ left: index * width, behavior: smooth() });
        const release = () => track.classList.remove('os-roadmap__track--dragging');
        setTimeout(release, 500);
    };
    track.addEventListener('pointerup', endDrag);
    track.addEventListener('pointercancel', endDrag);

    // Empieza en la última versión completada.
    const current = track.querySelector('[data-current]');
    if (current) track.scrollLeft = current.offsetLeft - stops[0].offsetLeft;
    updateButtons();
}
