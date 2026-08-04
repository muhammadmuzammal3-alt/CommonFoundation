# CommonFoundation

CommonFoundation is the UnixFor platform: a .NET 5 microservice backend behind an API gateway,
paired with a React single-page admin application. It manages hardware, service points, users and
privileges, transactions, machine availability, and dynamic reporting across four functional
applications — Common Foundation, Total Care, Transaction Server, and Reports Manager.

This repository contains both halves of the platform:

| Folder | What it is | Stack |
| --- | --- | --- |
| [`CommonFoundation_Server/`](CommonFoundation_Server) | Backend microservices, gateway, domain, SQL scripts, tools | .NET 5, EF Core, SQL Server, RabbitMQ, Ocelot |
| [`CommonFoundation_Web/`](CommonFoundation_Web) | Admin web client | React 16, Redux, Create React App (rewired), SCSS |

Each folder keeps its own original README with deeper, component-specific notes:
[server](CommonFoundation_Server/README.md) · [web](CommonFoundation_Web/README.md).

---

## Architecture

Every service is independent and talks to the others over a RabbitMQ event bus — services do not
call each other directly and are unaware of the gateway (monitoring is the one exception). The
Ocelot gateway is the single public entry point and is where authentication and authorization are
enforced.

```mermaid
flowchart TB
    Web["CommonFoundation_Web<br/>React SPA :3000"] --> GW["CF.Api.Gateway<br/>Ocelot · authN/authZ · :9000"]

    GW --> Auth["CF.Auth.Api :6006"]
    GW --> CF["CF.CommonFoundation.Api :6004"]
    GW --> TC["CF.TotalCare.Api :6009"]
    GW --> TS["CF.TransactionServer.Api :6101"]
    GW --> RM["CF.ReportsManager.Api :7101"]
    GW --> Mon["CF.Monitoring.Api :6010"]

    Auth -.-> BUS(["RabbitMQ event bus"])
    CF -.-> BUS
    TC -.-> BUS
    TS -.-> BUS
    Mon -.-> BUS
    BUS -.-> Audit["CF.Audit.Api :6001"]
    BUS -.-> Comm["CF.Communication.Api :9101"]

    Auth --> DB[("SQL Server")]
    CF --> DB
    TC --> DB
    TS --> DB
    Audit --> DB
```

### Backend services

| Service | Port | Responsibility |
| --- | --- | --- |
| `CF.Api.Gateway` | 9000 | Ocelot gateway; authentication, authorization, route screening |
| `CF.Auth.Api` | 6006 | Authentication, roles, screen privileges, JWT issuing |
| `CF.CommonFoundation.Api` | 6004 | Core configuration: hardware, service points, locations, holiday profiles, working schedules |
| `CF.TotalCare.Api` | 6009 | Machine status per service point, availability reporting, dashboards |
| `CF.TransactionServer.Api` | 6101 | Transaction ingestion, processing, and static transaction reports |
| `CF.ReportsManager.Api` | 7101 | Dynamic reporting configuration (DevExpress report designer backend) |
| `CF.Monitoring.Api` | 6010 | Health monitoring of all services; raises alerts via the communication API |
| `CF.Audit.Api` | 6001 | Consumes audit events from the bus and persists/serves audit logs |
| `CF.Communication.Api` | 9101 | Outbound communication (email today; SMS/call planned) |

### Supporting projects

- **Domain** — `CF.Domain.Core`, `CF.TotalCare.Domain`, `CF.TransactionServer.Domain`: EF Core
  code-first entities (`*Entity`) and migrations.
- **Infrastructure** — `CF.EventBus.RabbitMQ` (event bus) and gateway support libraries.
- **Shared** — `CF.Core`, `CF.Shared.Models`, `CF.Shared.Mvc` (generic response base controller),
  `CF.Shared.Services`, `CF.AssetsManager` (cloud/local asset storage), `CF.HealthChecks`,
  `CF.Communication.Core`.
- **Tools** — `CF.PasswordEncryptionTool` (produces the encrypted values used in config),
  `CF.ReportDesigner`, `WebSocketClient/TMA` (simulated Terminal Management Agent).
- **`SQL_SCRIPTS/`** — numbered database scripts, run in order.

---

## Prerequisites

- [.NET 5 SDK](https://dotnet.microsoft.com/download/dotnet/5.0) (two tool projects target `net5.0-windows`)
- SQL Server or SQL Server Express
- [RabbitMQ](https://www.rabbitmq.com/download.html) (defaults to `localhost`, user `guest`)
- [Node.js 14.17.3](https://nodejs.org/) with npm or yarn
- Visual Studio 2019/2022 or the .NET CLI

---

## Getting started — backend

**1. Create the databases.** Run the scripts in `CommonFoundation_Server/SQL_SCRIPTS/` in numeric
order (`001_*`, `002_*`, …), then the `Set Default Values*.sql` scripts. They create four databases:

```
CommonFoundation   CommonFoundationAudit   TransactionServer   TotalCare
```

**2. Fill in configuration.** Every `appsettings.json` ships with credential fields blanked — see
[Configuration & secrets](#configuration--secrets) below.

**3. Run the services.** Set multiple startup projects in Visual Studio (the gateway plus every API
you need), or from the CLI:

```bash
cd CommonFoundation_Server/CF.Api.Gateway && dotnet run
# repeat per service, e.g.
cd CommonFoundation_Server/CF.Auth.Api    && dotnet run
```

**4. Log in.** The seeded administrator account is:

```http
POST http://localhost:9000/api/v1/login
Content-Type: application/json

{ "userName": "admin", "password": "Admin!23" }
```

The response carries a `token`; send it as `Authorization: Bearer <token>` on subsequent calls.
Change this password before any non-local deployment. All other endpoints are browsable through
each service's Swagger UI.

### Scaffolding entities from an existing database

```powershell
scaffold-dbcontext "Data Source=.\SQLEXPRESS;Initial Catalog={Database_Name};Integrated Security=True" `
  Microsoft.EntityFrameworkCore.SqlServer `
  -OutputDir Entities -ContextDir Database -Project CF.{Project_Name}.Domain -NoOnConfiguring -Force
```

---

## Getting started — web

```bash
cd CommonFoundation_Web
npm install          # or: yarn
npm start            # or: yarn start   → http://localhost:3000
npm run build        # or: yarn build   → production bundle in build/
```

Point the client at your backend in `public/config.js`:

```js
const serverBaseURL = "http://localhost:9000";   // your gateway
```

`config.js` is loaded at runtime, so the base URL can be changed on a deployed build without
rebuilding. Supported UI languages (English, Greek, Spanish) are declared in the same file;
translation resources live in `src/translations/`.

The web `package.json` also defines `docker` / `docker:prod` scripts that expect a
`docker-compose.yml` one level above the web folder; those compose files are not part of this
repository. A `Dockerfile` for the gateway is included at
`CommonFoundation_Server/CF.Api.Gateway/Dockerfile`.

### Web source layout

```
src/
  applications/   CommonFoundation · TotalCare · TransactionServer · ReportsManager screens
  container/      layout, routing, app shell
  redux/          store, reducers, actions
  services/       API clients, auth, user preferences
  shared/         reusable components
  system/         cross-cutting helpers
  translations/   i18next locale resources
  scss/           styles
```

---

## Configuration & secrets

**No live credentials are committed to this repository.** Every secret-bearing field in
`appsettings.json`, `appsettings.Development.json`, and `.env` has been emptied, and the Google Maps
key formerly hardcoded in `public/index.html` and `Views/Locations/Tabs/GeneralTab.jsx` now reads
from `REACT_APP_GOOGLE_API_KEY`. You must supply your own values before the platform will run.

### Backend — `appsettings.json` per service

| Setting | Used by | Notes |
| --- | --- | --- |
| `DBConnections.LocalDB.Password` | all data services | Encrypted value — generate with `CF.PasswordEncryptionTool` |
| `RabbitMq.UserName` / `RabbitMq.Password` | all bus participants | Password is encrypted; default dev user is `guest` |
| `Jwt.SecretKey` | gateway, auth API | **Must be identical in both**, or issued tokens will not validate |
| `S3StorageSettings.AwsKey` / `.AwsSecretKey` | CommonFoundation, TotalCare | S3 asset storage via `CF.AssetsManager`; only needed when `UseStorage` is `S3Storage` |
| `Email.SMTP.Username` / `.Password` / `.From` | communication API | Password is encrypted |
| `connectionStrings.*` | reports manager | DevExpress XPO connection strings |

Database, RabbitMQ, and SMTP passwords are **not** plaintext — they are AES values produced by
`CF.PasswordEncryptionTool`. Run that tool on your password and paste the result.

Prefer keeping real values out of the tracked files entirely: `.gitignore` already excludes
`appsettings.Local.json`, `appsettings.*.Local.json`, `secrets.json`, and `.env.local`, and .NET
user-secrets (`dotnet user-secrets set "Jwt:SecretKey" "…"`) works well for local development.

### Web — `.env`

| Variable | Purpose |
| --- | --- |
| `REACT_APP_GOOGLE_API_KEY` | Google Maps JS API + geocoding (locations screen) |
| `REACT_APP_CALENDAR_API_KEY` | Google Calendar API for holiday profiles |
| `REACT_APP_JS_REPORT_URL` / `_UNAME` / `_PASS` | jsreportonline export service |
| `REACT_APP_JS_REPORT_TABLE_EXPORT` | jsreport template id used for table export |
| `REACT_APP_PAYLOAD`, `REACT_APP_USER_COLUMN_PREFERENCES` | local-storage key names |
| `REACT_APP_PAGE_SIZE` | default grid page size |

Because Create React App inlines `REACT_APP_*` at build time, anything placed here ends up in the
shipped bundle. Restrict the Google keys by HTTP referrer, and never put a backend secret in `.env`.

---

## Conventions

- Entities that map to a table are suffixed `Entity` and live under an `Entities/` folder.
- The domain follows EF Core code-first; migrations live alongside the domain projects, and matching
  SQL scripts are added to `SQL_SCRIPTS/` with an incrementing numeric prefix.
- API controllers derive from the shared MVC base controller, so every response uses the same
  `{ status, payload, message, errors }` envelope.
- Audit logging is asynchronous: producers publish to RabbitMQ, and the audit API's consumer persists
  the entries.

---

## License

No license file is present. All rights are reserved by the project owner unless stated otherwise.
