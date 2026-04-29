# Employee Management System

A robust desktop application developed in C# (Windows Forms) that interfaces seamlessly with a Microsoft SQL Server database. This system is designed to streamline administrative tasks by providing a user-friendly interface for managing personnel data.

## 🚀 Key Features
* **Full CRUD Operations:** Create, Read, Update, and Delete employee records instantly.
* **Database Integration:** Secure and efficient data storage using Microsoft SQL Server.
* **Intuitive UI:** Clean, responsive, and easy-to-use desktop interface for quick data entry.
* **Data Grid View:** Displays employee information in an organized, sortable table format.

## 💻 Tech Stack
* **Language:** C#
* **Framework:** .NET (Windows Forms)
* **Database:** Microsoft SQL Server
* **IDE:** Visual Studio

## 🛠️ How to Set Up and Run

### 1. Database Setup
To run this application locally, you will need to set up the SQL Server database:
1. Open SQL Server Management Studio (SSMS).
2. Create a new database for the employee system.
3. Execute the SQL script (if provided) to create the necessary tables, or manually create a table with columns matching the data inputs in the application (e.g., ID, Name, Department, Salary).

### 2. Configure the Connection String
You must update the database connection string so the app knows where to find your local SQL server.
1. Open the project in Visual Studio by clicking the `EmployeeManagment.sln` file.
2. Locate the database connection string within the code (check `Form1.cs`, `EmployeeInfo.cs`, or `App.config`).
3. Change the `Data Source` to your local SQL Server instance name.

### 3. Build and Run
1. In Visual Studio, click **Build > Build Solution** to restore any dependencies.
2. Click **Start (F5)** to launch the application.

## 📂 Repository Structure
* `.sln` and `.csproj`: Visual Studio solution and project files.
* `.cs`: Core C# logic and Windows Forms code behind files.
* `.Designer.cs` & `.resx`: Auto-generated UI layout and resource files for the desktop forms.
