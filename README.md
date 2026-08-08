# HelpDeskManagement

Help Desk Ticket Management System built using ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core, SQL Server, xUnit, Moq and GitHub.

## Student Information
- **Student Name:** Jhalak Sahgal
- **Student ID:** IN26011376

## Solution Structure
- **HelpDesk.Api**: ASP.NET Core Web API implementing REST endpoints, EF Core, and Repository Pattern (`ITicketRepository`).
- **HelpDesk.Mvc**: ASP.NET Core MVC Application consuming Web API via Service Layer (`TicketService` with `HttpClient`).
- **HelpDesk.Tests**: xUnit Test Project with Moq testing API controllers without database connectivity.

## Features
- **Dashboard**: Displays Total, Open, and Closed ticket metrics.
- **View All Tickets**: Table listing all support tickets.
- **View Ticket Details**: Detailed view of individual tickets.
- **Raise New Ticket**: Create tickets with priority dropdown and auto-assigned Open status.
- **Edit Ticket**: Update title, description, priority, and status (Open, In Progress, Closed).
- **Delete Ticket**: Confirmation and ticket deletion.
- **Filter Tickets**: Filter by status using dropdown, radio buttons, and navigation links.

## How to Run

### 1. Run Unit Tests
```bash
dotnet test HelpDeskManagement.sln
```

### 2. Run Web API
```bash
cd HelpDesk.Api
dotnet run
```

### 3. Run MVC Client
```bash
cd HelpDesk.Mvc
dotnet run
```
