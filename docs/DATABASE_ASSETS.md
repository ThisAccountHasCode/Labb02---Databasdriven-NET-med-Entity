# Database assets

These SQL scripts and backups were copied from `Labb01 - The Bookstore` so this project can be set up using its existing database design.

## SQL script order

For a new database, run the scripts in this order:

1. `01_CreateDatabase.sql`
2. `02_CreateTables.sql`
3. `03_InsertDemoData.sql`
4. `04_CreateViews.sql` and `04b_CreateSalesView.sql`
5. `05_CreateProcedures.sql`
6. `test_two_authors.sql` (optional sample data)
7. `08_CompleteDemoData.sql`
8. `09_ExpandDemoData.sql`

Some scripts depend on the data created by earlier scripts and are not intended to be rerun against the same database. Review each script before execution if the target database already contains data.

The original `.bak` files are local-only and excluded from Git, so they are not available in a fresh clone. Use the SQL scripts above for a reproducible setup. If you have a local backup, you can restore it in SQL Server Management Studio instead.
