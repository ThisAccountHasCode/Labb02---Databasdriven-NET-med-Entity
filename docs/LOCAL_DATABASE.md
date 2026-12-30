# Local database connection

The app connects to the `Bookstore` database on SQL Server LocalDB. Create and populate it with the SQL scripts in `sql/`; see [DATABASE_ASSETS.md](DATABASE_ASSETS.md) for the order.

The app uses this connection string:

```text
Server=(localdb)\MSSQLLocalDB;Database=Bookstore;Trusted_Connection=True;TrustServerCertificate=True
```
