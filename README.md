# PharmaNexus-Core 💊

A robust, web-based Pharmacy Management System built with **ASP.NET Core Razor Pages**. This application streamlines inventory control, supplier relationships, and customer management, featuring automated batch tracking for expiration dates.

## Key Features

### Inventory & Batch Management
* **Medicine Tracking:** Maintain a detailed catalog of medicines including scientific names, pricing, and dosage.
* **Batch Control:** Track specific stock batches with quantity and **expiration dates** to prevent stock wastage.
* **Real-time Stock:** View available quantities across different batches.

### Supplier Relations
* **Vendor Directory:** centralized database of suppliers with contact details (Email, Phone).
* **Seamless Integration:** Link medicines and batches directly to their specific suppliers for auditing.

### Customer CRM
* **Customer Profiles:** Manage customer registration and contact information.
* **History:** (Planned) Track purchase history and prescription logs.

## Technical Stack

* **Framework:** ASP.NET Core 6.0+ (Razor Pages)
* **ORM:** Entity Framework Core
* **Database:** SQL Server (LocalDB)
* **Frontend:** HTML5, CSS3, Bootstrap 5
* **Architecture:** Page Model (MVVM pattern adaptation for Razor Pages)

## Screenshots

| Dashboard | Inventory Batches |
|:---:|:---:|
| *[Insert your screenshot of Home Page here]* | *[Insert your screenshot of Batch List here]* |

| Add Supplier | Customer List |
|:---:|:---:|
| *[Insert your screenshot of Add Supplier here]* | *[Insert your screenshot of Customer List here]* |

## Getting Started

1.  **Clone the repository**
    ```bash
    git clone [https://github.com/NadeenMahmoud-DSAI/PharmaNexus-Core.git](https://github.com/NadeenMahmoud-DSAI/PharmaNexus-Core.git)
    ```
2.  **Update Database**
    Ensure you have SQL Server installed. Run the migrations to set up the schema:
    ```bash
    dotnet ef database update
    ```
3.  **Run the Application**
    ```bash
    dotnet run
    ```
4.  Navigate to `https://localhost:5001` in your browser.

## Future Improvements
* Implementation of Role-Based Authentication (Admin vs. Pharmacist).
* Dashboard analytics using Chart.js for sales trends.
* RESTful API endpoints for mobile app integration.

---
*Developed by [Nadeen Mahmoud](https://github.com/NadeenMahmoud-DSAI)*