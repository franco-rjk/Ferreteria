let currentFilter = 'todos'; 

function toggleCart() {
    const modal = document.getElementById('cartModal');
    if (modal) {
        if (!modal.classList.contains('open')) {
            updateCartDisplay(); 
        }
        modal.classList.toggle('open');
        document.getElementById('cartBackdrop').classList.toggle('open');
    }
}

async function decrementQuantity(productId) {
    const url = `/Cart?handler=DecrementQuantity&id=${productId}`;
    
    try {
        const response = await fetch(url);
        if (!response.ok) throw new Error('Error al decrementar cantidad.');
        
        const cartState = await response.json(); 
        
        if (cartState.success) {
            document.querySelector('.cart-count').textContent = cartState.itemCount;
            updateCartDisplayFromState(cartState); 
        }

    } catch (error) {
        console.error('Fetch error al decrementar:', error);
    }
}

async function incrementQuantity(productId) {
    const url = `/Cart?handler=IncrementQuantity&id=${productId}`;
    
    try {
        const response = await fetch(url);
        if (!response.ok) throw new Error('Error al incrementar cantidad.');
        
        const cartState = await response.json();
        
        if (cartState.success) {
            document.querySelector('.cart-count').textContent = cartState.itemCount;
            updateCartDisplayFromState(cartState); 
        }

    } catch (error) {
        console.error('Fetch error al incrementar:', error);
    }
}

async function removeFromCart(productId) {
    const url = `/Cart?handler=RemoveFromCart&id=${productId}`;
    
    try {
        const response = await fetch(url);
        if (!response.ok) throw new Error('Error al remover producto.');
        
        const cartState = await response.json();
        
        if (cartState.success) {
            document.querySelector('.cart-count').textContent = cartState.itemCount;
            updateCartDisplayFromState(cartState); 
        }
    } catch (error) {
        console.error('Fetch error al remover:', error);
    }
}

async function emptyCart() {
    // CRÍTICO: Usamos el prompt como alternativa al alert o confirm prohibido
    const confirmation = window.prompt("¿Estás seguro de que quieres vaciar el carrito? Escribe 'si' para confirmar.");
    const isConfirmed = confirmation && confirmation.toLowerCase() === 'si';
    
    if (!isConfirmed) {
        return { success: false };
    }
    
    const url = `/Cart?handler=EmptyCart`;
    
    try {
        const response = await fetch(url);
        if (!response.ok) throw new Error('Error al vaciar carrito.');
        
        const result = await response.json();
        
        if (result.success) {
            document.querySelector('.cart-count').textContent = 0;
            await updateCartDisplay(); 
        }
        return result; 
        
    } catch (error) {
        console.error('Fetch error al vaciar:', error);
        return { success: false };
    }
}

async function checkout() {
    toggleCart(); 
    
    const emptyResult = await emptyCart();
    
    if (emptyResult.success) {
        // Opcional: Cierra el modal después de vaciar si no se cerró antes
        setTimeout(toggleCart, 500); 
    }
}

function updateCartDisplayFromState(cartState) {
    const modalContent = document.getElementById('cartItems');
    const totalElement = document.getElementById('cartTotal');
    const emptyButton = document.getElementById('emptyCartBtn');
    const checkoutButton = document.getElementById('checkoutBtn');
    
    if (!modalContent || !totalElement) return;

    modalContent.innerHTML = '';
    
    const totalAmount = cartState.totalAmount || 0;
    totalElement.textContent = `Total: $${formatPrice(totalAmount)}`;
    
    const isEmpty = cartState.cart.length === 0;

    if (emptyButton) emptyButton.style.display = isEmpty ? 'none' : 'block';
    if (checkoutButton) checkoutButton.disabled = isEmpty;

    if (isEmpty) {
        modalContent.innerHTML = '<p class="text-center p-4 text-muted">El carrito está vacío.</p>';
    } else {
        cartState.cart.forEach(item => {
            const price = item.price || 0; 
            const quantity = item.quantity || 0;
            const itemTotal = price * quantity;
            
            const itemElement = document.createElement('div');
            itemElement.classList.add('cart-item');
            
            itemElement.innerHTML = `
                <div class="cart-item-details">
                    <h4>${item.name}</h4>
                    <p class="item-quantity-controls">
                        <button class="qty-btn decrement-btn" onclick="decrementQuantity(${item.productId})" aria-label="Disminuir cantidad">-</button>
                        <span>${quantity}</span> 
                        <button class="qty-btn increment-btn" onclick="incrementQuantity(${item.productId})" aria-label="Aumentar cantidad">+</button>
                    </p>
                </div>
                <div class="cart-item-controls">
                    <div class="cart-item-price">$${formatPrice(itemTotal)}</div>
                    <button class="remove-item-btn" onclick="removeFromCart(${item.productId})" aria-label="Eliminar producto">
                        🗑️
                    </button>
                </div>
            `;
            modalContent.appendChild(itemElement);
        });
    }
}


async function updateCartDisplay(onlyCount = false) {
    const countElement = document.querySelector('.cart-count');
    const url = `/Cart?handler=GetCartState`; 

    try {
        const response = await fetch(url);
        if (!response.ok) throw new Error('No se pudo obtener el estado del carrito.');
        
        const cartState = await response.json(); 

        countElement.textContent = cartState.itemCount;

        if (onlyCount) return; 

        updateCartDisplayFromState(cartState);
        
    } catch (error) {
        console.error('Error al cargar el carrito:', error);
        const modalContent = document.getElementById('cartItems');
        if (modalContent) modalContent.innerHTML = '<p>Error al cargar el carrito desde el servidor.</p>';
    }
}

async function addToCart(productId) {
    const url = `/Cart?handler=AddToCart&id=${productId}`;
    
    try {
        const response = await fetch(url);
        
        if (!response.ok) {
            const errorText = await response.text();
            console.error(`HTTP Error ${response.status}:`, errorText);
            return;
        }
        
        const result = await response.json();
        
        if (result.success) {
            document.querySelector('.cart-count').textContent = result.itemCount;

        card.innerHTML = `
            <div class="product-icon">${product.Icon || '🛠️'}</div>
            <div class="product-details">
                <h3>${product.Name}</h3>
                <p>${product.Description}</p>
                <div class="product-rating">
                    ${getRatingStars(product.Rating)} (${(product.Rating || 0).toFixed(1)})
                </div>
                <div class="product-price">$${formatPrice(product.Price)}</div>
                <button class="add-to-cart" onclick="addToCart(${product.Id})">
                    
                </button>
            </div>
        `;
            
            const modal = document.getElementById('cartModal');
            if (modal && modal.classList.contains('open')) {
                updateCartDisplay(); 
            }
            
        } else {
            console.error('Server reported failure:', result);
        }

    } catch (error) {
        console.error('Fetch error:', error);
    }
}

function loadProducts(filter = 'todos') {
    const grid = document.getElementById('productGrid');
    if (!grid) return;

    grid.innerHTML = '';
    
    if (typeof products === 'undefined' || !Array.isArray(products)) {
        console.error("La variable global 'products' no fue inyectada o no es un array.");
        grid.innerHTML = '<p>Catálogo no disponible. Contacte al administrador.</p>';
        return;
    }

    const filteredProducts = products.filter(product => {
        if (filter === 'todos') return true;
        return product.Category === filter;
    });

    if (filteredProducts.length === 0) {
        grid.innerHTML = '<p>No se encontraron productos en esta categoría.</p>';
        return;
    }

    filteredProducts.forEach(product => {
        const card = document.createElement('div');
        card.classList.add('product-card');
        card.innerHTML = `
            <div class="product-icon">${product.Icon || '🛠️'}</div>
            <div class="product-details">
                <h3>${product.Name}</h3>
                <p>${product.Description}</p>
                <div class="product-rating">
                    ${getRatingStars(product.Rating)} (${(product.Rating || 0).toFixed(1)})
                </div>
                <div class="product-price">$${formatPrice(product.Price)}</div>
                <button class="add-to-cart" onclick="addToCart(${product.Id})">
                    Agregar al carrito
                </button>
            </div>
        `;
        grid.appendChild(card);
    });
}

function getRatingStars(rating) {
    const validRating = rating || 0;
    const fullStars = Math.floor(validRating);
    const halfStar = validRating % 1 >= 0.5;
    let stars = '';

    for (let i = 0; i < fullStars; i++) {
        stars += '⭐';
    }
    if (halfStar) {
        stars += '🌟'; 
    }
    return stars;
}

function formatPrice(price) {
    if (typeof price !== 'number' || isNaN(price)) {
        return '0.00'; 
    }
    return price.toLocaleString('es-AR', { minimumFractionDigits: 2 });
}

function filterProducts(filter, event) {
    currentFilter = filter;
    loadProducts(filter);

    document.querySelectorAll('.filter-btn').forEach(btn => {
        btn.classList.remove('active');
    });
    
    if (event && event.target.classList.contains('filter-btn')) {
        event.target.classList.add('active');
    } else {
        const targetButton = document.querySelector(`.filter-btn[onclick*="${filter}"]`);
        if (targetButton) {
            targetButton.classList.add('active');
        }
    }
    
    document.getElementById('productos').scrollIntoView({ behavior: 'smooth' });
}

function searchProducts() {
    const searchText = document.getElementById('searchInput').value.toLowerCase();
    const grid = document.getElementById('productGrid');
    if (!grid) return;

    grid.innerHTML = '';
    
    if (typeof products === 'undefined' || !Array.isArray(products)) {
        grid.innerHTML = '<p>Catálogo no disponible para búsqueda.</p>';
        return;
    }

    const searchResults = products.filter(product => 
        product.Name.toLowerCase().includes(searchText) || 
        product.Description.toLowerCase().includes(searchText)
    );

    if (searchResults.length === 0) {
        grid.innerHTML = `<p>No se encontraron resultados para "${searchText}".</p>`;
        return;
    }
    
    searchResults.forEach(product => {
        const card = document.createElement('div');
        card.classList.add('product-card');
        card.innerHTML = `
            <div class="product-icon">${product.Icon || '🛠️'}</div>
            <div class="product-details">
                <h3>${product.Name}</h3>
                <p>${product.Description}</p>
                <div class="product-rating">
                    ${getRatingStars(product.Rating)} (${(product.Rating || 0).toFixed(1)})
                </div>
                <div class="product-price">$${formatPrice(product.Price)}</div>
                <button class="add-to-cart" onclick="addToCart(${product.Id})">
                    Agregar al carrito
                </button>
            </div>
        `;
        grid.appendChild(card);
    });
    
    document.getElementById('productos').scrollIntoView({ behavior: 'smooth' });
    document.querySelectorAll('.filter-btn').forEach(btn => btn.classList.remove('active'));
}


document.addEventListener('DOMContentLoaded', function() {
    if (typeof products !== 'undefined') {
        loadProducts();
    } else {
        console.warn("Variable 'products' no definida. Asegúrate de inyectarla en el .cshtml.");
    }
    
    updateCartDisplay(true); 
});
