# AbhiNiyam ERP

The internal ERP of **Abhi Ram Software Solutions Pvt. Ltd.** (Hyderabad, Telangana): one place where founders,
employees and interns sign in to see their tasks, log time, apply for leave, and where the company runs HR,
stipends and payroll, offer letters, projects, products, CRM, finance, banking, shareholding, compliance and documents.

*Innovation, Trust, and Experience.*

![Dashboard](docs/screenshots/03-dashboard.png)

## Stack

ASP.NET Core MVC on .NET 10 · C# · EF Core 10 with SQL Server · ASP.NET Core Identity (permission-based roles, optional
two-step sign-in) · Serilog · Bootstrap 5, jQuery, DataTables, Chart.js (all served locally from `wwwroot/lib`) · xUnit
with Testcontainers · Azure App Service, Azure SQL, Blob Storage, Key Vault, Application Insights · GitHub Actions.

| Project | Purpose |
|---|---|
| `AbhiRam.ERP.Domain` | Entities and business rules (pay proration, timesheet rules, task status flow, balanced journals, offer letter totals) |
| `AbhiRam.ERP.Application` | Services: projects, timesheets, payroll, people, workflow (maker-checker approvals and ledger postings), reports |
| `AbhiRam.ERP.Infrastructure` | EF Core `ErpDbContext` (schemas, audit log, soft delete, company filters, protected posted records), Identity, email outbox, file storage, background jobs, migrations |
| `AbhiRam.ERP.Web` | The MVC web app |
| `AbhiRam.ERP.API` | Bearer-token REST API (`/api/me/tasks`, `/api/projects`, `/api/timesheets/entries`, ...) |
| `AbhiRam.ERP.Tests` | Unit tests and an end-to-end test against a real SQL Server container |

## Run it locally

1. Install the .NET 10 SDK and SQL Server (Developer edition, LocalDB, or Docker:
   `docker run -d --name erpsql -e ACCEPT_EULA=Y -e 'MSSQL_SA_PASSWORD=<a strong password>' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest`).
2. The default connection string uses SQL Server LocalDB. For another server run
   `dotnet user-secrets set ConnectionStrings:Erp "Server=localhost,1433;Database=AbhiNiyam;User Id=sa;Password=<yours>;TrustServerCertificate=True" --project src/AbhiRam.ERP.Web`.
3. `dotnet run --project src/AbhiRam.ERP.Web` — the database is created and migrated on start.
4. Open the site. The first visit runs **Setup**: company details and your founder login, then (optional) the CareConnect,
   VisionCare and Government AMS workspaces, a starter Indian chart of accounts, the bank account with today's balance,
   the second founder's login (one-time password shown once), and the share allotments. Nothing else is invented: there
   is no sample employee, customer, revenue or project data.

Run the tests with `dotnet test` (Docker is needed for the SQL Server integration test).

## Getting the interns started

1. **HR → Employees and interns**: add each intern (employment type Intern, joining date).
2. **HR → Internships**: stipend (₹10,000/month), mentor, allocated project. The 12-step onboarding checklist is created automatically.
3. **Documents → Offer letters**: internship offer with the stipend summary, any deductions, print or save as PDF.
4. **Administration → Users**: create the intern's login (role Intern). Share the one-time password in person.
5. **Projects → Import task plan**: upload `Intern_6_Month_Daily_Task_Plan_2027.xlsx`, choose the intern's daily sheet and
   the person. Each phase goes to its project (for example the Government AMS phase goes to the AMS project).
6. Interns see **My tasks**, the project **board**, log hours in **My timesheet** and submit each week; the QA manager or
   mentor approves it. At month end, **HR → Payroll and stipend runs** generates the stipends (pro-rated for part months),
   one founder submits, the other approves, and each bank transfer is recorded with its reference and posted to the ledger.

## Rules the system enforces

- Nobody approves their own work (timesheets, leave, payroll runs, expenses, invoices, bills, journals, offer letters).
- Money is stored as `decimal` with an ISO currency (INR, USD) and the exchange rate used; postings are in the base currency.
- Posted financial records are never edited or deleted: corrections are reversals. Accounting periods can be locked.
- Tax and statutory rates (PF, ESI, PT, TDS, GST) are data entered by you, never hard-coded.
- Only the last 4 digits of bank accounts are stored, and bank passwords are never stored. Sensitive HR fields need a
  separate permission and every view is logged. Every change is in the audit log.
- Product demos are flagged synthetic-data-only; no real patient data belongs in development or demos.

## Deploy to Azure

`infra/main.bicep` creates the App Service, Azure SQL, storage, Key Vault and Application Insights. Put
`ConnectionStrings--Erp`, `Storage--BlobConnection` and `Smtp--Password` in Key Vault. Then run the **Deploy to Azure App Service**
workflow (needs the `AZURE_*` secrets for OIDC sign-in and the `AZURE_WEBAPP_NAME` variable).
