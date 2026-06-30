# Black Coffee Cafe

ASP.NET Core MVC web application for a cafe workflow with:

- menu browsing and item management
- cart and checkout flow
- Stripe-based payment session creation
- order history and admin order management
- ASP.NET Core Identity authentication and roles
- customer reviews

## Tech Stack

- .NET 7
- ASP.NET Core MVC
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server / LocalDB
- Stripe.NET

## Project Structure

- `Program.cs` - application startup, role creation, admin seeding, Stripe configuration
- `Controllers/` - MVC request handlers
- `Models/` - view models and domain models
- `Data/` - EF Core database context
- `Migrations/` - EF Core migrations
- `Views/` - Razor views
- `wwwroot/` - static assets
- `Options/` - typed configuration objects

## Prerequisites

- .NET SDK 7.x or newer installed
- SQL Server LocalDB available
- Stripe test keys if you want the checkout flow to work

## Configuration

The app now expects secrets through standard ASP.NET Core configuration instead of hardcoded values.

### `appsettings.json`

Tracked defaults are kept in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "defaultConnection": "Server=(localdb)\\.;Database=cafedb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Stripe": {
    "SecretKey": "",
    "PubKey": ""
  },
  "AdminSeed": {
    "Email": "admin@admin.com",
    "Password": "",
    "FirstName": "Admin",
    "LastName": "Admin"
  }
}
```

### User Secrets

This project is configured with `UserSecretsId`, so local secrets can be stored outside source control.

Set the Stripe secret key:

```powershell
dotnet user-secrets set "Stripe:SecretKey" "your_stripe_secret_key"
```

Set the Stripe publishable key:

```powershell
dotnet user-secrets set "Stripe:PubKey" "your_stripe_publishable_key"
```

Set the seeded admin password:

```powershell
dotnet user-secrets set "AdminSeed:Password" "your_admin_password"
```

Optional overrides:

```powershell
dotnet user-secrets set "AdminSeed:Email" "admin@admin.com"
dotnet user-secrets set "AdminSeed:FirstName" "Admin"
dotnet user-secrets set "AdminSeed:LastName" "Admin"
```

## Database Setup

Apply the existing migrations:

```powershell
dotnet ef database update
```

If `dotnet ef` is not installed:

```powershell
dotnet tool install --global dotnet-ef
```

## Running the Application

Restore and run:

```powershell
dotnet restore
dotnet run
```

Or build first:

```powershell
dotnet build
dotnet run
```

## Roles and Seeded Admin User

On startup, the application:

1. ensures the `Admin` and `User` roles exist
2. creates the configured admin user if it does not already exist

The admin user is only created when both of these are present:

- `AdminSeed:Email`
- `AdminSeed:Password`

If the password is blank, admin seeding is skipped.

## Main Features

### Customer Flow

- register and sign in with Identity
- browse menu items
- add items to cart
- edit and remove cart items
- start checkout
- create Stripe payment session
- view order history
- add reviews

### Admin Flow

- manage menu items
- view all orders
- update order status

## Notes

- The checkout flow uses a hardcoded local domain in `CheckoutController`:

```text
https://localhost:44309/
```

If your local port differs, update that value or move it into configuration.

- The codebase still contains a number of pre-existing compiler warnings unrelated to the secret cleanup and refactor.

- The target framework is `net7.0`, which is out of support. Upgrading to a supported .NET version should be treated as a separate change.

## Git Hygiene

The repository now includes a `.gitignore` for:

- `bin/`
- `obj/`
- `.vs/`
- local config and secret files
- common user-specific artifacts

If build output or IDE state is already tracked in git, `.gitignore` will not remove them automatically. They need to be untracked explicitly in a separate git cleanup step.

## Suggested Next Steps

- move the checkout domain into configuration
- replace raw `SqlConnection` data access with a consistent data access layer
- upgrade from `net7.0`
- address the existing nullable and model warnings
