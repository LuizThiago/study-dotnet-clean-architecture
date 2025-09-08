## Store — Clean Architecture Study (ASP.NET Core, .NET 9)

This repository is a minimal, educational implementation of Clean Architecture using .NET 9, ASP.NET Core Minimal APIs, EF Core (SQL Server), and MediatR. It was created to study separation of concerns, testable application core, and typical patterns like Repository, Unit of Work, and Specification.

### Solution Structure

- `Store.Domain`: Enterprise business rules
  - Entities (`Product`), abstractions (`Entity`, `Result`, `Error`, `ISpecification`/`Specification`, `IUnitOfWork`), repository contracts
- `Store.Application`: Application business rules
  - Use cases with MediatR (`Products.Create`, `Products.GetById`) exposing Commands/Handlers/Responses
- `Store.Infrastructure`: Implementation details
  - EF Core `AppDbContext`, mappings (`ProductMap`), repositories (`ProductRepository`), `UnitOfWork`, DI wiring
- `Store.Api`: Presentation layer (Minimal API)
  - DI composition, configuration, HTTP endpoints, EF Core migrations

### Tech Stack

- .NET 9 SDK
- ASP.NET Core Minimal APIs
- MediatR 9
- Entity Framework Core 9 (SQL Server)

### Prerequisites

- .NET 9 SDK installed
- A SQL Server instance (Docker or local)
- Optional: `dotnet-ef` tool for local migrations

Install the EF Core CLI tool (optional):
```bash
dotnet tool install --global dotnet-ef
```

### Running SQL Server with Docker (dev)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=1q2w3e4r@#$" \
  -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

The default connection string is configured in `Store.Api/appsettings.json` as:
```
Server=localhost,1433;Database=StoreDb;User ID=sa;Password=1q2w3e4r@#$;Trusted_Connection=False; TrustServerCertificate=True;
```

Note: This is for local development only. Never use these credentials in production.

### Database Migrations

Migrations are placed under `Store.Api/Migrations` and the migrations assembly is configured to `Store.Api`.

- Apply database: 
```bash
dotnet ef database update --project Store.Api
```

- Create a new migration (example):
```bash
dotnet ef migrations add AddSomething --project Store.Api
```

### Build and Run

Using the CLI:
```bash
dotnet restore
dotnet build
dotnet run --project Store.Api
```

Launch profiles (Development) expose:
- HTTP: `http://localhost:5012`
- HTTPS: `https://localhost:7097`

### HTTP Endpoints

- GET `v1/products/{id}`
  - Retrieves a product by id (uses Specification pattern)
  - 200 OK: `{ id, title }`
  - 400 Bad Request: `{ code, message }` (when not found)

- POST `v1/products`
  - Creates a product
  - Request body: `{ "title": "Product title" }`
  - 200 OK: `{ message: "Product created successfully." }`
  - 400 Bad Request: `{ code, message }`

### Clean Architecture Notes

- Domain is independent of any external library and contains core models and policies.
- Application holds use case orchestration (MediatR), references Domain only.
- Infrastructure implements repositories, mappings, and data access via EF Core; it depends on Domain and is registered through DI.
- API composes everything and maps transport (HTTP) to use cases; it depends on Application, Domain, and Infrastructure.

Key patterns demonstrated:
- Repository + Unit of Work for persistence coordination
- Specification for querying (`GetProductByIdSpecification`)
- Result type for explicit success/failure flow (`Result<T>`, `Error`)

### Project Highlights

- Minimal API composition in `Store.Api/Program.cs`
- EF Core mapping in `Store.Infrastructure/Data/Mappings/ProductMap.cs`
- Use cases in `Store.Application/UseCases/Products/*`

### Development Tips

- Update the connection string in `Store.Api/appsettings.json` as needed for your environment.
- Use launch profiles in `Store.Api/Properties/launchSettings.json` to run on HTTP/HTTPS in Development.

### License

Educational purposes only. No license specified.

