using System;
using System.Globalization;

namespace ConsoleApp1
{
    /// <summary>
    /// Main program class for Smart Inventory Management System (SIMS).
    /// Provides a console-based menu interface for managing inventory.
    /// 
    /// FUTURE IMPROVEMENT SUGGESTIONS:
    /// =================================
    /// 1. Data Persistence:
    ///    - Add file I/O to save/load inventory from JSON/XML/CSV files
    ///    - Implement database integration (SQL Server, SQLite, etc.)
    ///    - Add auto-save functionality
    /// 
    /// 2. Enhanced Features:
    ///    - Add product barcode/ISBN support
    ///    - Implement product image storage
    ///    - Add supplier/vendor information
    ///    - Create sales/transaction history
    ///    - Add product reviews/ratings
    /// 
    /// 3. User Interface:
    ///    - Create a GUI using WPF or WinForms
    ///    - Add web interface using ASP.NET Core
    ///    - Implement better console formatting with colors
    ///    - Add pagination for large product lists
    /// 
    /// 4. Advanced Functionality:
    ///    - Add user authentication and authorization
    ///    - Implement role-based access control (Admin, Manager, Staff)
    ///    - Add reporting features (sales reports, stock reports)
    ///    - Implement automatic reorder suggestions
    ///    - Add price history tracking
    /// 
    /// 5. Code Improvements:
    ///    - Implement Repository Pattern for data access
    ///    - Add Unit Tests (xUnit, NUnit)
    ///    - Implement Dependency Injection
    ///    - Add logging framework (Serilog, NLog)
    ///    - Use async/await for file operations
    /// 
    /// 6. Business Logic:
    ///    - Add discount/promotion system
    ///    - Implement inventory valuation
    ///    - Add multi-location warehouse support
    ///    - Create product bundles/packages
    /// </summary>
    class Program
    {
        // Static field to hold the inventory manager instance
        private static InventoryManager inventoryManager = null!; // Initialized in Main method

        /// <summary>
        /// Main entry point of the application.
        /// </summary>
        static void Main(string[] args)
        {
            // Initialize the inventory manager with low stock threshold of 5
            inventoryManager = new InventoryManager(lowStockThreshold: 5);

            // Display welcome message
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     Smart Inventory Management System (SIMS)                   ║");
            Console.WriteLine("║     Welcome to Your Inventory Management Solution              ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();

            // Main menu loop - continues until user chooses to exit
            bool running = true;
            while (running)
            {
                try
                {
                    DisplayMainMenu();
                    string choice = Console.ReadLine();

                    // Switch-case statement to handle menu options
                    switch (choice)
                    {
                        case "1":
                            AddProductMenu();
                            break;
                        case "2":
                            inventoryManager.DisplayProducts();
                            break;
                        case "3":
                            SearchProductMenu();
                            break;
                        case "4":
                            UpdateStockMenu();
                            break;
                        case "5":
                            DeleteProductMenu();
                            break;
                        case "6":
                            inventoryManager.CheckLowStock();
                            break;
                        case "7":
                            running = false;
                            Console.WriteLine("\n✓ Thank you for using SIMS. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("\n⚠ Invalid choice. Please select a number between 1-7.");
                            break;
                    }

                    // Pause before showing menu again (except when exiting)
                    if (running)
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n✗ Unexpected error: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        /// <summary>
        /// Displays the main menu options.
        /// </summary>
        static void DisplayMainMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                         MAIN MENU                              ║");
            Console.WriteLine("╠════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  1. Add New Product                                            ║");
            Console.WriteLine("║  2. View All Products                                           ║");
            Console.WriteLine("║  3. Search Product by Name                                      ║");
            Console.WriteLine("║  4. Update Stock (Add/Reduce)                                  ║");
            Console.WriteLine("║  5. Delete Product                                              ║");
            Console.WriteLine("║  6. Check Low Stock Alert                                       ║");
            Console.WriteLine("║  7. Exit                                                        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
            Console.Write("\nSelect an option (1-7): ");
        }

        /// <summary>
        /// Menu for adding a new product with category selection.
        /// </summary>
        static void AddProductMenu()
        {
            try
            {
                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine("ADD NEW PRODUCT");
                Console.WriteLine(new string('=', 80));

                // Get product name
                Console.Write("Enter product name: ");
                string name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    throw new ArgumentException("Product name cannot be empty.");
                }

                // Get category
                Console.Write("Enter category: ");
                string category = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(category))
                {
                    throw new ArgumentException("Category cannot be empty.");
                }

                // Get price with validation
                Console.Write("Enter price: $");
                string priceInput = Console.ReadLine();
                if (!decimal.TryParse(priceInput, NumberStyles.Currency, CultureInfo.InvariantCulture, out decimal price))
                {
                    throw new FormatException("Invalid price format. Please enter a valid number.");
                }
                if (price < 0)
                {
                    throw new ArgumentException("Price cannot be negative.");
                }

                // Get quantity with validation
                Console.Write("Enter quantity: ");
                string quantityInput = Console.ReadLine();
                if (!int.TryParse(quantityInput, out int quantity))
                {
                    throw new FormatException("Invalid quantity format. Please enter a valid whole number.");
                }
                if (quantity < 0)
                {
                    throw new ArgumentException("Quantity cannot be negative.");
                }

                // Ask for product type (demonstrates inheritance and polymorphism)
                Console.WriteLine("\nProduct Type:");
                Console.WriteLine("  1. Standard Product");
                Console.WriteLine("  2. Electronic Product (with warranty)");
                Console.WriteLine("  3. Grocery Product (with expiry date)");
                Console.Write("Select product type (1-3): ");
                string typeChoice = Console.ReadLine();

                Product newProduct = null;

                // Create appropriate product type based on user choice
                switch (typeChoice)
                {
                    case "1":
                        // Create standard Product (base class)
                        newProduct = new Product(name, category, price, quantity);
                        break;

                    case "2":
                        // Create ElectronicProduct (derived class)
                        Console.Write("Enter warranty period (e.g., '2 Years', '6 Months'): ");
                        string warranty = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(warranty))
                            warranty = "1 Year";
                        newProduct = new ElectronicProduct(name, category, price, quantity, warranty);
                        break;

                    case "3":
                        // Create GroceryProduct (derived class)
                        Console.Write("Enter expiry date (yyyy-mm-dd): ");
                        string expiryInput = Console.ReadLine();
                        if (!DateTime.TryParse(expiryInput, out DateTime expiryDate))
                        {
                            throw new FormatException("Invalid date format. Please use yyyy-mm-dd format.");
                        }
                        newProduct = new GroceryProduct(name, category, price, quantity, expiryDate);
                        break;

                    default:
                        Console.WriteLine("⚠ Invalid product type. Creating standard product.");
                        newProduct = new Product(name, category, price, quantity);
                        break;
                }

                // Add product to inventory
                inventoryManager.AddProduct(newProduct);

                // Check for low stock immediately after adding
                if (newProduct.IsLowStock())
                {
                    Console.WriteLine($"\n⚠ WARNING: Low stock for '{newProduct.Name}'! Current quantity: {newProduct.Quantity}");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"\n✗ Format Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n✗ Invalid Input: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error adding product: {ex.Message}");
            }
        }

        /// <summary>
        /// Menu for searching a product by name.
        /// </summary>
        static void SearchProductMenu()
        {
            try
            {
                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine("SEARCH PRODUCT");
                Console.WriteLine(new string('=', 80));

                Console.Write("Enter product name to search: ");
                string searchName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(searchName))
                {
                    Console.WriteLine("\n⚠ Product name cannot be empty.");
                    return;
                }

                Product foundProduct = inventoryManager.SearchProduct(searchName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error searching product: {ex.Message}");
            }
        }

        /// <summary>
        /// Menu for updating product stock (add or reduce).
        /// </summary>
        static void UpdateStockMenu()
        {
            try
            {
                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine("UPDATE STOCK");
                Console.WriteLine(new string('=', 80));

                // First, display all products so user can see IDs
                inventoryManager.DisplayProducts();

                if (inventoryManager.GetProductCount() == 0)
                {
                    Console.WriteLine("\n⚠ No products available to update.");
                    return;
                }

                // Get product ID
                Console.Write("\nEnter product ID to update: ");
                string idInput = Console.ReadLine();
                if (!int.TryParse(idInput, out int productId))
                {
                    throw new FormatException("Invalid product ID format. Please enter a valid number.");
                }

                // Verify product exists
                Product product = inventoryManager.GetProductById(productId);
                if (product == null)
                {
                    throw new ArgumentException($"Product with ID {productId} not found.");
                }

                Console.WriteLine($"\nCurrent stock for '{product.Name}': {product.Quantity}");

                // Get quantity change
                Console.Write("Enter quantity change (positive to add, negative to reduce): ");
                string changeInput = Console.ReadLine();
                if (!int.TryParse(changeInput, out int quantityChange))
                {
                    throw new FormatException("Invalid quantity format. Please enter a valid whole number.");
                }

                if (quantityChange == 0)
                {
                    Console.WriteLine("\n⚠ No change made. Quantity change is zero.");
                    return;
                }

                // Update stock
                inventoryManager.UpdateStock(productId, quantityChange);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"\n✗ Format Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n✗ Invalid Input: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\n✗ Operation Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error updating stock: {ex.Message}");
            }
        }

        /// <summary>
        /// Menu for deleting a product.
        /// </summary>
        static void DeleteProductMenu()
        {
            try
            {
                Console.WriteLine("\n" + new string('=', 80));
                Console.WriteLine("DELETE PRODUCT");
                Console.WriteLine(new string('=', 80));

                // First, display all products so user can see IDs
                inventoryManager.DisplayProducts();

                if (inventoryManager.GetProductCount() == 0)
                {
                    Console.WriteLine("\n⚠ No products available to delete.");
                    return;
                }

                // Get product ID
                Console.Write("\nEnter product ID to delete: ");
                string idInput = Console.ReadLine();
                if (!int.TryParse(idInput, out int productId))
                {
                    throw new FormatException("Invalid product ID format. Please enter a valid number.");
                }

                // Confirm deletion
                Product product = inventoryManager.GetProductById(productId);
                if (product == null)
                {
                    throw new ArgumentException($"Product with ID {productId} not found.");
                }

                Console.WriteLine($"\n⚠ Are you sure you want to delete '{product.Name}' (ID: {productId})?");
                Console.Write("Type 'yes' to confirm: ");
                string confirmation = Console.ReadLine();

                if (confirmation?.ToLower() == "yes")
                {
                    inventoryManager.DeleteProduct(productId);
                }
                else
                {
                    Console.WriteLine("\n✗ Deletion cancelled.");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"\n✗ Format Error: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\n✗ Invalid Input: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error deleting product: {ex.Message}");
            }
        }
    }
}
