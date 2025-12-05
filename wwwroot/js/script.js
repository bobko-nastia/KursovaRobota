const API_URL = '/api';

async function loadProducts() {
    const response = await fetch(`${API_URL}/products`);
    const products = await response.json();
    const list = document.getElementById('productsList');
    list.innerHTML = products.map(p => `
        <div class="card">
            <h3>${p.name}</h3>
            <p>Price: $${p.price}</p>
            <p>Size: ${p.size}</p>
            <p>Color: ${p.color}</p>
            <p>ID: ${p.id}</p>
            <button onclick="editProduct(${p.id})">Edit</button>
            <button onclick="deleteProduct(${p.id})">Delete</button>
        </div>
    `).join('');
}

async function createProduct(e) {
    e.preventDefault();
    const product = {
        name: document.getElementById('productName').value,
        price: parseFloat(document.getElementById('productPrice').value),
        size: document.getElementById('productSize').value,
        color: document.getElementById('productColor').value
    };

    const response = await fetch(`${API_URL}/products`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(product)
    });

    if (response.ok) {
        document.getElementById('createProductForm').reset();
        loadProducts();
    } else {
        alert('Error creating product');
    }
}

async function deleteProduct(id) {
    if (!confirm('Are you sure?')) return;
    await fetch(`${API_URL}/products/${id}`, { method: 'DELETE' });
    loadProducts();
}

async function editProduct(id) {
    const response = await fetch(`${API_URL}/products/${id}`);
    if (response.ok) {
        const p = await response.json();
        document.getElementById('editProductId').value = p.id;
        document.getElementById('editProductName').value = p.name;
        document.getElementById('editProductPrice').value = p.price;
        document.getElementById('editProductSize').value = p.size;
        document.getElementById('editProductColor').value = p.color;

        document.getElementById('editProductSection').style.display = 'block';
        window.scrollTo(0, document.getElementById('editProductSection').offsetTop);
    } else {
        alert('Error fetching product details');
    }
}

function cancelEdit() {
    document.getElementById('editProductForm').reset();
    document.getElementById('editProductSection').style.display = 'none';
}

async function updateProduct(e) {
    e.preventDefault();
    const id = document.getElementById('editProductId').value;
    const product = {
        name: document.getElementById('editProductName').value,
        price: parseFloat(document.getElementById('editProductPrice').value),
        size: document.getElementById('editProductSize').value,
        color: document.getElementById('editProductColor').value
    };

    const response = await fetch(`${API_URL}/products/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(product)
    });

    if (response.ok) {
        cancelEdit();
        loadProducts();
    } else {
        alert('Error updating product');
    }
}

async function loadOrders() {
    const response = await fetch(`${API_URL}/orders`);
    const orders = await response.json();
    const list = document.getElementById('ordersList');
    list.innerHTML = orders.map(o => `
        <div class="card">
            <h3>Order #${o.id}</h3>
            <p>Total: $${o.totalPrice.toFixed(2)}</p>
            <p>Products: ${o.products.join(', ')}</p>
            <button onclick="deleteOrder(${o.id})">Delete</button>
        </div>
    `).join('');
}

async function createOrder(e) {
    e.preventDefault();
    const ids = document.getElementById('orderProductIds').value
        .split(',')
        .map(id => parseInt(id.trim()))
        .filter(id => !isNaN(id));

    const response = await fetch(`${API_URL}/orders`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ products: ids })
    });

    if (response.ok) {
        document.getElementById('createOrderForm').reset();
        loadOrders();
    } else {
        alert('Error creating order. Check Product IDs.');
    }
}

async function deleteOrder(id) {
    if (!confirm('Are you sure?')) return;
    await fetch(`${API_URL}/orders/${id}`, { method: 'DELETE' });
    loadOrders();
}

document.getElementById('createProductForm').addEventListener('submit', createProduct);
document.getElementById('editProductForm').addEventListener('submit', updateProduct);
document.getElementById('createOrderForm').addEventListener('submit', createOrder);

// Initial load
loadProducts();
loadOrders();
