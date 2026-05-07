# Community API

A RESTful ASP.NET Core 8 Web API for a community platform that supports users, blog posts, comments, and categories. Built with Dapper for lightweight data access against a SQL Server database.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| ORM / Data Access | Dapper 2.1.35 |
| Database | SQL Server |
| DB Client | Microsoft.Data.SqlClient 5.2.2 |
| API Docs | Swagger / Swashbuckle 7.1.0 |

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (local or remote instance)
- Visual Studio 2022+ or VS Code with C# extension

---

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd Community
```

### 2. Configure the database connection

Open `appsettings.json` and update the connection string to point to your SQL Server instance:

```json
"ConnectionStrings": {
  "Community": "Data Source=localhost;Initial Catalog=Community;Integrated Security=SSPI;TrustServerCertificate=True;"
}
```

> For local development, you can also override this in `appsettings.Development.json`.

### 3. Set up the database

Create a database named `Community` on your SQL Server instance and run any required schema migration scripts.

### 4. Run the application

```bash
dotnet run
```

The API will start and Swagger UI will be available at:

```
https://localhost:<port>/swagger
```

---

## Project Structure

```
Community/
├── Repository/
│   ├── CommunityContext.cs        # Dapper DB connection context
│   ├── Interfaces/
│   │   ├── IUser.cs
│   │   ├── IBlogPost.cs
│   │   ├── IComment.cs
│   │   ├── ICategory.cs
│   │   └── ICommunityContext.cs
│   └── Repos/
│       ├── UserRepo.cs
│       ├── BlogpostRepo.cs
│       ├── CommentRepo.cs
│       └── CategoryRepo.cs
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── Community.csproj
```

---

## Domain Overview

| Entity | Description |
|---|---|
| **User** | Community members who can create posts and comments |
| **BlogPost** | Articles or posts authored by users |
| **Comment** | Responses to blog posts |
| **Category** | Tags or categories that organise blog posts |

---

## Dependencies

| Package | Version | Purpose |
|---|---|---|
| `Dapper` | 2.1.35 | Micro-ORM for SQL queries |
| `Microsoft.Data.SqlClient` | 5.2.2 | SQL Server connectivity |
| `Swashbuckle.AspNetCore` | 7.1.0 | Swagger / OpenAPI docs |
