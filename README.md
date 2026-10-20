# BookHaven

Bookstore management system (admin dashboard), built as a learning project.

## Current status

- **Frontend** (React, TypeScript, Vite, Tailwind CSS, Lucide): dashboard layout, English/Khmer switcher, KPI cards, sales chart, recent sales table, and inventory panel. **All dashboard data is still sample data**; it is not connected to the API yet.
- **Backend** (ASP.NET Core Web API on .NET 10, Entity Framework Core 10, MySQL 8.4): health endpoints and a books API (list with search and paging, get, create, update with version check, delete), with automated tests.
- **Not built yet:** authentication, inventory movements, purchases, sales, customers, reports.
- Khmer translations have not yet been reviewed by a Khmer speaker.

## Requirements

- Node.js, npm, Git
- .NET 10 SDK
- MySQL Server 8.4 LTS, listening on localhost only

## Run the frontend

```powershell
cd frontend
npm install
npm run dev
```

Open the address Vite prints (usually http://localhost:5173/). Run frontend checks with `npm run lint` and `npm run build`.

## Set up the databases

Never commit passwords. Connection strings live in .NET user-secrets, outside the repository.

1. As a MySQL admin, create a development database and an account limited to it:

```sql
CREATE DATABASE bookhaven CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER 'bookhaven_app'@'127.0.0.1' IDENTIFIED BY '<strong password>';
GRANT ALL PRIVILEGES ON bookhaven.* TO 'bookhaven_app'@'127.0.0.1';
```

2. Create a **separate** test database and account. The test database name must end in `_test`; the tests refuse to run otherwise because they delete data:

```sql
CREATE DATABASE bookhaven_test CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
CREATE USER 'bookhaven_test_app'@'127.0.0.1' IDENTIFIED BY '<another strong password>';
GRANT ALL PRIVILEGES ON bookhaven_test.* TO 'bookhaven_test_app'@'127.0.0.1';
```

3. Initialize user-secrets for either project if needed, then use this PowerShell helper to enter each password at a hidden prompt and save the connection string. Run it from the repository root:

```powershell
function Set-BookHavenConnectionSecret($name, $project, $database, $user) {
    $securePassword = Read-Host "Password for $user" -AsSecureString
    $passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
    try {
        $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)
        $connection = "Server=127.0.0.1;Port=3306;Database=$database;User ID=$user;Password=" + $password + ";"
        dotnet user-secrets set $name $connection --project $project | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to save user-secret $name."
        }
    }
    finally {
        [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer)
        Remove-Variable password, connection, securePassword -ErrorAction SilentlyContinue
    }
}

Set-BookHavenConnectionSecret "ConnectionStrings:BookHavenDb" "backend/src/BookHaven.Api" "bookhaven" "bookhaven_app"
Set-BookHavenConnectionSecret "ConnectionStrings:BookHavenTestDb" "backend/tests/BookHaven.Api.Tests" "bookhaven_test" "bookhaven_test_app"
Remove-Item Function:\Set-BookHavenConnectionSecret
```

4. Create the development tables by applying migrations explicitly; they are not applied automatically when the API starts:

```powershell
cd backend
dotnet tool restore
dotnet ef database update --project src/BookHaven.Api
```

## Run the backend

```powershell
cd backend
dotnet run --project src/BookHaven.Api
```

The API listens on http://localhost:5080. Try `/health`, `/health/db`, and `/api/books`.

## Run the backend tests

```powershell
cd backend
dotnet test
```

Tests use the separate `_test` database and never touch the development database. They apply migrations and remove test books; do not point the test connection string at a database containing data you need to keep.
