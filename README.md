# C# LINQ Mini Project — Inventory System

This is a **C# console project** demonstrating the use of **LINQ**, **enums**, **static properties**, and **object-oriented programming** concepts.

The project simulates a small **inventory system** for products.

---

## Features

- `Product` class with:
  - Name
  - Price
  - Quantity
  - Category (enum: Electronics, Accessories, Furniture)
- Static property to track total products
- LINQ usage:
  - `Count` → products in/out of stock
  - `Where` → filter by category
  - `Sum` → total inventory value
  - `FirstOrDefault` → first expensive product
  - `Any` → check if cheap product exists

---

## How to Run

1. Clone the repository:

```bash
git clone https://github.com/Ramashiya/csharp-linq-project.git
Open the project in Visual Studio or VS Code
Build and run the project
View console output for inventory details

  Example OutPut:

Products in Stock: 5
Products out of Stock: 1
Electronic Products:
- Laptop, Price: 1500, Quantity: 5
- Smartphone, Price: 5000, Quantity: 2
- Monitor, Price: 2500, Quantity: 6
First Product over 10000: None
Any product less than 500? True
Total Inventory Value: 54000
Total Product objects: 6
