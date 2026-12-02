# oocak-aspnet

A step-by-step migration of a Node.js/Express backend to ASP.NET Core (C#) using Entity Framework Core and SQL Server.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

## How to Run the App

### 1. Start the Database

Run SQL Server in a Docker container (this only needs to be done once, then you can just use `docker start sqlserver`):

```bash
docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=YourStrong!Passw0rd' -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Update the Database

Apply the Entity Framework migrations to create the tables inside Docker:

```bash
dotnet ef database update
```

### 3. Run the API

Start the ASP.NET Core server on port 3000:

```bash
dotnet build
dotnet run --urls "http://localhost:3000"
### 4. Test the API
Open http://localhost:3000/swagger in your browser to test the API routes (like the Blog Likes endpoints).
```

### 4. Test the API

Open http://localhost:3000/swagger in your browser to test the API routes (like the Blog Likes endpoints).
