# SafeX Bidding / Proposal System

**CloudExify Web Development Internship — Week 3 Individual Task**
**Intern:** Muhammad Ilyas Adil | **Group:** 87 | **Group Leader:** Muhammad Mehran | **Intern Code:** CX-INT-2026-GEN-0211

A full bidding/proposal system built as an individual contribution to Group 87's shared project — **SafeX Solutions' Internship Freelancing Platform**. This module lets Candidates browse open jobs and submit structured proposals, and lets a Company account post jobs, compare and sort all bids on a job, and hire a winning bid — automatically closing the job and rejecting the rest.

> **Note on scope:** The original task brief assumed the Job Posting and User Account features belonged to other Group 87 members' modules. To make the system fully demonstrable end-to-end, this build was expanded into a **self-contained demo** that also includes a simple login system and job posting — shown here as a complete working example of how the bidding module integrates with those pieces.

The app will be running at the URL shown in the terminal, e.g. **[http://localhost:5196](http://localhost:5196)**. On first run, a single Company account is automatically seeded:

- **Username:** `adil`
- **Password:** `1133`

---

## Table of Contents

1. [Project Objective](#project-objective)
2. [Scope of Work](#scope-of-work)
3. [Tech Stack](#tech-stack)
4. [Skills Demonstrated](#skills-demonstrated)
5. [Project Structure](#project-structure)
6. [Architecture](#architecture)
7. [Database Structure](#database-structure)
8. [Roles & Access Control](#roles--access-control)
9. [The Hire Decision](#the-hire-decision)
10. [Prerequisites](#prerequisites)
11. [Setup Instructions](#setup-instructions)
12. [Routes / Endpoints](#routes--endpoints)
13. [User Flow](#user-flow)
14. [Screenshots](#screenshots)
15. [Testing Performed](#testing-performed)
16. [Design Notes & Challenges](#design-notes--challenges)
17. [Notes](#notes)
18. [Author](#author)

---

## Project Objective

Build the bidding system that lets Candidates apply to jobs posted on SafeX Solutions' internal freelancing platform, and lets a Company account review, compare, and select a winning proposal — demonstrated here as a complete, self-contained flow from login through hiring.

## Scope of Work

- **Landing page** — splits the experience into a Company flow and a Candidate flow
- **Authentication** — Candidates self-register and log in; a single seeded Company account (`adil`) logs in separately, with no public registration for that role
- **Job Listing** — Candidates browse all open jobs and apply directly from the list
- **Post a New Job** — Company posts jobs through a form (replacing manual SQL inserts used during early development)
- **Submit Proposal form** — Cover Letter, Estimated Timeline, Expected Budget, Portfolio Link, Previous Projects
- **Company-side comparison view** — lists all bids on a job, sortable by budget, timeline, or submission date
- **Hire action** — closes the job and marks the winning bid as Accepted; all other bids on that job become Rejected
- **Anti-spam rule** — a Candidate cannot submit more than one bid on the same job, enforced by their authenticated account, not a typed name
- **Role-based access control** — Company-only and Candidate-only pages are protected at the server level, not just hidden in the UI

---

## Tech Stack

| Layer | Technology |
| --- | --- |
| Framework | ASP.NET Core MVC (.NET 10) |
| Database | SQL Server (Express edition) |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Cookie Authentication + `IPasswordHasher` |
| Views | Razor (.cshtml) |
| Styling | Custom theme built on Bootstrap |
| Version Control | Git & GitHub |

## Skills Demonstrated

- Full-stack backend development (C# / ASP.NET Core MVC)
- Authentication & role-based authorization
- Relational database design with foreign key relationships
- Entity Framework Core migrations
- REST-style routing and form handling
- State management logic (bid status lifecycle)
- Custom UI theming
- Technical documentation

---

## Project Structure

```text
BidProposalSystem/
├── README.md
├── Program.cs                    # App startup, EF Core + SQL Server + Cookie Auth registration, Company account seeding
├── appsettings.json               # Connection string configuration
├── Controllers/
│   ├── HomeController.cs          # Landing page
│   ├── AccountController.cs       # Login (Company/Candidate), Register, Logout
│   ├── JobsController.cs          # JobList (Candidate), Create (Company), SelectForReview (Company)
│   ├── CompanyController.cs       # Company Dashboard
│   └── BidsController.cs          # Submit, CompanyView, Hire, Confirmation
├── Models/
│   ├── Job.cs                     # Job entity (Title, Description, IsClosed)
│   ├── Bid.cs                     # Bid/Proposal entity + BidStatus enum, linked to Candidate
│   └── User.cs                    # Login account (Username, PasswordHash, Role, DisplayName)
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext, relationships, unique constraints
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Landing page with Company / Candidate cards
│   ├── Account/
│   │   ├── CompanyLogin.cshtml
│   │   ├── CandidateLogin.cshtml
│   │   ├── Register.cshtml
│   │   └── AccessDenied.cshtml
│   ├── Jobs/
│   │   ├── JobList.cshtml         # Candidate: browse open jobs
│   │   ├── Create.cshtml          # Company: post a new job
│   │   └── SelectForReview.cshtml # Company: pick a job to view applicants
│   ├── Company/
│   │   └── Dashboard.cshtml       # Company: links to Post Job / View Applicants
│   ├── Bids/
│   │   ├── Submit.cshtml          # Proposal submission form ("The Dossier")
│   │   ├── CompanyView.cshtml     # Bid comparison table ("The Ledger")
│   │   └── Confirmation.cshtml
│   └── Shared/
│       └── _Layout.cshtml         # Navbar shows role-aware links + login/logout state
├── wwwroot/
│   └── css/
│       └── theme.css              # Custom "Ledger/Dossier" visual theme
├── diagrams/
│   ├── architecture-diagram.svg
│   ├── er-diagram.svg
│   └── hire-flow-diagram.svg
└── screenshots/
```

---

## Architecture

![Architecture Diagram](./diagrams/architecture-diagram.svg)

The app follows the standard ASP.NET Core MVC request cycle: a Razor View collects input in the browser, a Controller handles the logic, validation, and authorization checks, Entity Framework Core translates that into SQL, and SQL Server stores the result. The diagram walks through this exact sequence for a proposal submission, end to end.

---

## Database Structure

![Entity Relationship Diagram](./diagrams/er-diagram.svg)

Three tables power this module:

- **Users** — login accounts for both roles (`Company` and `Candidate`), storing a securely hashed password, never plain text
- **Jobs** — jobs posted by the Company account
- **Bids** — one row per proposal, linked to its Job via `JobId` and to the submitting Candidate via `CandidateId`

A single Job can have many Bids, and a single Candidate (User) can have many Bids — this is what makes the comparison view, the anti-spam rule, and the Hire logic all possible.

---

## Roles & Access Control

Two roles exist: **Company** and **Candidate**. Access is enforced in three layers, not just by hiding buttons in the UI:

1. **Registration never allows choosing a role.** The public Register form hardcodes new accounts to `"Candidate"` in the controller — there is no field a user could use to request `"Company"` access. The only Company account (`adil`) is seeded once directly in the database at startup.
2. **Every Company-only or Candidate-only action is protected server-side** with `[Authorize(Roles = "...")]`. Even if someone types a protected URL directly into their browser, ASP.NET Core blocks the request before it reaches the controller and redirects to an Access Denied page.
3. **The logged-in role is stored in a signed authentication cookie**, not anything editable by the browser. If the cookie is tampered with, its signature check fails and the user is treated as logged out.

---

## The Hire Decision

![Hire Flow Diagram](./diagrams/hire-flow-diagram.svg)

This is the core piece of business logic in the module. When a Company clicks **Hire** on one proposal:

1. That bid's status changes from `Pending` to `Accepted`
2. Every other bid on the same job changes from `Pending` to `Rejected`
3. The Job's `IsClosed` flag is set to `true`, preventing further submissions

All of this happens in a single `SaveChangesAsync()` call, so the change is atomic — either all of it succeeds, or none of it does.

---

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) or later
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or any SQL Server edition)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms) — for viewing/managing the database
- [Git](https://git-scm.com/)

---

## Setup Instructions

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd BidProposalSystem
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the connection string

Open `appsettings.json` and confirm the connection string matches your SQL Server instance name:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BidProposalDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 4. Apply migrations to create the database

```bash
dotnet ef database update
```

This creates the `BidProposalDb` database along with the `Jobs`, `Bids`, and `Users` tables.

### 5. Run the project

```bash
dotnet run
```

The app will be running at the URL shown in the terminal, e.g. **[http://localhost:5196](http://localhost:5196)**

On first run, a single Company account is automatically seeded:

- **Username:** `adil`
- **Password:** `1133`

Candidates register their own accounts directly through the app — no manual setup needed for that role.

---

## Routes / Endpoints

| Method | Route | Access | Description |
| --- | --- | --- | --- |
| GET | `/` | Public | Landing page — choose Company or Candidate |
| GET/POST | `/Account/CompanyLogin` | Public | Company login (seeded account only) |
| GET/POST | `/Account/CandidateLogin` | Public | Candidate login |
| GET/POST | `/Account/Register` | Public | Candidate self-registration |
| POST | `/Account/Logout` | Any logged-in user | Ends the session |
| GET | `/Jobs/JobList` | Candidate | Browse all open jobs |
| GET/POST | `/Jobs/Create` | Company | Post a new job |
| GET | `/Jobs/SelectForReview` | Company | Pick a job to view its applicants |
| GET | `/Company/Dashboard` | Company | Links to Post Job / View Applicants |
| GET | `/Bids/Submit/{id}` | Candidate | Proposal submission form for a given job |
| POST | `/Bids/Submit` | Candidate | Handles form submission, anti-spam check, saves the bid |
| GET | `/Bids/Confirmation` | Candidate | Success page after a proposal is submitted |
| GET | `/Bids/CompanyView/{id}` | Company | All bids for a job, sortable via `?sortBy=budget/timeline` |
| POST | `/Bids/Hire/{id}` | Company | Accepts one bid, rejects the rest, closes the job |

---

## User Flow

**Candidate:** Landing page → "I'm a Candidate" → Register or Log In → Job List → Apply → Submit Proposal form → Confirmation

**Company:** Landing page → "I'm a Company" → Log In (`adil` / `1133`) → Dashboard → either "Post a New Job" or "View Applicants" → (if reviewing) select a job → compare bids → Hire

---

## Screenshots

> Screenshots below demonstrate the module running end-to-end: authentication, job listing, the proposal form, and the bid comparison view.

### 1. Landing page — Company / Candidate selection

![Landing page](./screenshots/landing-page.png)

### 2. SQL Server database and tables in SSMS

![Database in SSMS](./screenshots/database-ssms.png)

### 3. Candidate Job Listing page

![Job listing](./screenshots/job-listing.png)

### 4. Submit Proposal form ("The Dossier")

![Submit proposal form](./screenshots/submit-form.png)

### 5. Company Dashboard

![Company dashboard](./screenshots/company-dashboard.png)

### 6. Bid comparison view ("The Ledger") — open job

![Bid comparison open job](./screenshots/companyview-open.png)

### 7. Bid comparison view after hiring — closed job

![Bid comparison closed job](./screenshots/companyview-closed.png)

### 8. Anti-spam rule in action

![Anti-spam validation error](./screenshots/antispam-error.png)

---

## Testing Performed

- Registered multiple Candidate accounts and confirmed each could log in independently
- Confirmed the seeded Company account (`adil` / `1133`) logs in successfully and no public path exists to create another Company account
- Attempted to directly visit a Company-only URL (`/Jobs/Create`) while logged in as a Candidate and confirmed access was denied
- Posted several jobs as Company and confirmed they appeared correctly in the Candidate Job List
- Submitted multiple proposals across several jobs and confirmed each was saved correctly in the `Bids` table, linked to the correct `CandidateId`
- Tested all three sort options (Newest, Budget, Timeline) on the comparison view and confirmed row order changed correctly each time
- Attempted to submit a second proposal from the same logged-in Candidate on the same job and confirmed the anti-spam rule blocked it
- Clicked **Hire** on a bid and confirmed:
  - The selected bid's status changed to Accepted
  - All other bids on that job changed to Rejected
  - The job was marked closed and no longer accepted new proposals
  - The Hire button correctly disappeared from all rows once the job was closed

---

## Design Notes & Challenges

- **Ambient route value bug:** ASP.NET's form tag helpers automatically reuse route values from the current page's URL. Since the Submit page's URL includes a job ID (e.g. `/Bids/Submit/1`), and the `Bid` model also has an `Id` property, the tag helper silently carried that "1" into the POST request and tried to bind it onto `Bid.Id` — an auto-increment identity column that SQL Server refuses to have written to directly. Fixed by explicitly clearing the ambient value with `asp-route-id=""` on the form.
- **Validation on navigation properties:** The `Bid.Job` and `Bid.Candidate` navigation properties were being incorrectly validated as required form fields, even though the form never submits full Job/User objects. Resolved using `[BindNever]` and `[ValidateNever]` attributes, which exclude them from both model binding and validation while leaving them fully functional for EF Core's relationship mapping.
- **Switching from free-text names to real accounts:** The bidding system originally identified a bidder by a typed "Your Name" field. Once authentication was added, this was replaced with a proper `CandidateId` foreign key set server-side from the logged-in user — making the anti-spam rule and bid attribution based on real accounts instead of text a user could fake.
- **Password security:** Passwords are never stored or compared as plain text. ASP.NET Core's built-in `IPasswordHasher<User>` hashes passwords on registration/seeding and verifies login attempts against the hash.
- **Custom visual theme:** Rather than default Bootstrap styling, a custom "Ledger/Dossier" theme was built (see `wwwroot/css/theme.css`), treating proposals as formal documents and the comparison view as a ledger of entries, with ink-stamp-style status badges for Pending/Accepted/Rejected.

---

## Notes

- This module was expanded into a self-contained demo (including login and job posting) so the full flow could be shown end-to-end; in the actual integrated Group 87 system, Job Posting and User Accounts may instead be owned by other members' modules, and this bidding logic is designed to plug into either version with minimal changes, since it only depends on a `Job.Id` and an authenticated `User`.
- The anti-spam rule checks by authenticated Candidate account (`CandidateId`), not by a typed name, making it reliable even if two candidates happen to share a display name.

---

## Author

**Muhammad Ilyas Adil**
BSE (Bachelor of Software Engineering), 5th Semester
COMSATS University Islamabad — Wah Campus
CloudExify Web Development Internship — Group 87
Intern Code: CX-INT-2026-GEN-0211
