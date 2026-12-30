# Local database connection

The Labb 1 backup was restored to the `Bookstore_Labb1` database in SQL Server LocalDB.

Use this connection string from the project:

```text
Server=(localdb)\MSSQLLocalDB;Database=Bookstore_Labb1;Trusted_Connection=True;TrustServerCertificate=True
```

The original `Bookstore` database entry points to a missing data file. Use `Bookstore_Labb1` for the restored database.
