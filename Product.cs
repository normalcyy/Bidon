using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Base class for all products in the inventory system.
    /// Demonstrates encapsulation with private fields and public properties.
    /// </summary>
    public class Product
    {
        // Static counter for automatic product ID generation
        // This is shared across all Product instances
        private static int productIdCounter = 0;

        // Private fields - Encapsulation: data is protected from direct access
        private string name = string.Empty;
        private string category = string.Empty;
        private decimal price;
        private int quantity;

        // Public properties with getters and setters
        // This allows controlled access to private fields
        public int ProductId { get; private set; } // Auto-generated, read-only after creation

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.");
                name = value;
            }
        }

        public string Category
        {
            get { return category; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Category cannot be empty.");
                category = value;
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative.");
                price = value;
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative.");
                quantity = value;
            }
        }

        // Default constructor
        public Product()
        {
            // Increment static counter and assign unique ID
            productIdCounter++;
            ProductId = productIdCounter;
        }

        // Parameterized constructor
        // Initializes a product with all required information
        public Product(string name, string category, decimal price, int quantity)
        {
            // Increment static counter and assign unique ID
            productIdCounter++;
            ProductId = productIdCounter;

            // Use properties to set values (triggers validation)
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
        }

        // Virtual method - can be overridden in derived classes (Polymorphism)
        /// <summary>
        /// Displays product information in a formatted string.
        /// Derived classes can override this to add their own specific information.
        /// </summary>
        public virtual string GetDisplayInfo()
        {
            return $"ID: {ProductId} | Name: {Name} | Category: {Category} | Price: ${Price:F2} | Quantity: {Quantity}";
        }

        // Method to check if stock is low
        /// <summary>
        /// Checks if the product quantity is below the specified threshold.
        /// </summary>
        /// <param name="threshold">The minimum quantity threshold (default: 5)</param>
        /// <returns>True if quantity is below threshold, false otherwise</returns>
        public bool IsLowStock(int threshold = 5)
        {
            return Quantity < threshold;
        }
    }
}

