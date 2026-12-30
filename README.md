# Bookstore Admin

A small C# console app for the Labb 2 bookstore assignment. It uses Entity Framework Core to read and update the bookstore database from Labb 1.

## Features

- View each store's books and stock counts.
- Add copies of a catalog book to a store.
- Remove copies from a store. Removing the last copies deletes that store's inventory record.

## Requirements

- .NET 10 SDK
- SQL Server LocalDB
- SQL Server Management Studio (SSMS), or another SQL tool, to set up the database

After cloning the parent `CSharp-ITHS` repository, enter this project folder before running the commands below:

```powershell
cd "Labb02 - Databasdriven NET med Entity"
```

## Set up the database

The app connects to a LocalDB database named `Bookstore`. In SSMS, connect to `(localdb)\MSSQLLocalDB` and run the SQL scripts in this order:

1. `sql/01_CreateDatabase.sql`
2. Select `Bookstore` as the database, then run `sql/02_CreateTables.sql`, `sql/03_InsertDemoData.sql`, `sql/04_CreateViews.sql`, `sql/04b_CreateSalesView.sql`, and `sql/05_CreateProcedures.sql`.
3. Optionally run `sql/test_two_authors.sql`, then run `sql/08_CompleteDemoData.sql` and `sql/09_ExpandDemoData.sql`.

These scripts are for a new database and should not be run again against an already populated one. See [docs/DATABASE_ASSETS.md](docs/DATABASE_ASSETS.md) for details.

## Run the app

From this project folder:

```powershell
dotnet restore src/bookstore-admin/Bookstore.Admin.csproj
dotnet run --project src/bookstore-admin/Bookstore.Admin.csproj
```

Use the console menu to view inventory, add copies, or remove copies. To try the CRUD flow, remove all copies of a book from a store, add that book back, remove some copies, and view the updated inventory.
