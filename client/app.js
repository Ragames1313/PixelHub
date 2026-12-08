const API_BASE = "/api";
const byId = (id) => document.getElementById(id);

function escapeHtml(value) {
    return String(value ?? "").replace(/[&<>"']/g, (character) => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[character]);
}

async function getJson(path) {
    const response = await fetch(`${API_BASE}${path}`);
    const text = await response.text();
    let data = null;

    if (text) {
        try { data = JSON.parse(text); }
        catch { data = text; }
    }

    if (!response.ok) {
        const message = typeof data === "string"
            ? data
            : (data?.detail || data?.title || `Error HTTP ${response.status}`);
        throw new Error(message);
    }

    return data;
}

function showMessage(elementId, message, isError = false) {
    const element = byId(elementId);
    element.textContent = message;
    element.classList.toggle("error", isError);
}

async function loadFilters() {
    try {
        const [categories, brands] = await Promise.all([
            getJson("/categorias"),
            getJson("/marcas")
        ]);

        byId("category-filter").innerHTML = '<option value="">Todas</option>' +
            categories.map(c => `<option value="${c.id}">${escapeHtml(c.nombre)}</option>`).join("");

        byId("brand-filter").innerHTML = '<option value="">Todas</option>' +
            brands.map(b => `<option value="${b.id}">${escapeHtml(b.nombre)}</option>`).join("");
    } catch (error) {
        showMessage("products-message", `No se pudieron cargar los filtros: ${error.message}`, true);
    }
}

async function loadProductStats() {
    try {
        const stats = await getJson("/estadisticas/productos");
        byId("stat-products").textContent = stats.totalProductos;
        byId("stat-stock").textContent = `${stats.productosDisponibles} disponibles · ${stats.stockTotal} unidades en stock`;
    } catch (error) {
        byId("stat-products").textContent = "-";
        byId("stat-stock").textContent = "Estadísticas no disponibles";
    }
}

async function loadEventStats() {
    try {
        const stats = await getJson("/estadisticas/eventos");
        byId("stat-events").textContent = stats.eventosActivos;
        byId("stat-enrollments").textContent = `${stats.totalInscripciones} inscripciones · ${stats.inscripcionesConfirmadas} confirmadas`;
    } catch (error) {
        byId("stat-events").textContent = "-";
        byId("stat-enrollments").textContent = "Estadísticas no disponibles";
    }
}

async function loadProducts() {
    showMessage("products-message", "Cargando catálogo...");
    const params = new URLSearchParams();
    const name = byId("product-search").value.trim();
    const categoryId = byId("category-filter").value;
    const brandId = byId("brand-filter").value;

    if (name) params.set("nombre", name);
    if (categoryId) params.set("categoriaId", categoryId);
    if (brandId) params.set("marcaId", brandId);
    params.set("ordenarPor", byId("product-sort").value);
    params.set("orden", byId("product-order").value);

    try {
        const products = await getJson(`/productos?${params.toString()}`);
        if (!products.length) {
            byId("product-grid").innerHTML = "";
            showMessage("products-message", "No hay productos que coincidan con los filtros.");
            return;
        }

        byId("product-grid").innerHTML = products.map(product => {
            const available = product.disponible && product.stock > 0;
            return `
                <article class="item-card">
                    <span class="meta">${escapeHtml(product.categoria?.nombre || "Producto")}</span>
                    <h3>${escapeHtml(product.nombre)}</h3>
                    <p>${escapeHtml(product.descripcion || "Sin descripción")}</p>
                    <p>Marca: ${escapeHtml(product.marca?.nombre || "No indicada")}</p>
                    <p>Stock: ${product.stock}</p>
                    <span class="pill ${available ? "" : "off"}">${available ? "Disponible" : "No disponible"}</span>
                    <div class="price">${Number(product.precio).toFixed(2)} €</div>
                </article>`;
        }).join("");
        showMessage("products-message", `${products.length} producto(s) encontrado(s).`);
    } catch (error) {
        byId("product-grid").innerHTML = "";
        showMessage("products-message", `Error al cargar productos: ${error.message}`, true);
    }
}

async function loadEvents() {
    showMessage("events-message", "Cargando eventos...");
    const params = new URLSearchParams();
    const name = byId("event-search").value.trim();
    if (name) params.set("nombre", name);
    params.set("ordenarPor", "fecha");
    params.set("orden", "asc");

    try {
        const events = await getJson(`/eventos?${params.toString()}`);
        if (!events.length) {
            byId("event-grid").innerHTML = "";
            showMessage("events-message", "No hay eventos que coincidan con la búsqueda.");
            return;
        }

        byId("event-grid").innerHTML = events.map(event => `
            <article class="item-card">
                <span class="meta">${event.activo ? "Evento activo" : "Evento inactivo"}</span>
                <h3>${escapeHtml(event.nombre)}</h3>
                <p>${escapeHtml(event.descripcion || "Sin descripción")}</p>
                <p>Fecha: ${new Date(event.fecha).toLocaleString("es-ES")}</p>
                <p>Ubicación: ${escapeHtml(event.ubicacion)}</p>
                <p>Aforo: ${event.aforo}</p>
                <div class="price">${Number(event.precioInscripcion).toFixed(2)} €</div>
            </article>`).join("");
        showMessage("events-message", `${events.length} evento(s) encontrado(s).`);
    } catch (error) {
        byId("event-grid").innerHTML = "";
        showMessage("events-message", `Error al cargar eventos: ${error.message}`, true);
    }
}

function init() {
    byId("reload-products").addEventListener("click", loadProducts);
    byId("reload-events").addEventListener("click", loadEvents);

    ["product-search", "category-filter", "brand-filter", "product-sort", "product-order"]
        .forEach(id => byId(id).addEventListener("change", loadProducts));
    byId("product-search").addEventListener("input", loadProducts);
    byId("event-search").addEventListener("input", loadEvents);

    loadFilters().then(loadProducts);
    loadEvents();
    loadProductStats();
    loadEventStats();
}

document.addEventListener("DOMContentLoaded", init);