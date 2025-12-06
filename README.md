# Smart Inventory Management System (SIMS)

A comprehensive C# console application for managing inventory with full OOP implementation.

## 📋 Features

- ✅ Add new products (name, category, price, quantity)
- ✅ Display all products
- ✅ Search products by name
- ✅ Update stock (add or reduce) with error handling
- ✅ Delete products
- ✅ Product categorization using inheritance
- ✅ Low stock notifications (when quantity < threshold)
- ✅ Exception handling for invalid inputs
- ✅ Automatic product ID generation using static counter

## 🏗️ Architecture

### Classes

- **Product** (Base Class)
  - Private fields with public properties (Encapsulation)
  - Static counter for automatic ID generation
  - Virtual methods for polymorphism

- **ElectronicProduct** (Derived Class)
  - Inherits from Product
  - Additional warranty period field

- **GroceryProduct** (Derived Class)
  - Inherits from Product
  - Additional expiry date field
  - Expiry date validation

- **InventoryManager**
  - Manages all inventory operations
  - Uses `List<Product>` for storage
  - Implements all CRUD operations

## 🎯 OOP Concepts Implemented

- ✅ Classes and Objects
- ✅ Encapsulation (private fields, public properties)
- ✅ Constructors (default and parameterized)
- ✅ Inheritance (base + derived classes)
- ✅ Polymorphism (virtual/override methods)
- ✅ Static fields
- ✅ Collections (List<T>)
- ✅ Loops (foreach, while)
- ✅ Exception handling (try-catch)

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code (optional)

### Running the Application

```bash
dotnet run
```

Or build and run:

```bash
dotnet build
dotnet bin/Debug/net8.0/ConsoleApp1.dll
```

## 📝 Usage

1. Run the application
2. Select an option from the main menu (1-7)
3. Follow the prompts to manage your inventory

### Menu Options

1. **Add New Product** - Add standard, electronic, or grocery products
2. **View All Products** - Display all products in inventory
3. **Search Product by Name** - Find a specific product
4. **Update Stock** - Add or reduce product quantity
5. **Delete Product** - Remove a product from inventory
6. **Check Low Stock Alert** - View products with low stock
7. **Exit** - Close the application

## 📁 Project Structure

```
ConsoleApp1/
├── Product.cs                 # Base product class
├── ElectronicProduct.cs       # Electronic product derived class
├── GroceryProduct.cs         # Grocery product derived class
├── InventoryManager.cs       # Inventory management class
├── Program.cs                # Main program with menu system
├── ConsoleApp1.csproj       # Project file
└── README.md                 # This file
```

## 🔧 Technologies Used

- C# (.NET 8.0)
- Object-Oriented Programming
- Console Application

## 📚 Future Improvements

- Data persistence (file I/O, database)
- GUI interface (WPF/WinForms)
- Web interface (ASP.NET Core)
- User authentication
- Reporting features
- Multi-location warehouse support

## 👤 Author

Created as a comprehensive OOP demonstration project.

## 📄 License

This project is open source and available for educational purposes.

