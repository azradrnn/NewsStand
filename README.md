# NewsstandDatabase


A database for keeping subscription records at a newspaper and magazine newsstand.

The database is built with SQL Server. The desktop program is a Windows Forms app written in C# (.NET Framework 4.8).

What the program does:

Add, change and delete customers. Customers can also be imported from a CSV file and exported to one.

Create subscriptions for a customer, mark them as paid, cancel them or delete them.

Run five reports and save them as Excel or PDF files.

Manage users. The Admin user decides who can read, add, change or delete.

Back up the database and restore it from the main menu.


When a customer or a subscription is deleted, a copy of it is kept in a separate table.



Folders

Database - SQL scripts for the database, tables, triggers, procedures and sample data

App - the Visual Studio solution and the program

App/SampleFiles - a sample CSV file for importing customers

Docs - the ER diagram and the schema (open them with app.diagrams.net)

Setting up the database



Install SQL Server and SQL Server Management Studio (SSMS). Then run the scripts in the Database folder in this order:



01_CreateTables.sql - creates the database and the tables

02_Subscriptions.sql

03_Customers.sql

04_Report1.sql

05_Report2.sql

06_SampleData.sql - sample data. Run it last, because it uses the triggers.



If you run 01 again, run all the other scripts again too.


Running the program

Open App/NewsstandApp.sln in Visual Studio 2022. You need the ".NET desktop development" workload.

If your SQL Server name is not localhost\SQLEXPRESS, change Data Source in App/NewsstandApp/App.config.

Press F5.


Sample users:


Admin / Admin123 - full access

selda, kerem, stajyer / 1234

Notes

Reports are saved as .xlsx or .pdf. Saving as PDF uses the "Microsoft Print to PDF" printer of Windows.

CSV files use ; between the values. The first line is the header. Rows with errors are skipped and counted.

Backup writes NewsstandDB.bak to the backup folder of SQL Server. Restore reads the same file.


