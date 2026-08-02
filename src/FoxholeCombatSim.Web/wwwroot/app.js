window.foxholeLab = {
    loadSettings: () => localStorage.getItem('foxhole-combat-lab.web.settings'),
    saveSettings: json => localStorage.setItem('foxhole-combat-lab.web.settings', json),
    downloadText: (name, content, type) => {
        const blob = new Blob([content], { type: type || 'text/plain;charset=utf-8' });
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = name;
        document.body.appendChild(link);
        link.click();
        link.remove();
        URL.revokeObjectURL(url);
    },
    openUrl: url => window.open(url, '_blank', 'noopener,noreferrer'),
    bindBearingDial: (dialId, inputId) => {
        const dial = document.getElementById(dialId);
        const input = document.getElementById(inputId);
        if (!dial || !input || dial.dataset.bearingBound === 'true') return;

        dial.dataset.bearingBound = 'true';
        let dragging = false;
        let pendingFrame = 0;
        let pendingValue = Number(input.value) || 0;

        const commit = value => {
            const normalized = ((Math.round(value) % 360) + 360) % 360;
            input.value = String(normalized);
            dial.setAttribute('aria-valuenow', String(normalized));
            input.dispatchEvent(new Event('input', { bubbles: true }));
        };

        const scheduleFromPointer = event => {
            const rect = dial.getBoundingClientRect();
            const x = event.clientX - (rect.left + rect.width / 2);
            const y = event.clientY - (rect.top + rect.height / 2);
            pendingValue = Math.atan2(x, -y) * 180 / Math.PI;
            if (pendingValue < 0) pendingValue += 360;
            if (pendingFrame) return;
            pendingFrame = requestAnimationFrame(() => {
                pendingFrame = 0;
                commit(pendingValue);
            });
        };

        dial.addEventListener('pointerdown', event => {
            dragging = true;
            dial.setPointerCapture(event.pointerId);
            scheduleFromPointer(event);
            event.preventDefault();
        });
        dial.addEventListener('pointermove', event => {
            if (dragging) scheduleFromPointer(event);
        });
        const stopDragging = event => {
            if (!dragging) return;
            dragging = false;
            if (dial.hasPointerCapture(event.pointerId)) dial.releasePointerCapture(event.pointerId);
        };
        dial.addEventListener('pointerup', stopDragging);
        dial.addEventListener('pointercancel', stopDragging);
        dial.addEventListener('keydown', event => {
            const step = event.shiftKey ? 5 : 1;
            const current = Number(input.value) || 0;
            if (event.key === 'ArrowRight' || event.key === 'ArrowUp') commit(current + step);
            else if (event.key === 'ArrowLeft' || event.key === 'ArrowDown') commit(current - step);
            else if (event.key === 'Home') commit(0);
            else if (event.key === 'End') commit(359);
            else return;
            event.preventDefault();
        });
    }
};
