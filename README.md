# 🚗 Car Gallery Management System

This project is a modern web application developed using **ASP.NET Core MVC (.NET 8)**. It allows users to manage a car inventory with Create, Read, Update, and Delete (CRUD) operations.

## 🛠 Technologies & Architecture

* **Platform:** .NET 8.0
* **Framework:** ASP.NET Core MVC
* **Database:** SQLite (Code-First with Entity Framework Core)
* **Design Pattern:** Repository Design Pattern (Interface & Dependency Injection)
* **IDE:** Visual Studio Code

## 🚀 Key Features

* **Repository Pattern:** Implemented `Interface` structure to separate the Data Access Layer from the Controller, ensuring loose coupling and clean architecture.
* **CRUD Operations:** Full capability to add, view, edit, and delete cars.
* **Data Validation:** Server-side validation using Data Annotations (e.g., Engine capacity range, Required fields).
* **Persistent Storage:** Data is stored permanently using SQLite.

## 📦 How to Run

To run this project locally:

1.  Clone the repository.
2.  Navigate to the project folder in the terminal.
3.  Restore dependencies: `dotnet restore`
4.  Update/Create database: `dotnet ef database update`
5.  Run the application: `dotnet run`
