# Studify — Global Scholarship Discovery & Alert Platform

**Studify** is a full-stack **.NET 10 Blazor Web App** (`InteractiveServer`) and **ASP.NET Core Web API** application built to help students discover international scholarships, bookmark awards with personal notes, subscribe to deadline and curator update alerts, and manage matching-award notifications. It includes Role-Based Access Control (RBAC) with dedicated **Student Dashboard** and **Admin Console** portals.

---

## Key Features

- **Home & Discovery (`/`, `/scholarships`):**
  - Hero search bar by destination country and degree level (`HeroSearchBar`), live country/university/deadline showcases, and a full `/scholarships` directory with multi-criteria sidebar filtering (country, degree level, field of study, funding type, language proficiency), autocomplete suggestions, sorting, and pagination.
- **Scholarship Detail Pages (`/scholarships/{id}`):**
  - Full scholarship overview, university details, eligible degree programs, coverage, eligibility criteria, required documents, official application portal link, live deadline countdown timer, bookmarking with editable personal notes, and one-click **Get Scholarship Updates** subscription.
- **Firebase Authentication & RBAC (`/login`, `/register`, `/forgot-password`, `/reset-password`, `/access-denied`):**
  - **Google Sign-In / Sign-Up** and **Email/Password Sign-Up** via Firebase Authentication (`FirebaseAdmin` server verification + Firebase Web SDK v11).
  - Enforced email verification before Email/Password sign-in, synced with SQL Server `Users`, HTTP-only Cookie (`Studify.Auth`) + JWT Bearer authentication, `SecurityStamp` session validation, and `StudentOnly` / `AdminOnly` policies.
- **Student Dashboard (`/student-dashboard`):**
  - Recommended scholarships (tailored to profile), upcoming deadline calendar, Saved Bookmarks Manager (with private notes), Subscriptions Manager (toggle deadline & update alerts), Custom Alert Rules builder, **Notification History**, and Firebase password/profile settings.
- **Admin Console (`/admin-dashboard`):**
  - Live analytics KPIs, **Most Subscribed Awards** & **Most Bookmarked** real-time rankings, full Scholarship CRUD with smooth-scroll editor, Scholarship Update announcements (queuing subscriber emails), Users & RBAC management (with protected Super Admin support), and Email Outbox logs + manual dispatch/retry triggers.
- **Automated Email & Notification Worker:**
  - Background worker (`NotificationBackgroundWorker`) + `NotificationService` using MailKit SMTP (Brevo) and custom Studify-branded HTML email templates (`EmailTemplateService`) for Welcome emails, Subscription Confirmations, 7/3/1-day Deadline Reminders, Curator Updates, and New Matching Awards.

---

## Technologies Used

- **Framework & UI:** `.NET 10.0`, ASP.NET Core, Blazor Web App (`InteractiveServer`), Bootstrap 5, custom CSS
- **Database & ORM:** Microsoft SQL Server / LocalDB, Entity Framework Core (`10.0.0`), LINQ (`Microsoft.EntityFrameworkCore.SqlServer`, `.Design`, `.Tools`)
- **Authentication & Security:**
  - `FirebaseAdmin` (`3.7.1`) + Firebase Web Auth SDK (`v11.3.1` ES modules)
  - ASP.NET Core Cookie Authentication + `Microsoft.AspNetCore.Authentication.JwtBearer` (`10.0.0`)
  - Rate limiting (`AuthPolicy`) & `ApiExceptionMiddleware` (`ProblemDetails`)
- **Email Delivery:** `MailKit` (`4.18.1`) / `MimeKit` via SMTP (configured for Brevo)

---

## Project Structure

```text
Studify/
├── Common/                     # Constants (no enums), extensions, settings POCOs, exceptions, mappings
├── Components/
│   ├── Layout/                 # MainLayout, StudifyHeader, StudifyFooter, ReconnectModal
│   ├── Pages/                  # Home, About, Scholarships, ScholarshipDetails, Auth pages, Dashboards
│   └── Shared/                 # HeroSearchBar, ScholarshipCard, ScholarshipFilterSidebar, StudifySelect, etc.
├── Controllers/                # REST APIs (Auth, Scholarships, Bookmarks, Subscriptions, AlertPreferences, Dashboard, Admin)
├── Data/                       # AppDbContext & DbInitializer (EF Core migrations + seed bootstrap)
├── DTOs/                       # Request/response DTOs and query models
├── Migrations/                 # EF Core schema migrations & seeded catalog scholarships
├── Models/                     # User, Scholarship, ScholarshipBookmark, ScholarshipSubscription, ScholarshipAlertPreference, ScholarshipUpdate, EmailNotification
├── Properties/
│   ├── PublishProfiles/        # MonsterASP.pubxml Web Deploy profile
│   └── launchSettings.json     # Local launch profiles (Development)
├── Secrets/                    # Excluded via .gitignore (Firebase Admin SDK JSON, publish settings)
├── Services/                   # Business logic, FirebaseAdminGateway, NotificationBackgroundWorker, SmtpEmailSender, EmailTemplateService
├── wwwroot/                    # Static CSS, brand/hero images, and JS helpers (studifyAuth.js)
├── appsettings.json            # Base non-secret configuration
└── Program.cs                  # DI registration, Auth/RBAC setup, middleware pipeline
```

---

## Setup Instructions (Local Development)

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- **SQL Server** or **SQL Server Express LocalDB** (`(localdb)\MSSQLLocalDB`)
- A **Firebase** project with **Email/Password** and **Google** providers enabled (`localhost` in Authorized Domains)
- An **SMTP** account (e.g., Brevo SMTP relay) for outgoing email notifications

### 2. Configure Sensitive Secrets (User Secrets)
`Jwt:Key`, `Email:Password`, and `Firebase:ApiKey` are intentionally left blank in `appsettings.json`. Store them locally using `.NET User Secrets`:

```powershell
cd E:\Studify
dotnet user-secrets set "Jwt:Key" "<your-32+-character-random-signing-key>"
dotnet user-secrets set "Email:Password" "<your-smtp-key-or-password>"
dotnet user-secrets set "Firebase:ApiKey" "<your-firebase-web-api-key>"
```

### 3. Configure Firebase
1. Place your Firebase Admin SDK private key JSON file at:
   `Secrets/studify-1c6a1-firebase-adminsdk-fbsvc-477bdfda4b.json` (or update `Firebase:ServiceAccountKeyPath` in `appsettings.json`).
2. Ensure `Firebase` settings (`ApiKey`, `AuthDomain`, `ProjectId`, `AppId`) in `appsettings.json` match your Firebase Web App configuration.

### 4. Restore, Build, and Run
```powershell
dotnet restore
dotnet run --launch-profile https
```

The `https` launch profile runs with `ASPNETCORE_ENVIRONMENT=Development` at `https://localhost:7219` (and `http://localhost:5230`). On startup, `DbInitializer.InitializeAsync` automatically runs pending EF Core migrations and prepares the database.

---

## Database Configuration

### Entities (`Models/`)
- **`User`**: Profile details, `FirebaseUid` (unique filtered index), `AuthProvider`, `Role` (`Student` / `Admin`), `SecurityStamp`, `IsActive`, `ReceiveNewScholarshipAlerts`, `WelcomeEmailSent`
- **`Scholarship`**: Award details, `UniversityName`, `Country`, `DegreeLevel`, `FieldOfStudy`, `ScholarshipType`, `LanguageProficiencyRequirement`, `EligibleDegreePrograms`, `OfficialLink`, `Deadline`, `IsActive`, `ViewsCount`
- **`ScholarshipBookmark`**: Per-user saved scholarships and personal checklist notes
- **`ScholarshipSubscription`**: Per-user `NotifyDeadlineAlerts` and `NotifyUpdateAlerts` settings
- **`ScholarshipAlertPreference`**: Custom alert criteria (`Country`, `DegreeLevel`, `FieldOfStudy`, `ScholarshipType`)
- **`ScholarshipUpdate`**: Admin-published announcements linked to scholarships
- **`EmailNotification`**: Outbox & notification history log (`NotificationType`, `DedupKey`, `IsSent`, `AttemptCount`, `ErrorMessage`)

### Connection Strings
- **Local Development (`appsettings.json`):**
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=StudifyDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
  ```
- **Production (`appsettings.Production.json` / Environment Variables):**
  Create `appsettings.Production.json` (ignored by `.gitignore`) or set `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Email__Password`, and `Email__AppBaseUrl`:
  ```json
  {
    "ConnectionStrings": {
      "DefaultConnection": "Server=<host>;Database=<db>;User Id=<user>;Password=<password>;Encrypt=False;MultipleActiveResultSets=True;"
    },
    "Jwt": {
      "Key": "<production-32+-char-jwt-key>"
    },
    "Firebase": {
      "ApiKey": "<firebase-web-api-key>"
    },
    "Email": {
      "Password": "<production-smtp-key>",
      "AppBaseUrl": "https://<your-domain>"
    }
  }
  ```

### Running EF Core Migrations Manually (Optional)
Migrations apply automatically at runtime via `DbInitializer`. To add or apply migrations manually during development:

```powershell
dotnet ef migrations add <MigrationName> --configuration Release
dotnet ef database update --configuration Release
```
