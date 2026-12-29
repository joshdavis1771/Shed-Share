<p align="center">
  <img src="banner.svg" alt="Shed Share: borrow it, use it, bring it back" width="100%">
</p>

<p align="center">
  <strong>A tool and gear library for your street, club or group of friends.</strong><br>
  List what's in your shed, book what you need, and always know who has the ladder.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10_LTS-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10 LTS">
  <img src="https://img.shields.io/badge/C%23-14-68217A?style=for-the-badge&logo=sharp&logoColor=white" alt="C# 14">
  <img src="https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core Web API">
  <img src="https://img.shields.io/badge/SQL_Server-Azure_SQL-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server and Azure SQL">
  <br>
  <img src="https://img.shields.io/badge/React-TypeScript-20232A?style=for-the-badge&logo=react&logoColor=61DAFB" alt="React with TypeScript">
  <img src="https://img.shields.io/badge/Azure-App_Service-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white" alt="Azure App Service">
  <img src="https://img.shields.io/badge/Terraform-IaC-7B42BC?style=for-the-badge&logo=terraform&logoColor=white" alt="Terraform">
  <img src="https://img.shields.io/badge/Azure_DevOps-Pipelines-0078D7?style=for-the-badge&logo=azuredevops&logoColor=white" alt="Azure DevOps Pipelines">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/status-in_progress-F4A340?style=flat-square" alt="Status: in progress">
  <img src="https://img.shields.io/badge/live_demo-coming_soon-6F9488?style=flat-square" alt="Live demo: coming soon">
  <img src="https://img.shields.io/badge/license-MIT-2D6A57?style=flat-square" alt="License: MIT">
</p>

<p align="center">
  <a href="#why-im-building-this">Why</a> ·
  <a href="#features">Features</a> ·
  <a href="#how-a-booking-works">How a booking works</a> ·
  <a href="#tech-stack">Tech stack</a> ·
  <a href="#architecture">Architecture</a> ·
  <a href="#getting-started">Getting started</a> ·
  <a href="#roadmap">Roadmap</a>
</p>

> **Status:** in progress. I'm building this in stages (see the [roadmap](#roadmap)). The API, the front end and their tests all run locally. The Terraform and pipeline are written but nothing is deployed yet, so the live demo link will go here once Stage 8 is done.

---

## Why I'm building this

I'm a full stack developer coming from React, TypeScript, Node and SQL, and I'm learning .NET and the wider Microsoft stack properly. Most people own a drill they use twice a year, and lending things between neighbours usually runs on a group chat and memory, so things go missing or two people turn up for the same trailer. The app has real logic worth getting right and testing: date ranges that can't overlap, a waiting list that moves along when someone cancels, items that come back late, and a hand-over that both people agree on.

---

## Features

<table>
  <tr>
    <td width="33%" valign="top">
      <h3>Share with your people</h3>
      Make a group for your street, club or friends and invite people with a code. You only see what your groups share.
    </td>
    <td width="33%" valign="top">
      <h3>No double bookings</h3>
      Pick the days you need. The calendar only offers free days, and the server double-checks inside a transaction.
    </td>
    <td width="33%" valign="top">
      <h3>A fair waiting list</h3>
      Dates taken? Join the queue. When someone cancels, the next person gets 24 hours to claim the slot.
    </td>
  </tr>
  <tr>
    <td valign="top">
      <h3>Hand-overs both sides agree on</h3>
      Owner and borrower both confirm pick-up and return, with a note or photo of the item's condition.
    </td>
    <td valign="top">
      <h3>Nothing goes missing</h3>
      Late items are flagged overdue by a background job, and the borrower gets a reminder.
    </td>
    <td valign="top">
      <h3>Lend with confidence</h3>
      Every member has a lending record, so owners can see who returns things on time before they approve.
    </td>
  </tr>
</table>

<details>
<summary><strong>Full feature list</strong></summary>

**Groups**

- Create a group (a street, a club, a group of friends) and invite people with a shareable invite code
- A member can belong to more than one group, and only sees items from the groups they're in

**Items**

- List an item with a name, a category, photos, notes on how to use it and an optional deposit or "bring it back clean" rule
- Set how long it can be borrowed for at a time, and block out days when it isn't available
- Search and filter by category and by what's free on the dates you need

**Bookings**

- Pick the days you need an item; the app only lets you choose days that are free
- The owner approves or declines each request, or turns on auto-approve for people they trust
- If the dates you want are taken, join the waiting list; when the booking ahead of you is cancelled, the first person waiting is offered the slot

**Hand-overs and returns**

- At pick-up and return, both people confirm the hand-over and can add a note or photo of the item's condition
- Items not back by the due date are marked overdue, and the borrower gets a reminder
- The borrower can ask to extend a booking if no one else has the item booked next

**Trust and history**

- Each member has a lending record: items borrowed, returned on time, returned late
- Owners can see a borrower's record before approving a request

**Accounts and roles**

- Sign up and sign in
- The person who creates a group is its admin and can remove members or items; only an item's owner can approve its bookings

</details>

---

## How a booking works

<p align="center">
  <img src="booking-flow.svg" alt="A booking moves from requested to approved to picked up to returned. A cancellation before pick-up offers the slot to the waiting list; an item kept past its end date is marked overdue." width="100%">
</p>

The interesting part of this project is the rules, not the screens:

- **Overlapping dates.** Two date ranges overlap when each starts before the other ends. A Tuesday-morning return followed by a Tuesday-afternoon pick-up has to work, and two people grabbing the last free weekend at the same moment can't both win
- **The waiting list.** A cancellation offers the slot to the first person whose dates now fit. The offer expires after 24 hours and moves down the queue, which means testing with a fake clock
- **State changes.** A booking can only move one step at a time, and every change is checked in `Core` before it reaches the database

---

## Tech stack

| Layer                  | Choice                                                                                   | Why it's here                                                                                                                                                                                                    |
| ---------------------- | ---------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Runtime                | **.NET 10 (LTS)**                                                                        | The current long-term support release, used for the API, the background job and all the tests                                                                                                                    |
| API                    | **C# 14, ASP.NET Core**, controllers                                                     | Controllers follow the MVC pattern and keep each resource's endpoints together. Strong typing and dependency injection are built in                                                                              |
| Data access            | **Entity Framework Core**                                                                | Code-first models and migrations, LINQ queries, and the same code runs against local SQL Server and Azure SQL                                                                                                    |
| Database               | **SQL Server** (Docker locally), **Azure SQL Database** (Basic) in the cloud                   | The data is relational: items belong to owners and groups, bookings join a borrower to an item for a date range, and hand-overs belong to bookings. A check on overlapping date ranges runs inside a transaction |
| Background work        | **.NET `BackgroundService`** hosted in the API                                           | Checks once an hour for bookings that have gone overdue or waiting-list offers that have expired                                                                                                                 |
| Auth                   | **ASP.NET Core Identity** with bearer tokens                                             | Built into the framework, stores users in the same database, and works with a separate front end                                                                                                                 |
| Validation             | **FluentValidation**                                                                     | Keeps rules like "a booking can't be longer than the item's limit" out of the controllers and easy to test                                                                                                       |
| Photos                 | **Azure Blob Storage**                                                                   | Item and condition photos are uploaded straight to Blob Storage with a short-lived upload link, so the API never handles the file                                                                                |
| Front end              | **React + TypeScript**, Vite, TanStack Query                                             | I already know React well, so the learning time goes into .NET and Azure. TanStack Query handles fetching, caching and loading states                                                                            |
| Styling                | **Plain CSS** (CSS modules)                                                              | No framework to learn, and the availability calendar is a good CSS grid exercise                                                                                                                                 |
| Tests                  | **xUnit**, `WebApplicationFactory` for API integration tests, Vitest for the front end   | Unit tests for overlaps, the waiting list, extensions and overdue rules; integration tests for each endpoint                                                                                                     |
| Infrastructure         | **Terraform** (`azurerm` provider)                                                       | Every Azure resource is defined in code, so the whole environment can be created or torn down with one command                                                                                                   |
| CI/CD                  | **Azure DevOps Pipelines** (YAML)                                                        | Builds and tests every push, then runs Terraform and deploys the API and front end                                                                                                                               |
| Hosting                | **Azure App Service** (API), **Azure Static Web Apps** (front end)                       | App Service runs .NET without managing servers. Static Web Apps serves the React build for free                                                                                                                  |
| Secrets and monitoring | **Azure Key Vault**, **Application Insights**                                            | Connection strings stay out of the code, and requests, errors and slow queries are visible after deploy                                                                                                          |
| Stretch                | **Redis** (Azure Cache for Redis), **Azure Cosmos DB**, **SignalR**, **Azure Functions** | Redis for cached availability; Cosmos DB for a group activity feed; SignalR for live notifications; Functions for reminders. See [Stretch goals](#stretch-goals)                                                 |

---

## Architecture

```mermaid
flowchart LR
    U([Browser]) --> W["React + TypeScript<br/>Azure Static Web Apps"]
    W -- "HTTPS + JSON<br/>bearer token" --> A
    W -. "photo upload<br/>short-lived link" .-> B[(Azure Blob Storage)]
    subgraph AS ["Azure App Service"]
        A["ASP.NET Core API<br/>.NET 10"] --> S["Services<br/>booking rules"]
        S --> E["EF Core"]
        J["Overdue checker<br/>BackgroundService"] --> S
    end
    E --> D[(Azure SQL Database)]
    A -.-> K["Key Vault<br/>secrets"]
    A -.-> I["Application Insights<br/>logs and errors"]
```

The solution is split so the lending rules don't depend on the web layer or the database:

```
shed-share/
├── src/
│   ├── ShedShare.Api/             # controllers, auth, startup, OpenAPI, background service
│   ├── ShedShare.Core/            # entities, services, booking rules, waiting list
│   └── ShedShare.Infrastructure/  # EF Core DbContext, migrations, repositories, Blob Storage
├── tests/
│   ├── ShedShare.Core.Tests/      # unit tests (overlaps, waiting list, extensions, overdue)
│   └── ShedShare.Api.Tests/       # integration tests with WebApplicationFactory
├── web/                           # React + TypeScript front end (Vite)
├── infra/                         # Terraform
│   ├── main.tf
│   ├── variables.tf
│   ├── outputs.tf
│   └── envs/dev.tfvars
├── docker-compose.yml             # local SQL Server and Azurite (local Blob Storage)
├── azure-pipelines.yml            # Azure DevOps pipeline
├── pipelines/                     # shared pipeline steps
└── ShedShare.slnx
```

**How a request flows:** a controller receives the request and checks the user is in the item's group, a validator checks the input, a service in `Core` applies the rules (for example, checking the dates are free and the booking isn't over the item's limit), and EF Core saves the changes to SQL Server in one transaction. Controllers stay thin; the logic worth testing lives in `Core`.

**The availability check** is plain C# with no database or web code in it. Given an item's existing bookings, its blocked days and its borrowing limit, it says whether a requested date range is allowed and, if not, why. Two date ranges overlap when each one starts before the other ends, which is easy to get wrong at the edges (a return on Tuesday morning and a pick-up on Tuesday afternoon), so it has a lot of tests. In the database, the same check runs inside a serializable transaction so two people booking the last free weekend at the same moment can't both get it.

---

## Data model

```mermaid
erDiagram
    USER ||--o{ MEMBERSHIP : has
    GROUP ||--o{ MEMBERSHIP : has
    USER ||--o{ ITEM : owns
    GROUP ||--o{ ITEM : "is shared in"
    ITEM ||--o{ BLOCKED_DAY : has
    ITEM ||--o{ PHOTO : has
    ITEM ||--o{ BOOKING : has
    USER ||--o{ BOOKING : borrows
    BOOKING ||--o{ HANDOVER : has
    ITEM ||--o{ WAITLIST_ENTRY : has
    USER ||--o{ WAITLIST_ENTRY : joins

    GROUP {
        int Id
        string Name
        string InviteCode
    }
    MEMBERSHIP {
        int GroupId
        string UserId
        string Role "Admin, Member"
        bool TrustedByDefault
    }
    ITEM {
        int Id
        int GroupId
        string OwnerId
        string Name
        string Category
        string Notes
        int MaxDays
        bool AutoApprove
    }
    BLOCKED_DAY {
        int ItemId
        date Day
    }
    PHOTO {
        int Id
        int ItemId
        string BlobPath
    }
    BOOKING {
        int Id
        int ItemId
        string BorrowerId
        date StartDate
        date EndDate
        string Status "Requested, Approved, Declined, PickedUp, Returned, Cancelled, Overdue"
        datetime ReturnedAt "nullable"
    }
    HANDOVER {
        int Id
        int BookingId
        string Kind "PickUp, Return"
        string Note
        string PhotoBlobPath "nullable"
        bool OwnerConfirmed
        bool BorrowerConfirmed
    }
    WAITLIST_ENTRY {
        int Id
        int ItemId
        string UserId
        date StartDate
        date EndDate
        int Position
        datetime OfferExpiresAt "nullable until offered"
    }
```

**A few rules the model enforces**

- Two approved bookings for the same item can't overlap, and a booking can't land on a blocked day
- A booking can't be longer than the item's `MaxDays`, and you can't book your own item
- Only members of the item's group can see or book it
- A booking moves forward one step at a time: requested, approved, picked up, returned. It can be cancelled before pick-up
- When an approved booking is cancelled, the first person on the waiting list whose dates now fit gets an offer, which expires after 24 hours and then passes to the next person
- An extension is only allowed if the extra days are free
- A booking still out after its end date becomes overdue, and returning it late counts against the borrower's on-time record

---

## API overview

All endpoints sit under `/api` and need a signed-in user, except sign-up and sign-in (`/health` and `/health/ready` are open too, for monitoring). The full list is in the OpenAPI document at `/openapi/v1.json` when the API runs in development.

| Method               | Route                                               | What it does                                                        |
| -------------------- | --------------------------------------------------- | ------------------------------------------------------------------- |
| `POST`               | `/api/auth/register`, `/api/auth/login`             | Create an account, sign in                                          |
| `GET` `PUT`          | `/api/me`                                           | Your account and display name                                       |
| `GET`                | `/api/me/bookings`, `/api/me/lending`               | What you're borrowing, and requests for your things                 |
| `GET` `POST`         | `/api/groups`                                       | List your groups or create one                                      |
| `POST`               | `/api/groups/join`                                  | Join a group with its invite code                                   |
| `GET`                | `/api/groups/{id}/members`                          | List a group's members                                              |
| `PUT` `DELETE`       | `/api/groups/{id}/members/{userId}`                 | Mark a member as trusted, or remove them (admin only)               |
| `GET` `POST`         | `/api/groups/{id}/items`                            | List a group's items (filter by category and free dates) or add one |
| `GET` `PUT` `DELETE` | `/api/items/{id}`                                   | Read, update or remove an item (owner only for changes)             |
| `GET`                | `/api/items/{id}/availability`                      | Free and booked days for a date range                               |
| `POST` `DELETE`      | `/api/items/{id}/blocked-days`                      | Block out a day, or free it again (`/{day}`; owner only)            |
| `POST`               | `/api/items/{id}/photos/upload-link`                | Get a short-lived link to upload a photo                            |
| `POST`               | `/api/items/{id}/bookings`                          | Request a booking                                                   |
| `POST`               | `/api/bookings/{id}/approve`, `/decline`, `/cancel` | Change a booking's status                                           |
| `POST`               | `/api/bookings/{id}/handover`                       | Confirm a pick-up or return, with a note or photo                   |
| `POST`               | `/api/bookings/{id}/extend`                         | Ask for more days                                                   |
| `POST` `DELETE`      | `/api/items/{id}/waitlist`                          | Join or leave the waiting list                                      |
| `POST`               | `/api/items/{id}/waitlist/claim`                    | Take up the slot you've been offered                                |
| `GET`                | `/api/members/{id}/record`                          | A member's lending record                                           |

Errors come back as standard `ProblemDetails` JSON with a clear message, for example a `400` for a booking longer than the item allows, a `403` when someone who isn't the owner tries to approve, or a `409` when the dates were taken a moment before.

---

## Screenshots

| | |
|---|---|
| ![A group's catalogue, filtered to garden tools that are free on the chosen days](docs/screenshots/catalogue.png) | ![The availability calendar with a pick-up and return day chosen](docs/screenshots/calendar.png) |
| **Catalogue.** Filter by category and by the days you need it | **Calendar.** Free, booked and blocked days, usable with the arrow keys |
| ![An owner's view of a request, showing the borrower's lending record](docs/screenshots/booking.png) | ![A confirmed pick-up with a condition note and photo](docs/screenshots/handover.png) |
| **Request.** The owner sees the borrower's record before approving | **Hand-over.** Both people confirm, with a note and photo |

---

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (current LTS)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/), for the local SQL Server and Azurite. On an Apple Silicon Mac, turn on **Use Rosetta for x86_64/amd64 emulation** in Docker Desktop's settings, since the SQL Server image is built for x64
- The EF Core command line tool: `dotnet tool install --global dotnet-ef`

### 1. Clone and start the database

```sh
git clone https://github.com/joshdavis1771/Shed-Share.git
cd Shed-Share
cp .env.example .env      # then set your own SA_PASSWORD
docker compose up -d
```

`docker-compose.yml` starts SQL Server 2022 on port 1433 and Azurite (a local copy of Azure Blob Storage) on port 10000. The SA password comes from a local `.env` file, which is in `.gitignore`.

### 2. Configure and run the API

```sh
cd src/ShedShare.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=ShedShare;User Id=sa;Password=<your-local-password>;TrustServerCertificate=True"
dotnet user-secrets set "ConnectionStrings:Blobs" "UseDevelopmentStorage=true"
dotnet ef database update --project ../ShedShare.Infrastructure
dotnet watch --launch-profile https
```

The API runs at `https://localhost:5001`. In development it seeds one group, 8 demo members, about 25 items and a mix of past, current and overdue bookings, so the calendar and lending records have something to show. Sign in as `aroha@shedshare.test` (the group's admin) or `ben@shedshare.test` with the password `ShedShare-demo1`.

### 3. Run the front end

```sh
cd web
npm install
npm run dev
```

Open `http://localhost:5173`. Vite proxies `/api` calls to the local API.

### 4. Run the tests

```sh
set -a && source .env && set +a   # the API tests need SA_PASSWORD
dotnet test                       # from the repo root
cd web && npm test                # front end tests
```

The API tests run against a separate `ShedShare_Tests` database on the same SQL Server, which is dropped and rebuilt every run. They include two people racing for the same days, five rounds in a row.

**Accessibility:** axe checks run with the front end tests on the main screens, and the calendar works with the keyboard alone.

---

## Deployment

The cloud environment is defined in `infra/` and deployed by `azure-pipelines.yml`. Nothing is created by hand in the Azure portal, apart from the one-off setup below.

### What Terraform creates

| Resource                                               | Purpose                                                                               |
| ------------------------------------------------------ | ------------------------------------------------------------------------------------- |
| Resource group                                         | Holds everything for one environment, so it can be removed in one go                  |
| App Service plan (Linux, B1) and Web App               | Runs the .NET API and its background service                                          |
| Azure SQL server and database (Basic)                  | The production database                                                               |
| Storage account with a Blob container                  | Item and condition photos                                                             |
| Static Web App (free tier)                             | Hosts the React build                                                                 |
| Key Vault                                              | Stores the database connection string; the Web App reads it with its managed identity |
| Log Analytics workspace and Application Insights       | Logs, request traces and errors                                                       |

The Web App's managed identity is also given access to the Blob container, so no storage key is kept anywhere. Terraform state is kept in an Azure Storage account so the pipeline and my laptop share the same state.

### One-off setup

1. Create a storage account and container for Terraform state (one `az` CLI script, in `infra/bootstrap.sh`)
2. In Azure DevOps, create a project, import this repo (or connect it to GitHub), and add an **Azure Resource Manager service connection** using workload identity federation, so no client secret is stored
3. Give that connection's identity the **Role Based Access Control Administrator** role on the subscription, since Terraform creates role assignments
4. Add an environment named `shedshare-dev` with an approval check, and a variable group with the same name holding `apiBaseUrl` (the `api_url` Terraform output) and `alertEmail`
5. Set your own `name_suffix` in `infra/envs/dev.tfvars` and the state account name in `infra/envs/dev.backend.hcl`

### The pipeline

```
push to main
   │
   ├─ Build and test
   │     dotnet restore, build, test (with code coverage)
   │     npm ci, npm test, npm run build
   │     publish the API and web build as pipeline artifacts
   │
   ├─ Infrastructure
   │     terraform init, validate, plan
   │     manual approval before apply (Azure DevOps environment check)
   │     terraform apply
   │
   └─ Deploy
         run EF Core migrations against Azure SQL (migration bundle)
         deploy the API to App Service
         deploy the web build to Static Web Apps
         smoke test: GET /health/ready returns 200
```

Pull requests run only the build and test stage.

### Cost and clean-up

The setup is chosen to stay inside Azure's free offers where it can (the Static Web Apps free tier). The App Service B1 plan, the SQL database and photo storage have a small monthly cost.

The database is on the Basic tier rather than the serverless free offer. The hourly overdue check would wake a serverless database before it ever reached its one-hour auto-pause, so it would use up the free compute. Moving the checker into a timer-triggered Azure Function (a [stretch goal](#stretch-goals)) is the way back to serverless.

To remove everything:

```sh
cd infra
terraform destroy -var-file=envs/dev.tfvars
```

---

## Roadmap

I'm building this in stages, with each stage ending in something that runs.

- [x] **Stage 1: API skeleton.** .NET 10 solution and projects, `Group`, `Item` and `Booking` entities, CRUD controllers, OpenAPI document. In-memory data to start
- [x] **Stage 2: SQL Server and EF Core.** Docker Compose for SQL Server, `DbContext`, first migration, seed data, then memberships and invite codes
- [x] **Stage 3: Availability and bookings.** The overlap check, blocked days and borrowing limits in plain C#, with unit tests for the edge cases, then the booking steps from request to return
- [x] **Stage 4: Waiting list, extensions and overdue.** Offers that expire and pass along, extension checks, and the `BackgroundService` that marks bookings overdue. Unit tests for each, using a fake clock so time can be moved forward in tests
- [x] **Stage 5: Validation, errors and integration tests.** FluentValidation, `ProblemDetails` errors, `WebApplicationFactory` tests against a test database, including two bookings racing for the same dates
- [x] **Stage 6: Accounts, roles and photos.** ASP.NET Core Identity, bearer tokens, group and owner checks, photo uploads to Blob Storage (Azurite locally), a test proving a non-member can't see a group's items
- [x] **Stage 7: React front end.** Sign in, join a group, browse items, the availability calendar, request and manage bookings, hand-over screens, lending records
- [ ] **Stage 8: Azure with Terraform and Azure DevOps.** Write the Terraform, deploy once from my machine, then move build, Terraform and deploy into `azure-pipelines.yml` with an approval gate. Add the live link to the top of this README. _The Terraform and pipeline are written and validate; the first deploy is still to do_
- [ ] **Stage 9: Polish.** Screenshots in this README, Application Insights alerts for errors, accessibility check on the front end. _Done apart from checking the alerts and accessibility on the live site_

### Stretch goals

- [ ] **Live notifications with SignalR.** Owners see new requests and borrowers see approvals straight away, without refreshing
- [ ] **Redis availability cache.** Cache each item's booked days in Azure Cache for Redis and clear it when a booking changes. Measure the response time against the SQL query
- [ ] **Group activity feed in Cosmos DB.** Write an event ("Sam borrowed the ladder", "The tent is back") to Cosmos DB for each change and show a feed on each group. A good fit for a document store, since events don't need joins
- [ ] **Reminders with Azure Functions.** Move the overdue checker into a timer-triggered Azure Function and add email reminders the day before something is due back
- [ ] **A Vue version of one screen**, to compare it with React

---

## What I'm learning from this

_I'll fill this in as I go: what was hard, what I'd do differently, and what surprised me coming from Node._

---

## License

MIT
