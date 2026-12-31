document.addEventListener('DOMContentLoaded', () => {
    // אישור לפני מחיקה (אדמין)
    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', e => {
            if (!confirm(form.dataset.confirm)) e.preventDefault();
        });
    });

    // סינון אוטומטי בקטלוג
    const catalog = document.getElementById('catalog');
    if (catalog) {
        catalog.querySelectorAll('input[type="radio"], input[type="checkbox"], input[type="range"], select')
            .forEach(c => c.addEventListener('change', () => catalog.submit()));

        const range = catalog.querySelector('input[type="range"]');
        range.addEventListener('input', () => {
            document.getElementById('priceValue').textContent = range.value;
        });
    }

    // מניעת לחיצה כפולה על התשלום
    document.querySelectorAll('form[data-once]').forEach(form => {
        const button = form.querySelector('button[type="submit"]');
        form.addEventListener('submit', e => {
            setTimeout(() => {
                if (e.defaultPrevented) return;   // הטופס לא עבר בדיקה
                button.disabled = true;
                button.textContent = 'Processing payment...';
            }, 0);
        });
    });

    document.querySelectorAll('select[data-auto-submit]').forEach(select => {
        select.addEventListener('change', () => select.form.submit());
    });

    // חלון אישור הסרת מוצר
    const removeModal = document.getElementById('removeModal');
    if (removeModal) {
        document.querySelectorAll('[data-remove]').forEach(button => {
            button.addEventListener('click', () => {
                removeModal.querySelector('input[name="id"]').value = button.dataset.remove;
                removeModal.showModal();
            });
        });
        removeModal.querySelector('[data-cancel]').addEventListener('click', () => removeModal.close());
    }

    // הוספת מלאי מכרטיס המוצר
    document.querySelectorAll('.stepper').forEach(stepper => {
        const card = stepper.closest('.admin-product');
        const input = stepper.querySelector('input');
        const addButton = stepper.querySelector('.stepper-add');
        const message = card.querySelector('.stock-message');

        stepper.querySelectorAll('[data-step]').forEach(button => {
            button.addEventListener('click', () => {
                const next = (Number(input.value) || 0) + Number(button.dataset.step);
                input.value = Math.min(Math.max(next, 1), 10000);
            });
        });

        addButton.addEventListener('click', async () => {
            const amount = input.value;
            addButton.disabled = true;
            message.classList.remove('error');
            try {
                const response = await fetch('/Admin/AddStock', {
                    method: 'POST',
                    headers: { RequestVerificationToken: document.querySelector('input[name="__RequestVerificationToken"]').value },
                    body: new URLSearchParams({ id: stepper.dataset.id, amount })
                });
                const data = await response.json();
                if (!response.ok) throw new Error(data.message);

                const pill = card.querySelector('.stock-pill');
                pill.textContent = `${data.stock} in stock`;
                pill.classList.remove('out');
                message.textContent = `+${amount} added`;
                input.value = 1;
            } catch (error) {
                message.textContent = error.message || 'Could not update the stock.';
                message.classList.add('error');
            }
            addButton.disabled = false;
        });
    });

    // פתיחת לוח השנה בלחיצה על שדה תאריך
    document.querySelectorAll('input[data-picker]').forEach(input => {
        input.addEventListener('click', () => input.showPicker());
    });

    // חלון העגלה
    const drawer = document.getElementById('cartDrawer');
    if (!drawer) return;

    const body = document.getElementById('cartBody');
    const scrim = document.getElementById('cartScrim');
    const token = drawer.querySelector('input[name="__RequestVerificationToken"]').value;

    function toggle(open) {
        drawer.classList.toggle('open', open);
        scrim.hidden = !open;
    }

    async function loadCart(url, data) {
        try {
            const options = data
                ? { method: 'POST', headers: { RequestVerificationToken: token }, body: new URLSearchParams(data) }
                : {};
            const response = await fetch(url, options);
            if (!response.ok && response.status !== 400) throw new Error();

            body.innerHTML = await response.text();
            const count = body.querySelector('[data-count]').dataset.count;
            document.getElementById('cartCount').textContent = count === '0' ? '' : count;
        } catch {
            alert('Could not update the cart. Please try again.');
        }
    }

    // מאזין אחד לכל הלחיצות, גם לכפתורים שנוספו אחרי הטעינה
    document.addEventListener('click', async e => {
        const add = e.target.closest('[data-add]');
        const qty = e.target.closest('[data-qty]');

        if (add) {
            await loadCart('/Cart/Add', { productId: add.dataset.add });
            toggle(true);
        } else if (qty) {
            loadCart('/Cart/Update', { productId: qty.dataset.product, quantity: qty.dataset.qty });
        } else if (e.target.closest('[data-open-cart]')) {
            await loadCart('/Cart/Drawer');
            toggle(true);
        } else if (e.target.closest('[data-close]')) {
            toggle(false);
        }
    });

    loadCart('/Cart/Drawer');   // כדי להציג את המונה
});