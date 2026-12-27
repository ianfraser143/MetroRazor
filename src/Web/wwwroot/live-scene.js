window.liveScene = (() => {
    const state = new WeakMap();

    function resolveHost(host) {
        if (host && typeof host.querySelector === 'function') return host;
        if (typeof host === 'string') return document.querySelector(host);
        if (host && typeof host.id === 'string' && host.id) return document.getElementById(host.id);
        return document.querySelector('.live-scene-svg-frame');
    }

    function get(host) {
        host = resolveHost(host);
        if (!host) return null;
        let value = state.get(host);
        if (!value) {
            value = { scale: 1, x: 0, y: 0, dotNet: null, cleanup: [] };
            state.set(host, value);
        }
        return value;
    }

    function svg(host) {
        host = resolveHost(host);
        return host?.querySelector('svg');
    }

    function transform(host) {
        host = resolveHost(host);
        const value = get(host);
        if (!value) return;
        const root = svg(host);
        if (root) root.style.transform = `translate(${value.x}px, ${value.y}px) scale(${value.scale})`;
    }

    function attach(host, dotNet) {
        host = resolveHost(host);
        if (!host) return;
        dispose(host);
        const value = get(host);
        value.dotNet = dotNet;
        const root = svg(host);
        if (!root) return;
        root.removeAttribute('onload');
        root.setAttribute('role', 'img');
        root.setAttribute('aria-label', 'Interactive floor plan');
        root.style.transformOrigin = 'center center';
        root.style.cursor = 'grab';
        host.querySelectorAll('[id]').forEach(element => {
            if (!/^\d+-\d+/.test(element.id)) return;
            const click = () => value.dotNet?.invokeMethodAsync('SelectRoomFromSvg', element.id);
            element.addEventListener('click', click);
            element.setAttribute('tabindex', '0');
            element.setAttribute('role', 'button');
            element.addEventListener('keydown', event => {
                if (event.key === 'Enter' || event.key === ' ') { event.preventDefault(); click(); }
            });
            value.cleanup.push(() => element.removeEventListener('click', click));
        });
        let dragging = false, startX = 0, startY = 0;
        const down = event => { dragging = true; startX = event.clientX - value.x; startY = event.clientY - value.y; root.style.cursor = 'grabbing'; };
        const move = event => { if (!dragging) return; value.x = event.clientX - startX; value.y = event.clientY - startY; transform(host); };
        const up = () => { dragging = false; root.style.cursor = 'grab'; };
        const wheel = event => { event.preventDefault(); zoom(host, event.deltaY < 0 ? 1.1 : 0.9); };
        root.addEventListener('pointerdown', down); window.addEventListener('pointermove', move); window.addEventListener('pointerup', up); root.addEventListener('wheel', wheel, { passive: false });
        value.cleanup.push(() => root.removeEventListener('pointerdown', down), () => window.removeEventListener('pointermove', move), () => window.removeEventListener('pointerup', up), () => root.removeEventListener('wheel', wheel));
        transform(host);
    }

    function applyStates(host, rooms) {
        host = resolveHost(host);
        if (!host) return;
        const byId = new Map((rooms || []).map(room => [room.svgElementId, room]));
        host.querySelectorAll('[id]').forEach(element => {
            const room = byId.get(element.id);
            if (!room) return;
            element.style.fill = room.fillColor;
            element.style.fillOpacity = room.activeActivityCount > 0 ? '0.72' : '0.22';
            element.style.stroke = room.borderColor;
            element.style.strokeWidth = room.isSelected ? '2.5' : '0.8';
            element.style.strokeDasharray = room.isSelected ? 'none' : '';
            element.setAttribute('aria-label', `${element.id}; ${room.activeActivityCount} active activities`);
        });
    }

    function zoom(host, factor) {
        host = resolveHost(host);
        const value = get(host);
        if (!value) return;
        value.scale = Math.max(0.35, Math.min(6, value.scale * factor));
        transform(host);
    }

    function reset(host) {
        host = resolveHost(host);
        const value = get(host);
        if (!value) return;
        value.scale = 1; value.x = 0; value.y = 0; transform(host);
    }
    function fit(host) { reset(host); }
    function dispose(host) {
        host = resolveHost(host);
        if (!host) return;
        const value = state.get(host);
        if (!value) return;
        value.cleanup.splice(0).forEach(cleanup => cleanup()); state.delete(host);
    }

    return { attach, applyStates, zoom, reset, fit, dispose };
})();
