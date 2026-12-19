/* Get dashboard (Total Products, Total Orders, Total Stock) from database function */
async function getDashboardSummary() {

    try {

        const response = await fetch("/api/dashboard");

        if (!response.ok) {
            throw new Error("Failed to retrieve dashboard data.");
        }

        const result = await response.json();

        const dashboard = result.data;

        const totalProductsElement = document.getElementById("totalProducts");

        const totalOrdersElement = document.getElementById("totalOrders");

        const totalStockElement = document.getElementById("totalStock");

        if (totalProductsElement) {
            totalProductsElement.textContent = dashboard.totalProducts;
        }

        if (totalOrdersElement) {
            totalOrdersElement.textContent = dashboard.totalOrders;
        }

        if (totalStockElement) {
            totalStockElement.textContent = dashboard.totalStock;
        }

    }
    catch (error) {

        console.error("Dashboard Error:", error);

        alert(error.message);

    }
}