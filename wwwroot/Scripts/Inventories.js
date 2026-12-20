/* Get inventory from database function */
async function getInventory(searchName = "") {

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
        }
        else {

            inventories.forEach(inventory => {

                output += `
                    <div class="product-card">
                        <p>ID: ${inventory.productId}</p>
                        <p>Name: ${inventory.productName}</p>
                        <p>Model: ${inventory.productModel}</p>
                        <p>Type: ${inventory.productType}</p>
                        <br>
                        <form class="modifyInventoryForm" data-id="${inventory.inventoryId}">
                            <div class="form-row">
                                <div class="form-group">
                                    <label>Current Quantity:</label>
                                    <input type="number"
                                        name="currentQuantity"
                                        class="modify-inventory-input-container"
                                        min="0"
                                        value=${inventory.quantity}
                                        placeholder="Enter new quantity" 
                                        disabled
                                        required/>
                                </div>
                                <div class="form-group">
                                    <label>Modify Quantity (+/-):</label>
                                    <input type="number"
                                        name="modifyQuantity"
                                        class="modify-inventory-input-container"
                                          value="0"
                                        placeholder="e.g. 20 or -10" 
                                        required/>
                                </div>
                            </div>
                            <button type="submit">Update Quantity</button>
                            <div class="modifyInventoryMessage"></div>
                        </form>
                    </div>
                `;

            });

        }

        document.getElementById("inventoryList").innerHTML = output;

        modifyInventoryForm();

    }
    catch (error) {

        console.error("Error:", error);

        document.getElementById("inventoryList").innerHTML =
            "<p>Failed to load inventory.</p>";

    }

}


/* Inventory search with debounce function */
function inventorySearch() {

    const searchInput = document.getElementById("searchInventory");

    let debounceTimer;

    searchInput.addEventListener("input", function () {

        clearTimeout(debounceTimer);

        debounceTimer = setTimeout(() => {

            getInventory(searchInput.value.trim());

        }, 500);

    });


}

/* Update inventory quantity function */
function modifyInventoryForm() {

    const forms = document.querySelectorAll(".modifyInventoryForm");

    forms.forEach(form => {

        let refreshTimer;

        const modifyButton = form.querySelector("button[type='submit']");

        form.addEventListener("submit", async function (event) {

            event.preventDefault();

            if (modifyButton.disabled) {
                return;
            }

            const inventoryId = form.dataset.id;

            const message = form.querySelector(".modifyInventoryMessage");

            const currentValue = form.querySelector(
                '[name="currentQuantity"]'
            ).value.trim();

            const modifyValue = form.querySelector(
                '[name="modifyQuantity"]'
            ).value.trim();

            if (currentValue === "" || modifyValue === "") {

                message.textContent = "Please enter both quantities.";

                message.style.color = "#ef4444";

                return;

            }

            const currentQuantity = Number(currentValue);

            const modifyQuantity = Number(modifyValue);

            if (!Number.isInteger(currentQuantity) || currentQuantity < 0) {

                message.textContent = "Current quantity must be a non-negative whole number.";

                message.style.color = "#ef4444";

                return;

            }

            if (!Number.isInteger(modifyQuantity)) {

                message.textContent = "Modify quantity must be a whole number.";

                message.style.color = "#ef4444";

                return;

            }

            const requestData = {

                currentQuantity: currentQuantity,

                modifyQuantity: modifyQuantity

            };

            try {

                modifyButton.disabled = true;

                modifyButton.textContent = "Updating";

                const response = await fetch(
                    `/api/inventories/${inventoryId}`,
                    {
                        method: "PUT",
                        headers: {
                            "Content-Type": "application/json"
                        },
                        body: JSON.stringify(requestData)
                    }
                );

                const result = await response.json();

                if (!response.ok) {

                    throw new Error(
                        result.message || "Failed to update inventory."
                    );
                }

                message.textContent = result.message;

                message.style.color = "#22c55e";

                clearTimeout(refreshTimer);

                refreshTimer = setTimeout(async () => {

                    await getInventory();

                }, 3000);

            }
            catch (error) {

                message.textContent = error.message;

                message.style.color = "#ef4444";

                console.error("Error updating inventory:", error);

            } finally {

                modifyButton.disabled = false;
                modifyButton.textContent = "Update Quantity";

            }

        });

    });

}