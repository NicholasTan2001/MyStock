/* Load page content function */
async function loadPage(pageName) {

    try {

        const response = await fetch(`/pages/${pageName}.html`);

        if (!response.ok) {
            throw new Error("Page not found");
        }

        const page = await response.text();

        document.getElementById('content').innerHTML = page;

        document.querySelectorAll('.nav-link').forEach(link => {

            link.classList.remove('active');

            if (link.dataset.page === pageName) {
                link.classList.add('active');
            }

        });

        if (pageName === 'dashboard') {

            getDashboardSummary();
        }

        if (pageName === 'products') {

            productSearch();
            getProducts();
            addProductForm();
        }

        if (pageName === 'inventories') {

            inventorySearch();
            getInventory();
        }

        if (pageName === 'orders') {

            inventoryToOrderSearch();
            getInventoryToOrder();
            renderCurrentOrder();
            handleAddOrderItem();
            handleConfirmOrder();
            getAllOrders();
            handleViewOrder();
        }

    }
    catch (error) {

        console.error("Failed to load page:", error);

        document.getElementById('content').innerHTML =
            "<h1>Page not found</h1>";

    }

}

/* Handle navbar clicks */
document.querySelector('.navbar').addEventListener('click', function (event) {

    const link = event.target.closest('.nav-link');

    if (!link) return;

    event.preventDefault();

    const pageName = link.dataset.page;

    loadPage(pageName);

});

/* Handle menu toggle */
const menuToggle = document.getElementById("menuToggle");
const navMenu = document.getElementById("navMenu");

menuToggle.addEventListener("click", function () {

    navMenu.classList.toggle("open");

    const isOpen = navMenu.classList.contains("open");

    menuToggle.setAttribute("aria-expanded", isOpen);

    menuToggle.textContent = isOpen ? "✕" : "☰";

});

loadPage('dashboard');
