# NewsstandDB

NewsstandDB is a database-driven desktop application developed to manage the daily operations of a newspaper and magazine retailer. It provides an integrated system for managing customers, publications, subscriptions, payments, user permissions, and business reports.

## Project Purpose

The main purpose of NewsstandDB is to simplify and organize the operations of a newspaper and magazine retailer through a centralized management system.

The application aims to improve customer and subscription management, track payments, maintain data integrity, and provide meaningful business reports.

## Database Design

The database is built around four main tables:

| Table | Description |
|---|---|
| **Customers** | Stores customer information, including names and contact details. |
| **Publications** | Stores newspaper and magazine information, including publication details and prices. |
| **Subscriptions** | Manages customer subscriptions, including publication details, subscription periods, dates, and payment status. |
| **Users** | Stores application user accounts and their access permissions. |

**Additional Tables**

- `DeletedCustomerRecords`: Archives deleted customer records.
- `DeletedSubscriptionRecords`: Archives deleted subscription records.

**Database Implementation**

- Primary and foreign keys maintain relationships and referential integrity.
- SQL triggers automate subscription calculations and deletion-related operations.
- Stored procedures handle customer searches and business reports.
- Database-level constraints and rules help maintain data consistency.

Database relationship and schema diagrams are available in the `Docs` folder.

## Features

- **Customer Management:** Add, update, search, and delete customer records.
- **Subscription Management:** Create and manage subscriptions with 1, 3, 6, or 12-month periods.
- **Payment Tracking:** Monitor paid, unpaid, active, and cancelled subscriptions.
- **Database Automation:** Automatically calculate subscription end dates and total amounts using SQL triggers.
- **Data Archiving:** Preserve deleted customer and subscription records in dedicated archive tables.
- **User Authentication & Authorization:** Control access through user permissions for reading, inserting, updating, and deleting records.
- **Reporting:** Generate reports for active subscriptions, revenue, unpaid subscriptions, and customer searches.
- **CSV Import & Export:** Import and export customer records using CSV files.
- **Report Export:** Export reports to Excel and PDF formats.
- **Database Backup & Restore:** Perform database backup and restoration operations with administrator privileges.

## Technologies

| Category | Technologies |
|---|---|
| Programming Language | C# |
| Desktop Application | Windows Forms |
| Framework | .NET Framework 4.8 |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET (System.Data.SqlClient) |
| Database Development | T-SQL, Triggers, Stored Procedures |
| Development Tools | Visual Studio 2022, SQL Server Management Studio 22 |
| Database Modeling | draw.io |

## Project Structure

```text
NewsstandDatabase/
│
├── App/
│   ├── NewsstandApp/
│   │   ├── Forms
│   │   ├── Db.cs
│   │   ├── App.config
│   │   └── NewsstandApp.sln
│   │
│   └── SampleFiles/
│       └── customers_import.csv
│
├── Database/
│   ├── 01_CreateTables.sql
│   ├── 02_Subscriptions.sql
│   ├── 03_Customers.sql
│   ├── 04_Report1.sql
│   ├── 05_Report2.sql
│   └── 06_SampleData.sql
│
├── Docs/
│   ├── DemoQueries.sql
│   ├── NewsstandDB_ER.drawio
│   └── NewsstandDB_Schema.drawio
│
├── .gitignore
└── README.md
```

## Installation & Setup

### Prerequisites

- Windows
- Visual Studio 2022
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### 1. Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Execute the SQL scripts in the `Database` folder in numerical order, from `01` to `06`.
4. The scripts create the database, tables, relationships, triggers, stored procedures, reports, and sample data.

**Note:** The first script recreates the `NewsstandDB` database. Existing data in that database will be deleted.

### 2. Application Configuration

1. Open `App/NewsstandApp.sln` in Visual Studio 2022.
2. Open `App.config`.
3. Update the connection string if your SQL Server instance uses a different name.

Example connection string:

```xml
<connectionStrings>
    <add name="NewsstandDB"
         connectionString="Data Source=localhost\SQLEXPRESS;Initial Catalog=NewsstandDB;Integrated Security=True;TrustServerCertificate=True"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

### 3. Run the Application

1. Build the solution in Visual Studio.
2. Press `F5` to run the application.
3. Log in using the default administrator account.

**Default Login Credentials**

- Username: `Admin`
- Password: `Admin123`

## Limitations

- User passwords are currently stored as plain text. Password hashing is a planned security improvement.
- Publication records are managed directly through SQL Server; there is currently no dedicated publication management interface.

## License

This project is developed for educational and portfolio purposes.