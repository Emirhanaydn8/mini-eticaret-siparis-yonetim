const API = '/api';
const EMOJIS = { 'Laptop': '💻', 'Mouse': '🖱️', 'Klavye': '⌨️', 'Monitor': '🖥️', 'Kulaklık': '🎧' };

let currentUserId = 1;
let orderIds = [];

// ══════════════════ INIT ══════════════════
document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.nav-btn').forEach(btn =>
        btn.addEventListener('click', () => navigateTo(btn.dataset.page)));
    document.getElementById('user-selector').addEventListener('change', e => {
        currentUserId = parseInt(e.target.value);
        loadCart(); loadOrders();
    });
    document.getElementById('btn-create-order').addEventListener('click', createOrder);
    document.getElementById('modal-close').addEventListener('click', closeModal);
    document.getElementById('modal-overlay').addEventListener('click', e => {
        if (e.target === e.currentTarget) closeModal();
    });
    loadProducts();
    loadCart();
});

// ══════════════════ NAVIGATION ══════════════════
function navigateTo(page) {
    document.querySelectorAll('.page').forEach(p => p.classList.remove('active'));
    document.querySelectorAll('.nav-btn').forEach(b => b.classList.remove('active'));
    document.getElementById('page-' + page).classList.add('active');
    document.querySelector(`[data-page="${page}"]`).classList.add('active');
    if (page === 'cart') loadCart();
    if (page === 'orders') loadOrders();
}

// ══════════════════ TOAST ══════════════════
function showToast(msg, type = 'success') {
    const c = document.getElementById('toast-container');
    const t = document.createElement('div');
    t.className = 'toast ' + type;
    t.textContent = msg;
    c.appendChild(t);
    setTimeout(() => t.remove(), 3000);
}

// ══════════════════ PRODUCTS ══════════════════
async function loadProducts() {
    const grid = document.getElementById('products-grid');
    grid.innerHTML = '<p style="color:var(--text-secondary)">Yükleniyor...</p>';
    try {
        const res = await fetch(API + '/products');
        const products = await res.json();
        grid.innerHTML = products.map(p => `
            <div class="product-card">
                <span class="product-emoji">${EMOJIS[p.name] || '📦'}</span>
                <div class="product-name">${p.name}</div>
                <div class="product-price">₺${p.price.toFixed(2)}</div>
                <div class="product-stock ${p.stock < 5 ? 'low' : ''}">Stok: ${p.stock} adet</div>
                <div class="qty-row">
                    <label style="font-size:0.85rem;color:var(--text-secondary)">Adet:</label>
                    <input type="number" class="qty-input" id="qty-${p.id}" value="1" min="1" max="${p.stock}">
                </div>
                <button class="btn btn-primary" onclick="addToCart(${p.id})" ${p.stock === 0 ? 'disabled' : ''}>
                    ${p.stock === 0 ? 'Tükendi' : 'Sepete Ekle'}
                </button>
            </div>
        `).join('');
    } catch { grid.innerHTML = '<p style="color:var(--danger)">Ürünler yüklenemedi. API çalışıyor mu?</p>'; }
}

// ══════════════════ ADD TO CART ══════════════════
async function addToCart(productId) {
    const qty = parseInt(document.getElementById('qty-' + productId).value) || 1;
    try {
        const res = await fetch(API + '/cart/add', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ userId: currentUserId, productId, quantity: qty })
        });
        const data = await res.json();
        if (res.ok) { showToast(data.message || 'Sepete eklendi!'); loadCart(); }
        else showToast(data.message || 'Hata oluştu', 'error');
    } catch { showToast('Bağlantı hatası', 'error'); }
}

// ══════════════════ CART ══════════════════
async function loadCart() {
    try {
        const res = await fetch(API + '/cart/' + currentUserId);
        const items = await res.json();
        const badge = document.getElementById('cart-badge');
        badge.textContent = items.length;

        const container = document.getElementById('cart-items');
        const summary = document.getElementById('cart-summary');
        const empty = document.getElementById('cart-empty');

        if (items.length === 0) {
            container.innerHTML = ''; summary.style.display = 'none'; empty.style.display = 'block';
            document.getElementById('btn-create-order').disabled = true;
            return;
        }
        empty.style.display = 'none'; summary.style.display = '';

        let total = 0;
        container.innerHTML = items.map(ci => {
            const sub = (ci.productPrice || 0) * ci.quantity;
            total += sub;
            return `<div class="cart-item">
                <span class="cart-item-emoji">${EMOJIS[ci.productName] || '📦'}</span>
                <div class="cart-item-info">
                    <div class="cart-item-name">${ci.productName || 'Ürün #' + ci.productId}</div>
                    <div class="cart-item-detail">${ci.quantity} adet × ₺${(ci.productPrice || 0).toFixed(2)}</div>
                </div>
                <div class="cart-item-price">₺${sub.toFixed(2)}</div>
            </div>`;
        }).join('');

        document.getElementById('summary-count').textContent = items.length;
        document.getElementById('summary-total').textContent = '₺' + total.toFixed(2);
        document.getElementById('btn-create-order').disabled = false;
    } catch { /* silent */ }
}

// ══════════════════ CREATE ORDER ══════════════════
async function createOrder() {
    const btn = document.getElementById('btn-create-order');
    btn.disabled = true;
    btn.innerHTML = '<span class="spinner"></span> İşleniyor...';
    try {
        const res = await fetch(API + '/orders', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ userId: currentUserId })
        });
        const data = await res.json();
        if (res.ok) {
            showToast('🎉 ' + (data.message || 'Sipariş oluşturuldu!'));
            if (data.order) orderIds.push(data.order.id);
            loadCart(); loadProducts();
            setTimeout(() => navigateTo('orders'), 800);
        } else {
            showToast(data.message || 'Sipariş hatası', 'error');
        }
    } catch { showToast('Bağlantı hatası', 'error'); }
    btn.innerHTML = 'Sipariş Ver'; btn.disabled = false;
}

// ══════════════════ ORDERS ══════════════════
async function loadOrders() {
    const list = document.getElementById('orders-list');
    const empty = document.getElementById('orders-empty');
    if (orderIds.length === 0) { list.innerHTML = ''; empty.style.display = 'block'; return; }
    empty.style.display = 'none';
    let html = '';
    for (const id of orderIds) {
        try {
            const res = await fetch(API + '/orders/' + id);
            if (!res.ok) continue;
            const o = await res.json();
            html += `<div class="order-card" onclick="showOrderDetail(${o.id})">
                <div>
                    <div class="order-id">Sipariş #${o.id}</div>
                    <div style="font-weight:600;margin-top:4px">${(o.items || o.Items || []).length} ürün</div>
                </div>
                <span class="order-status success">${o.status || o.Status}</span>
                <div class="order-total">₺${(o.totalPrice || o.TotalPrice || 0).toFixed(2)}</div>
            </div>`;
        } catch { /* skip */ }
    }
    list.innerHTML = html || '';
    if (!html) empty.style.display = 'block';
}

async function showOrderDetail(id) {
    try {
        const res = await fetch(API + '/orders/' + id);
        const o = await res.json();
        const items = o.items || o.Items || [];
        document.getElementById('modal-body').innerHTML = `
            <p><strong>Sipariş No:</strong> #${o.id}</p>
            <p><strong>Durum:</strong> <span class="order-status success">${o.status || o.Status}</span></p>
            <p style="margin-bottom:16px"><strong>Toplam:</strong> ₺${(o.totalPrice || o.TotalPrice || 0).toFixed(2)}</p>
            <table>
                <thead><tr><th>Ürün</th><th>Adet</th><th>Birim Fiyat</th><th>Tutar</th></tr></thead>
                <tbody>${items.map(i => `<tr>
                    <td>${i.productName || i.ProductName || 'Ürün #' + (i.productId || i.ProductId)}</td>
                    <td>${i.quantity || i.Quantity}</td>
                    <td>₺${(i.unitPrice || i.UnitPrice || 0).toFixed(2)}</td>
                    <td>₺${((i.unitPrice || i.UnitPrice || 0) * (i.quantity || i.Quantity)).toFixed(2)}</td>
                </tr>`).join('')}</tbody>
            </table>`;
        document.getElementById('modal-overlay').classList.add('active');
    } catch { showToast('Sipariş detayı yüklenemedi', 'error'); }
}

function closeModal() { document.getElementById('modal-overlay').classList.remove('active'); }
