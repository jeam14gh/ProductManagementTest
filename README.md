# Product Management Test - ASP.NET Core + SQL Server + Docker

Technical assessment implemented with ASP.NET Core MVC, Web API, C#, SQL Server, Stored Procedures and external API consumption.

## 1. What this project demonstrates

- Product CRUD using SQL Server Stored Procedures for every data operation.
- ASP.NET Core MVC interface for managing products.
- REST API for the same Product use case.
- Repository + Service layers and Dependency Injection.
- DTOs separated from persistence/domain models.
- `Result<T>` for expected business/application outcomes.
- Global exception handling with RFC 7807 `ProblemDetails`.
- Centralized SQL exception handling through `DataAccessException`.
- Strongly typed configuration with `IOptions` and startup validation.
- Server-side pagination using SQL Server `OFFSET/FETCH` and a Stored Procedure.
- `IHttpClientFactory` integration with Open-Meteo for a real weather use case.
- Docker Compose with SQL Server, automatic database initialization and the ASP.NET Core application.

## 2. Architecture

```text
Browser / Postman
       |
       +--------------------+
       |                    |
       v                    v
  MVC Controller       Web API Controller
       |                    |
       +---------+----------+
                 |
                 v
          IProductService
                 |
                 v
          ProductService
                 |
                 v
        IProductRepository
                 |
                 v
        Microsoft.Data.SqlClient
                 |
                 v
          Stored Procedures
                 |
                 v
             SQL Server
```

The MVC and API layers share the same service and repository. CRUD logic is not duplicated.

## 3. Docker architecture

```text
                 docker compose
                      |
          +-----------+-----------+
          |                       |
          v                       v
 product-management-sqlserver   product-management-web
          |                       |
          |                  ASP.NET Core
          |                       |
          |                    Port 8080
          |
          +-- starts SQL Server
          +-- waits for sqlcmd
          +-- executes Database/01_CreateDatabase.sql
          +-- marks initialization complete
```

The database is created **inside the SQL Server container**. There is no separate `mssql-tools18` container. Current Microsoft SQL Server 2022 container images include the `mssql-tools18` package and expose `sqlcmd` under `/opt/mssql-tools18/bin`. citeturn0search0turn0search3

The custom database image starts SQL Server, waits until `sqlcmd` can connect, executes:

```text
Database/01_CreateDatabase.sql
```

and only then marks the SQL Server container as healthy. ASP.NET Core depends on that healthcheck, so the application starts after the database and Stored Procedures are ready.

That script creates:

- `ProductManagementDb`
- `Products`
- `Product_GetPaged`
- `Product_GetById`
- `Product_Create`
- `Product_Update`
- `Product_Delete`

It also inserts two sample products when the table is empty.

## 4. Requirements

For the Docker setup you only need:

- Docker Desktop
- Docker Compose v2 (included with current Docker Desktop)
- Git

You do **not** need to install SQL Server or .NET 8 locally when running the complete stack with Docker.

## 5. Run the complete project with Docker

### Step 1 - Clone the repository

```bash
git clone https://github.com/YOUR_USER/YOUR_REPOSITORY.git
cd ProductManagementTest
```

### Step 2 - Create the environment file

Windows PowerShell:

```powershell
Copy-Item .env.example .env
```

Git Bash / Linux / macOS:

```bash
cp .env.example .env
```

Open `.env` and change the password if desired:

```env
MSSQL_SA_PASSWORD=Jhones!42026
```

Use a SQL Server-compatible strong password containing uppercase, lowercase, number and special character.

Do not commit `.env`. It is ignored by `.gitignore`.

### Step 3 - Build and start everything

```bash
docker compose up --build
```

Docker will start the services in this order:

```text
1. SQL Server container starts
2. SQL Server waits for connections
3. `sqlcmd` executes `Database/01_CreateDatabase.sql` inside the SQL Server container
4. SQL Server becomes healthy
5. ASP.NET Core starts
```

There is no separate `database-init` service. This avoids depending on a nonexistent `mcr.microsoft.com/mssql-tools18:latest` image tag.

### Step 4 - Open the application

Open:

```text
http://localhost:8080
```

Products MVC:

```text
http://localhost:8080/Products
```

Weather MVC:

```text
http://localhost:8080/Weather
```

Products API:

```text
http://localhost:8080/api/products
```

## 6. Verify the containers

Run:

```bash
docker compose ps
```

Expected services:

```text
product-management-sqlserver
product-management-database-init
product-management-web
```

`database-init` is a one-shot container, so its final state should be `Exited (0)` after successfully creating the database.

Check application logs:

```bash
docker compose logs -f web
```

Check database initialization logs:

```bash
docker compose logs database-init
```

## 7. Test SQL Server from the container

The SQL Server port is exposed on the host as:

```text
localhost:1433
```

The application does **not** connect to `localhost` when running in Docker. It connects to the Docker Compose service name:

```text
Server=sqlserver,1433
```

This distinction is important:

```text
Host machine:
localhost:1433

Docker network:
sqlserver:1433
```

## 8. Reset the database completely

Because SQL Server uses a Docker volume, stopping containers does not delete the database.

To stop the stack:

```bash
docker compose down
```

To stop the stack and delete the SQL Server volume:

```bash
docker compose down -v
```

Then start again:

```bash
docker compose up --build
```

This recreates `ProductManagementDb` from `Database/01_CreateDatabase.sql`.

## 9. API endpoints

### Get products

```http
GET /api/products?page=1&pageSize=10
```

### Get product

```http
GET /api/products/1
```

### Create product

```http
POST /api/products
Content-Type: application/json
```

```json
{
  "name": "Monitor",
  "description": "27 inch monitor",
  "price": 1200.00
}
```

### Update product

```http
PUT /api/products/1
Content-Type: application/json
```

```json
{
  "name": "Updated Monitor",
  "description": "27 inch 4K monitor",
  "price": 1500.00
}
```

### Delete product

```http
DELETE /api/products/1
```

## 10. Pagination

Pagination is performed by SQL Server, not in memory.

Example:

```http
GET /api/products?page=2&pageSize=10
```

The Stored Procedure `dbo.Product_GetPaged` returns the requested page and the total number of records.

The API response has the following structure:

```json
{
  "items": [],
  "pageNumber": 2,
  "pageSize": 10,
  "totalItems": 25,
  "totalPages": 3
}
```

The maximum page size is 100.

## 11. Weather API

The project consumes Open-Meteo without requiring an API key.

Open:

```text
http://localhost:8080/Weather
```

Enter a city such as:

```text
Medellin
```

The application first uses the Open-Meteo geocoding endpoint to obtain coordinates and then requests the current weather forecast.

The HTTP client is registered through `IHttpClientFactory`.

## 12. Global error handling

Unhandled exceptions are processed by:

```text
Middleware/GlobalExceptionMiddleware.cs
```

SQL exceptions are converted by the repository layer into:

```text
DataAccessException
```

The middleware then returns a controlled `ProblemDetails` response instead of exposing internal stack traces or SQL details.

## 13. Strongly typed configuration

The SQL configuration is represented by:

```text
Options/SqlServerOptions.cs
```

and registered with:

```csharp
AddOptions<SqlServerOptions>()
    .Bind(...)
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

For Docker, the environment variable:

```text
SqlServer__ConnectionString
```

overrides the local JSON configuration.

## 14. Run without Docker

Docker is the recommended way to evaluate this repository because it creates SQL Server and the database automatically.

If you want to run only the ASP.NET Core application locally, you need:

- .NET 8 SDK
- SQL Server running locally

Execute `Database/01_CreateDatabase.sql` against your local SQL Server and configure the connection string in `appsettings.json` or User Secrets.

Then:

```bash
dotnet restore
dotnet build
dotnet run
```

## 15. Useful Docker commands

Start in background:

```bash
docker compose up -d --build
```

Stop:

```bash
docker compose down
```

View all logs:

```bash
docker compose logs -f
```

View SQL Server/database initialization logs:

```bash
docker compose logs -f sqlserver
```

View only web logs:

```bash
docker compose logs -f web
```

Restart the web application:

```bash
docker compose restart web
```

Rebuild only the application image:

```bash
docker compose build web
docker compose up -d web
```

## 16. Important security notes

- `.env` is ignored by Git.
- Never commit production passwords.
- The SQL Server password is injected through Docker environment variables.
- SQL exceptions are logged server-side but their internal details are not returned to API clients.
- `TrustServerCertificate=True` is acceptable for this local assessment setup; production environments should use an appropriate certificate strategy.

## 17. Git workflow for the assessment

After verifying the project locally:

```bash
git init
git add .
git commit -m "feat: implement product management assessment"
git branch -M main
git remote add origin https://github.com/YOUR_USER/YOUR_REPOSITORY.git
git push -u origin main
```

Before pushing, verify that `.env` is not staged:

```bash
git status
```

## 18. Assessment checklist

- [x] ASP.NET Core MVC
- [x] ASP.NET Core Web API
- [x] C#
- [x] SQL Server
- [x] Stored Procedures for CRUD
- [x] Database creation script
- [x] Dockerized SQL Server
- [x] Automatic database initialization from Docker
- [x] Dockerized ASP.NET Core application
- [x] DTOs
- [x] Repository pattern
- [x] Service layer
- [x] Dependency Injection
- [x] Global exception handling
- [x] SQL exception handling
- [x] Strongly typed configuration
- [x] Pagination
- [x] External API consumption
- [x] README
- [x] Git-ready structure
