/* Store products selected for the current order */
let currentOrderItems = [];


/* Load inventory from database function*/
async function getInventoryToOrder(searchName = "") {

    try {

        let url = "/api/inventories";

        if (searchName !== "") {
            url += `?name=${encodeURIComponent(searchName)}`;
        }

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error("Failed to retrieve inventory");
        }

        const inventories = await response.json();

        let output = "";

        if (inventories.length === 0) {

            output = "<p>No inventory records found.</p>";

        } else {

            inventories.forEach(inventory => {

                const price = Number(inventory.productPrice ?? 0);

                output += `
                    <div class="product-card">

                        <p>ID: ${inventory.productId}</p>
                        <p>Name: ${inventory.productName}</p>
                        <p>Model: ${inventory.productModel}</p>
                        <p>Type: ${inventory.productType}</p>
                        <p>Price (RM): ${price.toFixed(2)}</p>

                        <br>

                        <p>Available Quantity: ${inventory.quantity}</p>

                        <form class="OrderForm"
                            data-inventory-id="${inventory.inventoryId}"
                            data-product-id="${inventory.productId}"
                            data-product-name="${inventory.productName}"
                            data-product-model="${inventory.productModel}"
                            data-product-type="${inventory.productType}"
                            data-product-price="${price}"
                            data-available-quantity="${inventory.quantity}">

                            <div class="btn-between-container">

                                <div class="form-row">
                                    <div class="form-group">

                                        <label>Quantity Order:</label>

                                        <input type="number"
                                            name="quantityOrder"
                                            style="width: 250%;"
                                            class="add-order-input-container"
                                            min="1"
                                            max="${inventory.quantity}"
                                            value="0"
                                            placeholder="Enter quantity"
                                            ${inventory.quantity <= 0 ? "disabled" : ""}
                                            required />

                                    </div>
                                </div>


                                <button type="submit"
                                        ${inventory.quantity <= 0 ? "disabled" : ""}>
                                        Add Order
                                </button>
                            </div>

                            <div class="addOrderItemMessage"></div>

                        </form>

                    </div>
                `;

            });

        }

        document.getElementById("inventoryToOrderList").innerHTML = output;

    }
    catch (error) {

        console.error("Error:", error);

        document.getElementById("inventoryToOrderList").innerHTML =
            "<p>Failed to load inventory.</p>";

    }

}

/* Search inventory with debounce function */
function inventoryToOrderSearch() {

    const searchInput = document.getElementById("searchInventoryToOrder");

    let debounceTimer;

    searchInput.addEventListener("input", function () {

        clearTimeout(debounceTimer);

        debounceTimer = setTimeout(() => {

            getInventoryToOrder(searchInput.value.trim());

        }, 500);

    });

}


/* Add selected inventory product to CurrentOrderList function*/
function handleAddOrderItem() {

    const inventoryList = document.getElementById("inventoryToOrderList");

    inventoryList.addEventListener("submit", function (event) {

        if (!event.target.classList.contains("OrderForm")) {
            return;
        }

        event.preventDefault();

        const form = event.target;

        const addOrderButton = form.querySelector("button[type='submit']");

        if (addOrderButton.disabled) return;

        addOrderButton.disabled = true;
        addOrderButton.textContent = "Adding...";

        try {

            const message = form.querySelector(".addOrderItemMessage");

            message.textContent = "";

            const quantityInput = form.querySelector(
                'input[name="quantityOrder"]'
            );

            const quantity = Number(quantityInput.value);
            const productId = Number(form.dataset.productId);

            const availableQuantity = Number(
                form.dataset.availableQuantity
            );

            const productPrice = Number(form.dataset.productPrice);

            if (
                quantityInput.value.trim() === "" ||
                !Number.isInteger(quantity) ||
                quantity < 1 ||
                quantity > availableQuantity
            ) {

                message.textContent =
                    `Please enter a quantity between 1 and ${availableQuantity}.`;

                message.style.color = "#ef4444";

                return;
            }

            const existingItem = currentOrderItems.find(
                item => item.productId === productId
            );

            if (existingItem) {

                const newQuantity = existingItem.quantity + quantity;

                if (newQuantity > existingItem.availableQuantity) {

                    message.textContent =
                        "The requested quantity exceeds available inventory.";

                    message.style.color = "#ef4444";

                    return;
                }

                existingItem.quantity = newQuantity;

            } else {

                currentOrderItems.push({

                    inventoryId: Number(form.dataset.inventoryId),
                    productId: productId,
                    productName: form.dataset.productName,
                    productModel: form.dataset.productModel,
                    productType: form.dataset.productType,
                    productPrice: productPrice,
                    quantity: quantity,
                    availableQuantity: availableQuantity

                });

            }

            message.textContent =
                "Product successfully added to current order!";

            message.style.color = "#22c55e";

            renderCurrentOrder();

            setTimeout(() => {

                renderCurrentOrder();
                message.textContent = "";

            }, 3000);

        }
        catch (error) {

            console.error(error);

        }
        finally {

            addOrderButton.disabled = false;
            addOrderButton.textContent = "Add Order";

        }

    });

}

/* Display selected products and calculate totals */
function renderCurrentOrder() {

    const currentOrderList = document.getElementById("CurrentOrderList");

    let output = "";

    let totalQuantity = 0;

    let totalPrice = 0;

    if (currentOrderItems.length === 0) {

        output = "<p>No products added to the current order.</p>";

    } else {

        currentOrderItems.forEach((item, index) => {

            const subtotal = item.quantity * item.productPrice;

            totalQuantity += item.quantity;

            totalPrice += subtotal;

            output += `

                <div class="product-card">

                    <p>Product ID: ${item.productId}</p>

                    <p>Name: ${item.productName}</p>

                    <p>Model: ${item.productModel}</p>

                    <p>Type: ${item.productType}</p>

                    <p>Quantity: ${item.quantity}</p>

                    <p>Unit Price (RM): ${item.productPrice.toFixed(2)}</p>

                    <p>Total price (RM): ${subtotal.toFixed(2)}</p>

                    <div style="text-align: right;">

                        <button type="button"
                            class="delete-order-btn"
                            data-index="${index}">
                            Remove
                        </button>

                    </div>

                </div>

            `;

        });

    }

    currentOrderList.innerHTML = output;

    document.getElementById("totalOrderQuantity").textContent =
        totalQuantity;

    document.getElementById("totalOrderPrice").textContent =
        totalPrice.toFixed(2);


    currentOrderList.querySelectorAll(".delete-order-btn").forEach(button => {

        button.addEventListener("click", function () {

            if (this.disabled) return;

            this.disabled = true;
            this.textContent = "Removing";

            const index = Number(this.dataset.index);

            currentOrderItems.splice(index, 1);

            renderCurrentOrder();

        });

    });

}


/* Confirm and submit order function */
function handleConfirmOrder() {

    const confirmOrderButton = document.getElementById("confirmOrderButton");

    const orderForm = document.getElementById("addOrderForm");

    orderForm.addEventListener("submit", async function (event) {

        event.preventDefault();

        if (confirmOrderButton.disabled) {
            return;
        }

        const message = document.getElementById("addOrderMessage");

        const orderName = document.getElementById("orderName").value.trim();

        const orderDetails = document.getElementById("orderDetails").value.trim();

        if (orderName === "" || orderDetails === "") {

            message.textContent = "Please enter the order name and details.";
            message.style.color = "#ef4444";

            return;

        }

        if (currentOrderItems.length === 0) {

            message.textContent = "Please add at least one product to your order.";
            message.style.color = "#ef4444";

            return;

        }

        const orderData = {

            name: orderName,

            details: orderDetails,

            orderItems: currentOrderItems.map(item => ({

                inventoryId: item.inventoryId,

                productId: item.productId,

                quantity: item.quantity,

                price: item.productPrice

            }))

        };

        try {

            confirmOrderButton.disabled = true;
            confirmOrderButton.textContent = "Confirming";

            const response = await fetch("/api/orders", {

                method: "POST",

                headers: {
                    "Content-Type": "application/json"
                },

                body: JSON.stringify(orderData)

            });

            const result = await response.json();

            if (!response.ok) {

                throw new Error(result.message || "Failed to create order.");

            }

            message.textContent =
                result.message || "Order successfully created!";

            message.style.color = "#22c55e";

            let refreshTimer;

            clearTimeout(refreshTimer);

            refreshTimer = setTimeout(() => {
                message.textContent = "";
            }, 3000);

            currentOrderItems = [];

            orderForm.reset();

            renderCurrentOrder();

            getAllOrders();

            getInventoryToOrder(
                document.getElementById("searchInventoryToOrder").value.trim()
            );

        }
        catch (error) {

            console.error("Order error:", error);

            message.textContent = error.message;
            message.style.color = "#ef4444";

        } finally {

            confirmOrderButton.disabled = false;
            confirmOrderButton.textContent = "Confirm Order";
        }

    });

}

/* Retrieve all orders function */
async function getAllOrders() {

    const orderList = document.getElementById("ordersDetailsList");

    try {
        const response = await fetch("/api/orders");
        const result = await response.json();

        if (!response.ok) {
            throw new Error(result.message || "Failed to retrieve orders.");
        }

        if (result.data.length === 0) {
            orderList.innerHTML = "<p>No orders found.</p>";
            return;
        }

        let output = "";

        result.data.forEach(order => {

            output += `
                <div class="order-container">

                    <div class="product-card order-list-card">

                        <div>
                            <p>Order ID: ${order.id}</p>
                            <p>Name: ${order.name}</p>
                            <p>Details: ${order.details ?? ""}</p>
                        </div>

                        <div class="btn-between-container">
                        <button type="button"
                                class="delete-order-btn"
                                data-order-id="${order.id}">
                                Delete Order
                            </button>
                            
                            <button type="button"
                                class="view-order-btn"
                                data-order-id="${order.id}">
                                View Order
                            </button>
                        </div>

                    </div>

                    <div class="selectedOrderDetails"></div>

                </div>
            `;
        });

        orderList.innerHTML = output;

        handleViewOrder();
        handleDeleteOrder();

    }
    catch (error) {
        console.error("Retrieve orders error:", error);
        orderList.innerHTML = `<p>${error.message}</p>`;
    }
}

/* Retrieve selected order details function */
function handleViewOrder() {

    const orderList = document.getElementById("ordersDetailsList");

    orderList.querySelectorAll(".view-order-btn").forEach(button => {

        button.addEventListener("click", async function () {

            if (this.disabled) return;

            const viewOrderButton = this;

            const orderId = Number(this.dataset.orderId);

            const selectedOrderDetails =
                this.closest(".order-container")
                    .querySelector(".selectedOrderDetails");

            orderList.querySelectorAll(".selectedOrderDetails").forEach(details => {
                if (details !== selectedOrderDetails) {
                    details.innerHTML = "";
                }
            });

            if (selectedOrderDetails.innerHTML !== "") {
                selectedOrderDetails.innerHTML = "";
                return;
            }

            viewOrderButton.disabled = true;
            viewOrderButton.textContent = "Loading";

            selectedOrderDetails.innerHTML =
                "<p>Loading selected order details...</p>";

            try {

                const response = await fetch(`/api/orders/${orderId}`);
                const result = await response.json();

                if (!response.ok) {
                    throw new Error(
                        result.message || "Failed to retrieve order details."
                    );
                }

                const order = result.data;

                let output = `
                    <div class="product-card">
                        <h4>Products Ordered</h4>
                `;

                let totalQuantity = 0;
                let totalPrice = 0;

                order.orderItems.forEach(item => {

                    const price = Number(item.price);
                    const subtotal = price * item.quantity;

                    totalQuantity += item.quantity;
                    totalPrice += subtotal;

                    output += `
                        <div class="product-card">

                            <p>Product ID: ${item.productId}</p>
                            <p>Name: ${item.productName}</p>
                            <p>Model: ${item.productModel}</p>
                            <p>Type: ${item.productType}</p>

                            <p>Unit Price: RM ${price.toFixed(2)}</p>
                            <p>Quantity: ${item.quantity}</p>
                            <p>Total Price (RM): ${subtotal.toFixed(2)}</p>

                        </div>
                    `;
                });

                output += `
                        <hr>
                        <p>Total Quantity: ${totalQuantity}</p>
                        <p>Total Price (RM): ${totalPrice.toFixed(2)}</p>
                    </div>
                `;

                selectedOrderDetails.innerHTML = output;

            }
            catch (error) {

                console.error("View order error:", error);

                selectedOrderDetails.innerHTML =
                    `<p>${error.message}</p>`;
            } finally {

                viewOrderButton.disabled = false;
                viewOrderButton.textContent = "View Order";

            }

        });

    });
}

/* Delete selected order and restore inventory quantity */
function handleDeleteOrder() {

    const orderList = document.getElementById("ordersDetailsList");

    orderList.querySelectorAll(".delete-order-btn").forEach(button => {

        button.addEventListener("click", async function () {

            const orderId = Number(this.dataset.orderId);

            const confirmDelete = confirm(
                `Are you sure you want to delete Order ID ${orderId}?`
            );

            if (!confirmDelete) {
                return;
            }

            try {

                this.disabled = true;
                this.textContent = "Deleting";

                const response = await fetch(`/api/orders/${orderId}`, {
                    method: "DELETE"
                });

                const result = await response.json();

                if (!response.ok) {
                    throw new Error(
                        result.message || "Failed to delete order."
                    );
                }

                alert(
                    result.message || "Order successfully deleted!"
                );

                await getAllOrders();

                await getInventoryToOrder(
                    document.getElementById("searchInventoryToOrder").value.trim()
                );

            }
            catch (error) {

                console.error("Delete order error:", error);

                alert(error.message);

                this.disabled = false;
                this.textContent = "Delete Order";

            }

        });

    });

}