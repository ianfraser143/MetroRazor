window.sceneExplorer = (() => {
    const states = new WeakMap();

    function get(host) {
        let state = states.get(host);
        if (!state) {
            state = { scale: 1, x: 0, y: 0, dotNet: null, cleanup: [] };
            states.set(host, state);
        }
        return state;
    }

    function getSvg(host) { return host?.querySelector('svg'); }

    function getFloorNodes(host) {
        return host?.querySelectorAll('a[href^="#floor-"], [data-floor-number]') || [];
    }

    function getFloorNumber(node) {
        const href = node.getAttribute('href') || node.getAttributeNS('http://www.w3.org/1999/xlink', 'href') || '';
        const match = /^#floor-(\d+)$/i.exec(href);
        return match ? Number(match[1]) : Number(node.getAttribute('data-floor-number'));
    }

    function applyTransform(host) {
        const state = get(host);
        const root = getSvg(host);
        if (root) root.style.transform = `translate(${state.x}px, ${state.y}px) scale(${state.scale})`;
    }

    function statusColor(floor) {
        if (floor.color) return floor.color;
        switch ((floor.status || '').toLowerCase()) {
            case 'active': case 'in progress': case 'open': return '#2e7d32';
            case 'pending': case 'waiting': return '#b28704';
            case 'resolved': case 'completed': return '#757575';
            case 'closed': case 'archived': return '#212121';
            default: return '#546e7a';
        }
    }

    function lightenColor(color, amount = 0.45) {
        const match = /^#([0-9a-f]{6})$/i.exec(color || '');
        if (!match) return color;
        const value = Number.parseInt(match[1], 16);
        const red = (value >> 16) & 255;
        const green = (value >> 8) & 255;
        const blue = value & 255;
        const blend = channel => Math.round(channel + (255 - channel) * amount);
        return `rgb(${blend(red)}, ${blend(green)}, ${blend(blue)})`;
    }

    function updateStates(host, floors, selectedFloorNumber) {
        if (!host) return;
        const byNumber = new Map((floors || []).map(floor => [Number(floor.floorNumber), floor]));
        getFloorNodes(host).forEach(node => {
            const number = getFloorNumber(node);
            if (!Number.isInteger(number)) return;
            const floor = byNumber.get(number);
            const shapes = node.querySelectorAll('rect, polygon, path');
            if (!floor || !shapes.length) return;
            const isActive = floor.activeActivityCount > 0 || floor.activeIncidentCount > 0;
            const isSelected = number === selectedFloorNumber;
            const color = statusColor(floor);
            const fillColor = lightenColor(color);
            shapes.forEach(shape => {
                shape.style.fill = fillColor;
                shape.style.fillOpacity = isActive ? '0.42' : '0.06';
                shape.style.stroke = isSelected ? '#111827' : color;
                shape.style.strokeWidth = isSelected ? '3' : isActive ? '2' : '1.25';
                shape.style.strokeDasharray = isSelected ? '4 2' : isActive ? '2 1' : '';
            });
            node.style.cursor = 'pointer';
            node.style.filter = isActive ? `drop-shadow(0 0 3px ${color})` : '';
            node.setAttribute('data-active', isActive ? 'true' : 'false');
        });
    }

    function attach(host, dotNet, floors, address, selectedFloorNumber) {
        if (!host) return;
        dispose(host);
        const state = get(host);
        state.dotNet = dotNet;
        const root = getSvg(host);
        if (!root) return;
        root.setAttribute('role', 'img');
        root.setAttribute('aria-label', `Interactive building floor diagram for ${address || 'selected building'}`);
        root.style.transformOrigin = 'center center';
        root.style.cursor = 'grab';
        const byNumber = new Map((floors || []).map(floor => [Number(floor.floorNumber), floor]));

        getFloorNodes(host).forEach(node => {
            const number = getFloorNumber(node);
            if (!Number.isInteger(number)) return;
            const floor = byNumber.get(number);
            if (!floor) {
                node.setAttribute('aria-disabled', 'true');
                node.removeAttribute('href');
                return;
            }

            node.setAttribute('href', `#floor-${number}`);
            node.setAttribute('role', 'button');
            node.setAttribute('tabindex', '0');
            const summary = `Floor ${number}; ${floor.activeActivityCount} active activities; ${floor.activeIncidentCount} active incidents; status ${floor.status || 'No activity'}`;
            node.setAttribute('aria-label', `${summary}. Building ${address || ''}`);
            node.setAttribute('title', summary);
            const select = event => {
                event.preventDefault();
                event.stopPropagation();
                state.dotNet?.invokeMethodAsync('SelectFloorFromSvg', number);
            };
            const keydown = event => {
                if (event.key === 'Enter' || event.key === ' ') select(event);
            };
            node.addEventListener('click', select);
            node.addEventListener('keydown', keydown);
            state.cleanup.push(() => node.removeEventListener('click', select), () => node.removeEventListener('keydown', keydown));
        });

        let dragging = false;
        let startX = 0;
        let startY = 0;
        const down = event => {
            if (event.target.closest('[data-floor-number][role="button"], a[role="button"]')) return;
            dragging = true;
            startX = event.clientX - state.x;
            startY = event.clientY - state.y;
            root.style.cursor = 'grabbing';
            root.setPointerCapture?.(event.pointerId);
        };
        const move = event => {
            if (!dragging) return;
            state.x = event.clientX - startX;
            state.y = event.clientY - startY;
            applyTransform(host);
        };
        const up = () => { dragging = false; root.style.cursor = 'grab'; };
        const wheel = event => {
            event.preventDefault();
            zoom(host, event.deltaY < 0 ? 1.1 : 0.9);
        };
        root.addEventListener('pointerdown', down);
        root.addEventListener('pointermove', move);
        root.addEventListener('pointerup', up);
        root.addEventListener('pointercancel', up);
        root.addEventListener('wheel', wheel, { passive: false });
        state.cleanup.push(
            () => root.removeEventListener('pointerdown', down),
            () => root.removeEventListener('pointermove', move),
            () => root.removeEventListener('pointerup', up),
            () => root.removeEventListener('pointercancel', up),
            () => root.removeEventListener('wheel', wheel));
        updateStates(host, floors, selectedFloorNumber);
        applyTransform(host);
    }

    function zoom(host, factor) {
        const state = get(host);
        state.scale = Math.max(0.5, Math.min(5, state.scale * factor));
        applyTransform(host);
    }

    function pan(host, x, y) {
        const state = get(host);
        state.x += x;
        state.y += y;
        applyTransform(host);
    }

    function reset(host) {
        const state = get(host);
        state.scale = 1;
        state.x = 0;
        state.y = 0;
        applyTransform(host);
    }

    function fit(host) {
        reset(host);
        const root = getSvg(host);
        const viewBox = root?.viewBox?.baseVal;
        if (!root || !viewBox?.width || !viewBox?.height) return;
        const bounds = host.getBoundingClientRect();
        const scale = Math.min((bounds.width - 48) / viewBox.width, (bounds.height - 48) / viewBox.height, 1.5);
        const state = get(host);
        state.scale = Math.max(0.5, scale);
        applyTransform(host);
    }

    function dispose(host) {
        const state = states.get(host);
        if (!state) return;
        state.cleanup.splice(0).forEach(cleanup => cleanup());
        states.delete(host);
    }

    return { attach, updateStates, zoom, pan, reset, fit, dispose };
})();
