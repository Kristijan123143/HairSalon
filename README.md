# HairSalon – Salon Booking System

A web application for managing hair salon appointments, developed as an academic C# project at Malmö University.

Customers can explore services and stylists, book appointments, and manage their bookings. Administrators can manage the salon's services, stylists, and appointments through a dedicated administration area.

## Features

### Customers
- Register an account and sign in.
- Browse services with prices and treatment durations.
- Search for services and filter by category.
- View stylist profiles and experience.
- Book appointments with a selected service, stylist, date, and time.
- View booking history and appointment status.
- Cancel eligible upcoming appointments.

### Administrators
- Create, edit, and deactivate services.
- Add and edit stylists and manage their availability.
- View appointments for all customers.
- Confirm, complete, or cancel appointments.
- View booking statistics and the most booked services.

### Booking rules and access control
- Prevents overlapping appointments for the same stylist.
- Calculates appointment end times from service duration.
- Rejects bookings in the past.
- Preserves cancelled appointments in booking history.
- Restricts administration pages and API endpoints to administrators.
- Restricts customers to viewing and cancelling their own appointments.

## Technology

- C# and .NET 9
- ASP.NET Core Blazor with Interactive Server rendering
- ASP.NET Core Web API controllers
- Entity Framework Core and LINQ
- SQL Server LocalDB
- ASP.NET Core Identity
- Bootstrap, HTML, and CSS
- JavaScript interop for authenticated browser API requests

## Project structure

- `Components/` – Razor pages, layouts, and reusable UI components.
- `Controllers/` – API endpoints.
- `Services/` – Business logic, booking rules, and database queries.
- `Clients/` – API communication used by the UI.
- `Models/` – Domain entities.
- `Dtos/` – Data transfer objects and input models.
- `Data/` – Database context, migrations, and seed data.
- `wwwroot/` – Stylesheets, JavaScript, and static assets.

## Running locally

### Requirements

- Windows with SQL Server LocalDB.
- .NET 9 SDK.
- Visual Studio with .NET 9 support and the ASP.NET and web development workload.

### Setup

1. Clone the repository and open `HairSalon.Web.sln`.
2. Restore the NuGet packages.
3. Check `ConnectionStrings:DefaultConnection` in `appsettings.json`.
4. Open Visual Studio's Package Manager Console, select
   `HairSalon.Web` as the default project, and run:

   ```powershell
   Update-Database
   ```

5. Start the application using the `https` launch profile.
6. Open `https://localhost:7006`.

Sample services and stylists are seeded when running in Development.

### Accounts and administrator access

Register an account through the application. This demo uses an on-screen
account confirmation link instead of sending a real confirmation email.

To enable administrator access locally:

1. Register and confirm the account first.
2. Stop the application.
3. Create `appsettings.Development.json` in the project root and add:

   ```json
   {
     "AdminAccount": {
       "Email": "your-registered-email@example.com"
     }
   }
   ```

4. Restart the application in Development.
5. Sign out and sign in again to refresh the account's permissions.

The configured account must already exist. The local development
configuration file is excluded from Git.

## Manual testing

The application has been manually tested for:

- Creating and cancelling appointments.
- Rejecting overlapping bookings and allowing adjacent time slots.
- Rebooking a time after cancellation.
- Rejecting past booking dates.
- Updating appointment statuses.
- Restricting administrator pages and API endpoints.
- Displaying the interface on narrow screens.

## Development context

This project was developed for educational purposes with AI assistance,
including code generation, implementation suggestions, and debugging.
Manual testing was performed during development.