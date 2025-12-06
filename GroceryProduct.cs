using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Derived class representing grocery products.
    /// Demonstrates inheritance from Product base class.
    /// </summary>
    public class GroceryProduct : Product
    {
        // Additional field specific to grocery products
        private DateTime expiryDate;

        // Property for expiry date
        public DateTime ExpiryDate
        {
            get { return expiryDate; }
            set
            {
                if (value < DateTime.Now)
                    throw new ArgumentException("Expiry date cannot be in the past.");
                expiryDate = value;
            }
        }

        // Default constructor
        public GroceryProduct() : base()
        {
            // Calls base class constructor
            ExpiryDate = DateTime.Now.AddDays(30); // Default: 30 days from now
        }

        // Parameterized constructor
        // Inherits from Product and adds expiry date
        public GroceryProduct(string name, string category, decimal price, int quantity, DateTime expiryDate)
            : base(name, category, price, quantity) // Calls base class constructor
        {
            ExpiryDate = expiryDate;
        }

        // Override method - Polymorphism demonstration
        // This method overrides the base class GetDisplayInfo() method
        /// <summary>
        /// Overrides the base class method to include expiry date information.
        /// This demonstrates polymorphism - same method name, different behavior.
        /// </summary>
        public override string GetDisplayInfo()
        {
            return base.GetDisplayInfo() + $" | Expiry Date: {ExpiryDate:yyyy-MM-dd}";
        }

        // Additional method specific to grocery products
        /// <summary>
        /// Checks if the grocery product is expired or near expiry.
        /// </summary>
        /// <param name="daysBeforeExpiry">Number of days before expiry to consider as "near expiry"</param>
        /// <returns>True if expired or near expiry, false otherwise</returns>
        public bool IsExpiredOrNearExpiry(int daysBeforeExpiry = 7)
        {
            return ExpiryDate <= DateTime.Now.AddDays(daysBeforeExpiry);
        }
    }
}

