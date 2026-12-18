/* Get products from database function */
async function getProducts() {

    try {

        const response = await fetch('/api/products');

        if (!response.ok) {
            throw new Error("Failed to retrieve products");
        }

        const products = await response.json();

        let output = "";

        products.forEach(product => {

            output += `
                <div class="product-card">
                    <p>ID: ${product.productId}</p>
                    <p>Name: ${product.productName}</p>
                    <p>Price: RM ${product.price}</p>
                </div>
            `;

        });

        document.getElementById("productList").innerHTML = output;

    }
    catch (error) {

        console.error("Error:", error);

    }

}
