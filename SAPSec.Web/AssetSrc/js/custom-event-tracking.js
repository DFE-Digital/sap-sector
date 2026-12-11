(function () {
    document.addEventListener('click', function (event) {
        const link = event.target.closest('a');
        if (!link) return;

        const data = {
            EventType: 'linkClick',
            LinkUrl: link.href,
            LinkText: link.innerText.trim()
        };

        sendCustomEvent(data);
    });

    const lastState = new WeakMap();
    document.querySelectorAll('details').forEach(function (d) { lastState.set(d, d.open); });

    // 'toggle' fires for every expand/collapse, including mouse and keyboard (Enter/Space).
    document.addEventListener('toggle', function (event) {
        const details = event.target instanceof Element ? event.target.closest('details') : null;
        if (!details) return;

        if (lastState.get(details) === details.open) return;
        lastState.set(details, details.open);

        const summary = details.querySelector('summary');

        sendCustomEvent({
            EventType: 'detailsClick',
            DetailsSectionName: getSectionName(details),
            DetailsSectionLabel: summary?.textContent?.trim() ?? '',
            DetailsInteractionType: details.open ? 'open' : 'close'
        });
    }, true);

    function getSectionName(details) {
        const section = details.closest('section[aria-labelledby]');
        const labelled = section ? document.getElementById(section.getAttribute('aria-labelledby')) : null;
        if (labelled) return labelled.textContent.trim();

        let node = details;
        while (node && node !== document.body) {
            let sibling = node.previousElementSibling;
            while (sibling) {
                if (sibling.matches('h2')) return sibling.textContent.trim();
                const nested = sibling.querySelectorAll('h2');
                if (nested.length) return nested[nested.length - 1].textContent.trim();
                sibling = sibling.previousElementSibling;
            }
            node = node.parentElement;
        }
        return '';
    }

    function sendCustomEvent(data) {
        fetch('/custom-event-tracking', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        })
        .then(response => {
            if (!response.ok) {
                throw new Error("Request failed with status " + response.status);
            }
        })
        .catch(function (error) { console.warn('Custom event tracking failed', error); });
    }

})();
