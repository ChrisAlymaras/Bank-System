## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) and [SSMS](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)
- Visual Studio (with the **ASP.NET and web development** workload)

### 1. Clone the Repository
```bash
git clone [https://github.com/ChrisAlymaras/Bank-System.git](https://github.com/ChrisAlymaras/Bank-System.git)
cd Bank-System/OnlineBankingApplication

### 2. Configure Database Connection
"ConnectionStrings": {
  "AppDbContextConnection": "Server=.\\SQLEXPRESS;Database=OnlineBankingApplication;Trusted_Connection=True;TrustServerCertificate=true"
}

### 3. Configure User Secrets (**Required admin email and admin password**)
To enable Admin seeding and live Fixer.io exchange rates(optional), right-click OnlineBankingApplication in Visual Studio → Manage User Secrets and add your own values:
{
  "FixerApi:ApiKey": "YOUR_FIXER_IO_API_KEY",
  "AdminSeed:Email": "admin@example.com",
  "AdminSeed:Password": "YourStrongPassword!1"
}

### 4. Apply Migrations and Run
1 - Set OnlineBankingApplication as the Startup Project.
2 - Open Tools → NuGet Package Manager → Package Manager Console, set Default project to OnlineBankingApplication, and run:

Update-Database

3 - Press F5 to launch the application or using .NET CLI:
cd OnlineBankingApplication
dotnet ef database update
dotnet run
