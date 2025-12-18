# Supply Management System

A robust **Windows Forms (.NET)** desktop application designed to streamline supply chain operations, track inventory levels, and manage procurement documentation, this project is a branch from another bigger project which serve as Final Project in University

## 📁 Project Structure

The project follows a modular structure to separate the User Interface from the Business Logic:

| File Name | Category | Description |
| --- | --- | --- |
| **`Program.cs`** | Entry Point | The main starting point of the application. |
| **`Form1.cs`** | Dashboard | The primary UI container and navigation hub. |
| **`Logic.cs`** | Business Logic | Handles calculations, data validation, and core algorithms. |
| **`ListSP.cs`** | Inventory | Manages the product catalog (Add, Edit, Delete, View). |
| **`HoaDonNhap.cs`** | Procurement | Processes import invoices and supplier transactions. |
| **`LogNhapXuat.cs`** | Audit Trail | Records and displays historical import/export logs for tracking. |
| **`SupplyManagement.csproj`** | Configuration | Project metadata, dependencies, and build settings. |

---

## ✨ Key Features

* **Product Management:** Maintain a detailed database of products including stock levels and pricing.
* **Invoice Processing:** Systematic handling of import invoices to ensure accurate inventory updates.
* **Transaction Logs:** A dedicated logging system to track every movement (In/Out) within the warehouse for auditing purposes.
* **Clean Architecture:** Separation of concerns using `Logic.cs` to keep the UI code manageable and testable.

---

## 🚀 Getting Started

### Prerequisites

* **Visual Studio** (2019 or 2022 recommended).
* **.NET Framework** (Ensure the version matches the `.csproj` settings).
* **SQL Server** (LocalDB or Express).

### Installation & Setup

1. **Clone the repository:**
```bash
git clone https://github.com/your-username/supply-management.git

```


2. **Database Configuration:**
* Open the project in Visual Studio.
* Navigate to `Models/MiniStoreContext.cs`.
* Locate the `OnConfiguring` method and update the connection string with your SQL Server Instance name:
```csharp
optionsBuilder.UseSqlServer("Server=<YOUR_SERVER_NAME>;Database=QL_SIEUTHIMINI_TIEMTAPHOA;Trusted_Connection=True;TrustServerCertificate=True");

```


* **Note:** Ensure you have attached or executed the database script in your SQL Server Management Studio (SSMS) before running the app.
* You can also use the Visual Studio **Server Explorer** (`Tools > Connect to Database`) to verify your connection.


3. **Restore Dependencies:**
Visual Studio should automatically restore any missing NuGet packages (Entity Framework, etc.) upon opening.
4. **Run the Application:**
Press `F5` or click the **Start** button to compile and launch the system.

---
                
## 🛠 Technology Stack

* **Language:** C#
* **Framework:** .NET WinForms
* **ORM:** Entity Framework Core (SQL Server)
* **IDE:** Visual Studio
* **Resource Management:** `.resx` files for UI localization.
