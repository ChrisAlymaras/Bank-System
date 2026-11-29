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
```
## Screenshots
**Customer Dashboard**
<img width="1079" height="181" alt="mainPage" src="https://github.com/user-attachments/assets/6db8000d-191a-454e-88cf-42543c432ce7" />

**All Registered Bank Accounts**
<img width="1042" height="462" alt="BankAccounts" src="https://github.com/user-attachments/assets/21921fc0-558a-43c8-9e6c-ded32f65941b" />

**User Registration - Only admin is authorized for this action**
<img width="360" height="830" alt="registerUser" src="https://github.com/user-attachments/assets/c84b2667-d99a-4056-9f2c-1b627f0b3f62" />

**Internal Transfer**
<img width="1073" height="417" alt="InternalTransfer" src="https://github.com/user-attachments/assets/87526b33-6617-49e1-8e0d-449e425b51b2" />

**External Transfer**
<img width="1070" height="518" alt="externalTransfer" src="https://github.com/user-attachments/assets/6082da4c-d292-43f2-af7f-c2de62ba0c47" />

**User's Account Dashboard**
<img width="752" height="427" alt="myAccounts" src="https://github.com/user-attachments/assets/530af23e-230e-4a59-a38b-7a6a70685b3e" />

**Currency Conversion**
<img width="659" height="410" alt="currencyConversion" src="https://github.com/user-attachments/assets/41963042-c75c-4e63-9bc1-04ff90c8c293" />





