using System;

namespace ConsoleApp1
{
    /// <summary>
    /// Derived class representing electronic products.
    /// Demonstrates inheritance from Product base class.
    /// </summary>
    public class ElectronicProduct : Product
    {
        // Additional field specific to electronic products
        private string warrantyPeriod = string.Empty;

        // Property for warranty period
        public string WarrantyPeriod
        {
            get { return warrantyPeriod; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Warranty period cannot be empty.");
                warrantyPeriod = value;
            }
        }

        // Default constructor
        public ElectronicProduct() : base()
        {
            // Calls base class constructor
            WarrantyPeriod = "1 Year";
        }

        // Parameterized constructor
        // Inherits from Product and adds warranty period
        public ElectronicProduct(string name, string category, decimal price, int quantity, string warrantyPeriod)
            : base(name, category, price, quantity) // Calls base class constructor
        {
            WarrantyPeriod = warrantyPeriod;
        }

        // Override method - Polymorphism demonstration
        // This method overrides the base class GetDisplayInfo() method
        /// <summary>
        /// Overrides the base class method to include warranty information.
        /// This demonstrates polymorphism - same method name, different behavior.
        /// </summary>
        public override string GetDisplayInfo()
        {
            return base.GetDisplayInfo() + $" | Warranty: {WarrantyPeriod}";
        }
    }
}

