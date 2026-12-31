document.addEventListener('DOMContentLoaded', () => {
    const drawer = document.getElementById('aiDrawer');
    if (!drawer) return;

    const openButton = document.getElementById('aiOpen');
    const scrim = document.getElementById('aiScrim');
    const chat = drawer.querySelector('.ai-chat');
    const form = drawer.querySelector('.chat-input');
    const input = form.querySelector('input');
    const token = drawer.querySelector('input[name="__RequestVerificationToken"]').value;
    let busy = false;

    function toggle(open) {
        drawer.classList.toggle('open', open);
        scrim.hidden = !open;
        openButton.hidden = open;
    }

    // textContent ולא innerHTML: טקסט מה-AI לא ירוץ כקוד
    function create(tag, className, text) {
        const element = document.createElement(tag);
        element.dir = 'auto';   // הכיוון נקבע לפי שפת הטקסט
        if (className) element.className = className;
        if (text !== undefined) element.textContent = text;
        return element;
    }

    function show(element) {
        chat.appendChild(element);
        chat.scrollTop = chat.scrollHeight;
        return element;
    }

    function showAnswer(data) {
        const box = create('div', 'message');
        box.appendChild(create('p', '', data.message));

        data.products.forEach(p => {
            const link = create('a', 'ai-product');
            link.href = p.url;
            const image = create('img');
            image.src = p.image;
            image.alt = '';
            const info = create('div');
            info.append(
                create('strong', '', p.name),
                create('span', '', `${p.price} · ${p.stock > 0 ? p.stock + ' in stock' : 'Out of stock'}`),
                create('small', '', p.reason));
            link.append(image, info);
            box.appendChild(link);
        });

        if (data.comparison) {
            const table = create('table', 'compare');
            const addRow = cells => {
                const row = table.insertRow();
                cells.forEach(text => row.insertCell().textContent = text);
            };
            addRow(['', ...data.comparison.names]);
            data.comparison.rows.forEach(r => addRow([r.label, r.first, r.second]));
            box.appendChild(table);
        }
        show(box);
    }

    async function ask(question) {
        if (busy) return;
        busy = true;
        const typing = show(create('div', 'message', 'Thinking...'));
        try {
            const response = await fetch('/Ai/Ask', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', RequestVerificationToken: token },
                body: JSON.stringify({ message: question })
            });
            const data = await response.json();
            if (!response.ok) throw new Error(data.message);
            showAnswer(data);
        } catch (error) {
            const box = create('div', 'message error-message', error.message || 'Something went wrong.');
            const retry = create('button', '', 'Try again');
            retry.type = 'button';
            retry.addEventListener('click', () => { box.remove(); ask(question); });
            box.appendChild(retry);
            show(box);
        }
        typing.remove();
        busy = false;
    }

    function send(question) {
        if (busy || !question.trim()) return;
        show(create('div', 'message user', question));
        input.value = '';
        ask(question);
    }

    openButton.addEventListener('click', () => { toggle(true); input.focus(); });
    scrim.addEventListener('click', () => toggle(false));
    drawer.querySelector('[data-ai-close]').addEventListener('click', () => toggle(false));
    form.addEventListener('submit', e => { e.preventDefault(); send(input.value); });
    drawer.querySelectorAll('[data-ask]').forEach(b => b.addEventListener('click', () => send(b.dataset.ask)));
    drawer.querySelector('[data-fill]').addEventListener('click', e => {
        input.value = e.target.dataset.fill;
        input.focus();
    });
});