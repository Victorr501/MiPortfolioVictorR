// Controles del reproductor de vídeo. Los capítulos se leen de los elementos [data-chapter], ordenados por tiempo.
export function init(root) {
    const video = root?.querySelector('video');
    if (!video) return;

    const controls = root.querySelector('.video-player__controls');
    const range = root.querySelector('input[type="range"]');
    const tooltip = root.querySelector('.video-player__tooltip');
    const elapsed = root.querySelector('[data-elapsed]');
    const duration = root.querySelector('[data-duration]');
    const chapters = [...root.querySelectorAll('[data-chapter]')].map(label => ({ start: Number(label.dataset.chapter), label }));
    const more = root.querySelector('.video-player__more');
    const rates = root.querySelectorAll('[data-rate]');

    const format = seconds => {
        const total = Math.floor(seconds || 0);
        return `${Math.floor(total / 60)}:${String(total % 60).padStart(2, '0')}`;
    };
    const chapterIndex = () => chapters.findLastIndex(chapter => chapter.start <= video.currentTime + .05);

    const update = () => {
        const progress = video.duration ? video.currentTime / video.duration * 100 : 0;
        range.value = progress;
        range.style.setProperty('--progress', `${progress}%`);
        range.setAttribute('aria-valuetext', `${format(video.currentTime)} / ${format(video.duration)}`);
        elapsed.textContent = format(video.currentTime);
        duration.textContent = format(video.duration);
        const index = chapterIndex();
        chapters.forEach((chapter, i) => { chapter.label.hidden = i !== index; });
        root.dataset.state = video.ended ? 'ended' : video.paused ? 'paused' : 'playing';
    };
    ['loadedmetadata', 'timeupdate', 'seeking', 'play', 'pause', 'ended'].forEach(name => video.addEventListener(name, update));

    // Con el vídeo en marcha, los controles se ocultan si no hay actividad: tapan la última línea de la terminal.
    let idleTimer;
    const wake = () => {
        delete root.dataset.idle;
        clearTimeout(idleTimer);
        idleTimer = setTimeout(() => { if (!more.open) root.dataset.idle = ''; }, 2000);
    };
    ['pointermove', 'pointerdown', 'keydown', 'focusin'].forEach(name => root.addEventListener(name, wake));
    video.addEventListener('play', wake);
    video.addEventListener('volumechange', () => root.toggleAttribute('data-muted', video.muted));

    const toggle = () => video.paused ? video.play().catch(() => { }) : video.pause();
    const toggleFullscreen = () => {
        if (document.fullscreenElement) document.exitFullscreen();
        else if (root.requestFullscreen) root.requestFullscreen().catch(() => { });
        else video.webkitEnterFullscreen?.(); // iPhone
    };
    const actions = {
        toggle,
        fullscreen: toggleFullscreen,
        mute: () => { video.muted = !video.muted; },
        previous: () => {
            const index = chapterIndex();
            const start = chapters[index]?.start ?? 0;
            // Como en cualquier reproductor: primero al inicio del capítulo y, si ya está ahí, al anterior.
            video.currentTime = video.currentTime - start > 2 ? start : chapters[index - 1]?.start ?? 0;
        },
        next: () => { video.currentTime = chapters[chapterIndex() + 1]?.start ?? video.duration; }
    };
    root.querySelectorAll('[data-action]').forEach(button => button.addEventListener('click', () => actions[button.dataset.action]()));

    // En táctil, el primer toque con los controles ocultos solo los muestra.
    let wasIdle = false;
    root.addEventListener('pointerdown', event => {
        if (event.target === video) wasIdle = event.pointerType !== 'mouse' && getComputedStyle(controls).opacity === '0';
    }, { capture: true });
    video.addEventListener('click', () => { if (!wasIdle) toggle(); });
    video.addEventListener('dblclick', toggleFullscreen);

    range.addEventListener('input', () => {
        if (video.duration) video.currentTime = range.value / 100 * video.duration;
    });
    range.addEventListener('pointermove', event => {
        if (!video.duration) return;
        const box = range.getBoundingClientRect();
        const ratio = Math.min(1, Math.max(0, (event.clientX - box.left) / box.width));
        tooltip.textContent = format(ratio * video.duration);
        tooltip.style.left = `${ratio * 100}%`;
        tooltip.hidden = false;
    });
    ['pointerleave', 'pointercancel'].forEach(name => range.addEventListener(name, () => { tooltip.hidden = true; }));

    rates.forEach(button => button.addEventListener('click', () => {
        video.playbackRate = Number(button.dataset.rate);
        rates.forEach(other => other.setAttribute('aria-pressed', other === button));
        more.open = false;
        more.querySelector('summary').focus({ preventScroll: true });
    }));
    root.addEventListener('pointerdown', event => { if (!more.contains(event.target)) more.open = false; });
    more.addEventListener('keydown', event => { if (event.key === 'Escape') more.open = false; });

    root.addEventListener('fullscreenchange', () => root.toggleAttribute('data-fullscreen', document.fullscreenElement === root));

    update();
}
