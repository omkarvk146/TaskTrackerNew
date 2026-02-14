A mini JIRA-like web application built with ASP.NET Core Web API, Entity Framework Core, SQL Server, and Blazor Server.

The system allows teams to manage projects, create and track tickets, assign users, add comments, and monitor progress via a dashboard.

🚀 Tech Stack

.NET 9

ASP.NET Core Web API

Entity Framework Core

SQL Server

Blazor Server

JWT Authentication

Serilog (file logging)

Swagger / OpenAPI

✨ Features
🔐 Authentication

JWT-based login

Protected API endpoints

Role field included

📁 Projects

Create project

Edit project

Archive project

List projects

🎫 Tickets

Create ticket

Edit ticket

Assign user

Update status

Filter by:

Project

Status

Priority

Overdue

Search text

Pagination support

💬 Comments

Add comments to ticket

View comment timeline

📊 Dashboard

Total tickets by status

Overdue tickets list

Recent ticket updates

🧾 Logging

Serilog file logging

Request and error logs stored in /Logs

🗄️ Database Setup
Prerequisites

SQL Server / SQL Express installed

.NET 9 SDK installed

Visual Studio 2022 (recommended)

🔧 Connection String

Update in TaskTracker.API/appsettings.json if needed:

"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=TaskTrackerDb;Trusted_Connection=True;TrustServerCertificate=True;"
}

▶️ Run Migrations

From Package Manager Console:

Update-Database


OR CLI:

dotnet ef database update


Database and tables will be created automatically.

👤 Default Credentials
Role	Username	Password
Admin	admin	admin123
User	user1	user123
▶️ How to Run the Project
Step 1 — Run API

Set startup project:

TaskTracker.API


Run the project.

Swagger will open at:

https://localhost:xxxx/swagger

Step 2 — Run UI

Set multiple startup projects:

TaskTracker.API → Start

TaskTracker.UI → Start

Run solution.

Open UI:

https://localhost:yyyy

Step 3 — Login

Use default admin credentials and test:

Projects

Tickets

Dashboard

Comments

📬 API Testing

A Postman collection is included covering:

Auth

Projects

Tickets

Dashboard

Comments

Import the collection and update base URL if needed.

📁 Project Structure
TaskTrackerSolution
 ├── TaskTracker.API
 │    ├── Controllers
 │    ├── Data
 │    ├── Entities
 │    ├── Logs
 │    └── Program.cs
 │
 └── TaskTracker.UI
      ├── Pages
      ├── Components
      └── Services

🧪 Evaluation Checklist

✔ RESTful API
✔ Proper HTTP status codes
✔ EF Core with migrations
✔ JWT authentication
✔ Authorization
✔ Blazor UI
✔ Dashboard implemented
✔ Filtering + pagination
✔ Serilog logging
✔ Clean project structure

📌 Notes

This is a fresher-level mini JIRA system.

Passwords are stored in plain text for demo purposes only.

Logs are written to the /Logs folder.

🎥 Demo (Optional)

You may record a short demo showing:

Login

Create project

Create ticket

Dashboard view
