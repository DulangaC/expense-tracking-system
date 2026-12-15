# ExpenseFlow

A local personal finance tracker built with ASP.NET Core MVC and PostgreSQL. Track income and expenses in LKR, set monthly spending limits, review cash flow and export transactions.

## Features
- Create, edit, delete and filter transactions
- Monthly income, expense and net balance summaries
- Monthly spending limits and category breakdowns
- Interactive six-month cash flow charts
- CSV export and optional demonstration data

## Setup
1. Install the .NET 8 SDK and PostgreSQL. Visual Studio 2022 with the ASP.NET and web development workload is recommended.
2. Create an empty PostgreSQL database named `expenseflow` in pgAdmin.
3. Copy `appsettings.json` to `appsettings.Development.json` and replace `CHANGE_ME` in the copy with your local PostgreSQL password. Adjust the username and port if needed. The local file is ignored by Git.
4. Open `ExpenseFlow.csproj` in Visual Studio and run the ExpenseFlow profile, or execute `dotnet restore` and `dotnet run` from the project directory.
5. Open http://localhost:5180. Tables are created automatically on first launch. Use the sample data button to explore the dashboard.

## Structure
`Controllers` handles requests and reporting; `Models` defines the database entities and dashboard data; `Views` contains Razor templates; `wwwroot` contains styling.

## Database
Entries store the date, description, category, type and decimal amount. Budgets store one spending limit per month. The application uses EF Core EnsureCreated for initial local setup, not production migrations.

## Manual verification
- Add income of 10000 and an expense of 2500 in the same month; verify net balance is 7500.
- Set a budget of 5000; verify usage is 50%.
- Edit and delete a transaction; verify totals change.
- Filter by category or type and switch months.
- Export CSV and compare with the month's transactions.
- Restart the application and verify data persists.

## Scope and limitations
This is a single-user local demonstration, without authentication or multi-user isolation. Do not expose it publicly with personal financial data. Charts require internet access to load Chart.js. Database initialization assumes an empty database; schema changes require migrations or a fresh demonstration database. The project uses .NET 8.
