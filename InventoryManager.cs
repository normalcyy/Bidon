using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    /// <summary>
    /// Manages the inventory of products.
    /// Uses List<Product> to store all products and provides methods for CRUD operations.
    /// </summary>
    public class InventoryManager
    {
        // Collection to store all products
        // Using List<T> as required - stores both base and derived class objects (Polymorphism)
        private List<Product> products;

        // Low stock threshold - can be configured
        private int lowStockThreshold;

        // Constructor - initializes the products list
        public InventoryManager(int lowStockThreshold = 5)
        {
            products = new List<Product>();
            this.lowStockThreshold = lowStockThreshold;
        }

        /// <summary>
        /// Adds a new product to the inventory.
        /// </summary>
        /// <param name="product">The product to add</param>
        public void AddProduct(Product product)
        {
            try
            {
                if (product == null)
                    throw new ArgumentNullException(nameof(product), "Product cannot be null.");

                products.Add(product);
                Console.WriteLine($"\n✓ Product '{product.Name}' added successfully with ID: {product.ProductId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error adding product: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Displays all products in the inventory.
        /// </summary>
        public void DisplayProducts()
        {
            try
            {
                if (products.Count == 0)
                {
                    Console.WriteLine("\n⚠ No products in inventory.");
                    return;
                }

                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine("INVENTORY - ALL PRODUCTS");
                Console.WriteLine(new string('=', 80));

                // Loop through all products and display them
                // Demonstrates polymorphism - each product type uses its own GetDisplayInfo() method
                foreach (Product product in products)
                {
                    Console.WriteLine(product.GetDisplayInfo());
                }

                Console.WriteLine(new string('=', 80));
                Console.WriteLine($"Total Products: {products.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error displaying products: {ex.Message}");
            }
        }

        /// <summary>
        /// Searches for a product by name (case-insensitive).
        /// </summary>
        /// <param name="productName">The name of the product to search for</param>
        /// <returns>The found product, or null if not found</returns>
        public Product SearchProduct(string productName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productName))
                    throw new ArgumentException("Product name cannot be empty.");

                // Search using LINQ - case-insensitive comparison
                Product foundProduct = products.FirstOrDefault(p => 
                    p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));

                if (foundProduct == null)
                {
                    Console.WriteLine($"\n⚠ Product '{productName}' not found in inventory.");
                    return null;
                }

                Console.WriteLine("\n" + new string('-', 80));
                Console.WriteLine("PRODUCT FOUND:");
                Console.WriteLine(new string('-', 80));
                Console.WriteLine(foundProduct.GetDisplayInfo());
                Console.WriteLine(new string('-', 80));

                return foundProduct;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error searching product: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Updates the stock quantity of a product.
        /// Can add or reduce stock with proper error handling.
        /// </summary>
        /// <param name="productId">The ID of the product to update</param>
        /// <param name="quantityChange">The amount to add (positive) or reduce (negative)</param>
        public void UpdateStock(int productId, int quantityChange)
        {
            try
            {
                // Find product by ID
                Product product = products.FirstOrDefault(p => p.ProductId == productId);

                if (product == null)
                {
                    throw new ArgumentException($"Product with ID {productId} not found.");
                }

                // Calculate new quantity
                int newQuantity = product.Quantity + quantityChange;

                // Validate new quantity
                if (newQuantity < 0)
                {
                    throw new InvalidOperationException(
                        $"Cannot reduce stock. Current quantity: {product.Quantity}, " +
                        $"Attempted change: {quantityChange}. Result would be negative.");
                }

                // Update quantity
                product.Quantity = newQuantity;

                string action = quantityChange > 0 ? "added" : "reduced";
                Console.WriteLine($"\n✓ Stock updated successfully!");
                Console.WriteLine($"  Product: {product.Name}");
                Console.WriteLine($"  {Math.Abs(quantityChange)} units {action}");
                Console.WriteLine($"  New quantity: {product.Quantity}");

                // Check for low stock after update
                if (product.IsLowStock(lowStockThreshold))
                {
                    Console.WriteLine($"\n⚠ WARNING: Low stock for '{product.Name}'! Current quantity: {product.Quantity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error updating stock: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes a product from the inventory by ID.
        /// </summary>
        /// <param name="productId">The ID of the product to delete</param>
        public void DeleteProduct(int productId)
        {
            try
            {
                // Find product by ID
                Product product = products.FirstOrDefault(p => p.ProductId == productId);

                if (product == null)
                {
                    throw new ArgumentException($"Product with ID {productId} not found.");
                }

                string productName = product.Name;
                products.Remove(product);
                Console.WriteLine($"\n✓ Product '{productName}' (ID: {productId}) deleted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error deleting product: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Checks and displays all products with low stock.
        /// </summary>
        public void CheckLowStock()
        {
            try
            {
                // Filter products with low stock using LINQ
                List<Product> lowStockProducts = products
                    .Where(p => p.IsLowStock(lowStockThreshold))
                    .ToList();

                if (lowStockProducts.Count == 0)
                {
                    Console.WriteLine($"\n✓ All products have sufficient stock (above {lowStockThreshold} units).");
                    return;
                }

                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine($"⚠ LOW STOCK ALERT (Below {lowStockThreshold} units)");
                Console.WriteLine(new string('=', 80));

                // Loop through low stock products
                foreach (Product product in lowStockProducts)
                {
                    Console.WriteLine($"⚠ {product.Name} - Current Quantity: {product.Quantity}");
                }

                Console.WriteLine(new string('=', 80));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error checking low stock: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the total number of products in inventory.
        /// </summary>
        public int GetProductCount()
        {
            return products.Count;
        }

        /// <summary>
        /// Gets a product by ID (helper method).
        /// </summary>
        public Product GetProductById(int productId)
        {
            return products.FirstOrDefault(p => p.ProductId == productId);
        }

        /// <summary>
        /// Gets all products in the inventory (for GUI display).
        /// </summary>
        /// <returns>List of all products</returns>
        public List<Product> GetAllProducts()
        {
            return new List<Product>(products); // Return a copy to prevent external modification
        }
    }
}

