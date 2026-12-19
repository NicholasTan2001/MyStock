/* Get products from database function */
async function getProducts(searchName = "") {

    try {

        let url = "/api/products";

        if (searchName !== "") {
            url += `?name=${encodeURIComponent(searchName)}`;
        }

        const response = await fetch(url);

        if (!response.ok) {
            throw new Error("Failed to retrieve products");
        }

        const products = await response.json();

        let output = "";

        if (products.length === 0) {
            output = "<p>No products found.</p>";
        }
        else {
            products.forEach(product => {

                output += `
                        <div class="product-card">

                            <form class="modifyProductForm" data-id="${product.id}">

                                <p>ID: ${product.id}</p>

                                <!-- Store RowVersion for concurrency checking -->
                                <input type="hidden"
                                    name="rowVersion"
                                    value="${product.rowVersion ?? ""}" />

                                <div class="form-row">

                                    <div class="form-group">
                                        <label>Name:</label>
                                        <input type="text"
                                            name="name"
                                            class="modify-product-input-container"
                                            value="${product.name ?? ""}"
                                            required />
                                    </div>

                                    <div class="form-group">
                                        <label>Type:</label>
                                        <input type="text"
                                            name="type"
                                            class="modify-product-input-container"
                                            value="${product.type ?? ""}"
                                            required />
                                    </div>

                                </div>

                                <div class="form-row">

                                    <div class="form-group">
                                        <label>Model:</label>
                                        <input type="text"
                                            name="model"
                                            class="modify-product-input-container"
                                            value="${product.model ?? ""}"
                                            required />
                                    </div>

                                    <div class="form-group">
                                        <label>Price (RM):</label>
                                        <input type="number"
                                            name="price"
                                            step="0.01"
                                            min="0.01"
                                            class="modify-product-input-container"
                                            value="${Number(product.price ?? 0).toFixed(2)}"
                                            required />
                                    </div>

                                </div>

                                <div class="btn-between-container">

                                    <button type="button" class="delete-btn"
                                        onclick="deleteProduct(${product.id}, this)">
                                        Delete Product
                                    </button>

                                    <button type="submit">Modify Product</button>

                                </div>

                                <div class="modifyProductMessage"></div>

                            </form>

                        </div>
        `;

            });

        }

        document.getElementById("productList").innerHTML = output;

        modifyProductForm();

    }
    catch (error) {

        console.error("Error:", error);

        document.getElementById("productList").innerHTML =
            "<p>Failed to load products.</p>";

    }

}

/*  Product search with debounce function */
function productSearch() {

    const searchInput = document.getElementById("searchProduct");

    let debounceTimer;

    searchInput.addEventListener("input", function () {

        clearTimeout(debounceTimer);

        debounceTimer = setTimeout(() => {

            getProducts(searchInput.value.trim());

        }, 500);

    });

}

/* Add product form function */
function addProductForm() {

    const addProductButton = document.getElementById("addProductButton");

    const addProductForm = document.getElementById("addProductForm");

    addProductForm.addEventListener("submit", async function (event) {

        event.preventDefault();

        if (addProductButton.disabled) {
            return;
        }

        const message = document.getElementById("addProductMessage");

        const product = {
            name: document.getElementById("productName").value.trim(),
            type: document.getElementById("productType").value.trim(),
            model: document.getElementById("productModel").value.trim(),
            price: Number(document.getElementById("productPrice").value)
        };

        if (
            product.name === "" ||
            product.type === "" ||
            product.model === "" ||
            document.getElementById("productPrice").value.trim() === ""
        ) {
            message.textContent = "Please fill in all fields.";
            message.style.color = "#ef4444";
            return;
        }

        if (!Number.isFinite(product.price) || product.price <= 0) {
            message.textContent = "Price must be greater than 0.";
            message.style.color = "#ef4444";
            return;
        }

        try {

            addProductButton.disabled = true;
            addProductButton.textContent = "Adding";

            const response = await fetch("/api/products", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(product)
            });

            const result = await response.json();

            if (!response.ok) {
                throw new Error(
                    result.message || "Failed to add product."
                );
            }

            message.textContent = "Product successfully added!";
            message.style.color = "#22c55e";

            let refreshTimer;

            clearTimeout(refreshTimer);

            refreshTimer = setTimeout(() => {
                message.textContent = "";
            }, 3000);

            addProductForm.reset();

            await getProducts();

        }
        catch (error) {

            message.textContent = error.message;
            message.style.color = "#ef4444";

            console.error("Error adding product:", error);
        } finally {
            addProductButton.disabled = false;
            addProductButton.textContent = "Add Product";
        }

    });
}

/* Modify product function */
function modifyProductForm() {

    const forms = document.querySelectorAll(".modifyProductForm");

    forms.forEach(form => {

        form.addEventListener("submit", async function (event) {

            event.preventDefault();

            const rowVersion = form.querySelector(
                '[name="rowVersion"]'
            ).value;

            const productId = form.dataset.id;

            const message = form.querySelector(".modifyProductMessage");

            const name = form.querySelector('[name="name"]').value.trim();
            const type = form.querySelector('[name="type"]').value.trim();
            const model = form.querySelector('[name="model"]').value.trim();
            const priceValue = form.querySelector('[name="price"]').value.trim();

            if (
                name === "" ||
                type === "" ||
                model === "" ||
                priceValue === ""
            ) {
                message.textContent = "Update failed! Please fill in all fields.";
                message.style.color = "#ef4444";
                return;
            }

            const price = Number(priceValue);

            if (!Number.isFinite(price) || price <= 0) {
                message.textContent = "Update failed! Price must be greater than 0.";
                message.style.color = "#ef4444";
                return;
            }

            const product = {
                name: name,
                type: type,
                model: model,
                price: price,
                rowVersion: rowVersion
            };

            try {

                const response = await fetch(`/api/products/${productId}`, {
                    method: "PUT",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(product)
                });

                const result = await response.json();

                if (!response.ok) {
                    throw new Error(
                        result.message || "Failed to update product."
                    );
                }

                message.textContent = "Product successfully updated!";
                message.style.color = "#22c55e";

                if (result.data && result.data.rowVersion) {
                    form.querySelector('[name="rowVersion"]').value =
                        result.data.rowVersion;
                }

                let refreshTimer;

                clearTimeout(refreshTimer);

                refreshTimer = setTimeout(() => {
                    message.textContent = "";
                }, 3000);

            }
            catch (error) {

                message.textContent = error.message;
                message.style.color = "#ef4444";

                console.error("Error updating product:", error);

            }

        });

    });

}

/* Delete product function */
async function deleteProduct(id, deleteButton) {

    const confirmDelete = confirm(
        "Are you sure you want to delete this product?"
    );

    if (!confirmDelete) {
        return;
    }

    try {

        deleteButton.disabled = true;
        deleteButton.textContent = "Deleting";

        const response = await fetch(`/api/products/${id}`, {
            method: "DELETE"
        });

        const result = await response.json();

        if (!response.ok) {
            throw new Error(result.message || "Failed to delete product.");
        }

        alert(result.message || "Product successfully deleted!");

        await getProducts(
            document.getElementById("searchProduct").value.trim()
        );

    }
    catch (error) {

        alert(error.message);

        console.error("Error deleting product:", error);

        deleteButton.disabled = false;
        deleteButton.textContent = "Delete Product";

    }

}


