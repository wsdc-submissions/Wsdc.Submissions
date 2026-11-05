# WSDC Submissions API

.NET 10 REST API for validating and submitting WSDC dance competition results.

## What This API Does

Events submit competition results (placements, callbacks, scores) to the WSDC for official point tracking. 

This API:

1. **Validates** submitted event data against WSDC business rules
2. **Persists** validated results to the WSDC points registry

---

## Model Hierarchy

```
EventResultsRequest
└── Event
    ├── id (event key, [UUID]_[YYYYMM]), eventName, eventStartDate, eventEndDate
    ├── venueName, venueAddress1, venueAddress2, venueCity, venueStateOrProvince, venuePostalCode, venueCountry
    ├── Staff[]                                     (must include a Director, ChiefJudge and Scorer)
    │   ├── wsdcId, name, email, phone, correlationId
    │   └── type (Director, ChiefJudge, ChiefJudgeSecondary, RawScoreJudge, Scorer)
    ├── DivisionsRegistry[]                         (2..9, one per skill level or age contest)
    │   ├── type (Newcomer, Novice, Intermediate, Advanced, AllStar, Champions, Masters, Juniors, Sophisticated)
    │   └── Rounds[]                                (1..4, ordered, must include Finals)
    │       ├── type (Prelims, Quarters, Semis, Finals)
    │       ├── scoreCaptureType (Paper | Digital)
    │       └── Competitors[]                       (prelims: one per dancer | finals: one per couple)
    │           ├── callback (p/P/PROMOTED, y/Y/yes/YES, n/N/no/NO, A1, A2, A3) - prelims only
    │           ├── rank                            (prelims: unique per role | finals: unique per round)
    │           ├── Participants[]                  (prelims: 1 | finals: 2, one Leader and one Follower)
    │           │   ├── wsdcId, name, correlationId
    │           │   └── type (Leader, Follower)
    │           └── ScoringEntries[]                (4..20, exactly one raw score from the ChiefJudge or RawScoreJudge)
    │               ├── judgeWsdcId, judgeName, violation, correlationId
    │               ├── judgeType (Judge, ChiefJudge, RawScoreJudge)
    │               └── score (prelims: "10", "4.5", "4.3", "4.2", "0" | finals: placement "1", "2", etc.)
    └── DivisionsNonRegistry[]
```

The authoritative model is [`model.png`](Wsdc.Submissions.Services/Validators/Docs/model.png); the rules enforced against it are documented in [`RULES.md`](Wsdc.Submissions.Services/Validators/Docs/RULES.md).

---

## Contributing

### Prerequisites

Before you can contribute to this project, you'll need:

#### 1. Development Environment

**Choose an IDE** (pick one based on your preference):
- [Visual Studio Code](https://code.visualstudio.com/) - Lightweight, cross-platform
- [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) - Full-featured IDE

#### 2. .NET SDK 10

<details>
<summary><b>macOS</b></summary>

Download and install the .NET 10 SDK:
- [.NET 10 Downloads](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

Verify installation:
```bash
dotnet --version  # Should show 10.x
```
</details>

<details>
<summary><b>Windows</b></summary>

Download and install the .NET 10 SDK:
- [.NET 10 Downloads](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

Verify installation:
```cmd
dotnet --version
```
</details>

#### 3. GitHub Access Token

To commit changes to this repository, you'll need a fine-grained personal access token:

1. Go to [GitHub Settings → Developer settings → Personal access tokens → Fine-grained tokens](https://github.com/settings/tokens?type=beta)
2. Click **"Generate new token"**
3. Configure the token:
   - **Resource owner:** `wsdc-submissions`
   - **Repository access:** Select this repository
   - **Permissions:** Set **Contents** to **Read and write**
   - **Expiration:** Choose an appropriate expiration date
4. Click **"Generate token"** and save it securely

Use this token as your password when pushing commits via HTTPS, or configure it with Git credential manager.

---

### Contribution Workflow

This repository follows a **pull request workflow** with required approvals.

#### Branching Strategy

Create a feature branch from `master` for your changes:

**Branch naming conventions:**
- `feature/description` - New features
- `bugfix/description` - Bug fixes
- `docs/description` - Documentation updates
- `refactor/description` - Code refactoring

**Example:**
```bash
git checkout master
git pull origin master
git checkout -b feature/add-validation-rules
```

#### Making Changes

1. Make your changes and commit with clear messages:
   ```bash
   git add .
   git commit -m "Add validation rules for competitor data"
   ```

2. Push your branch to GitHub:
   ```bash
   git push origin feature/add-validation-rules
   ```

#### Creating a Pull Request

1. Go to the repository on GitHub
2. Click **"Compare & pull request"** for your branch
3. Fill in the PR details:
   - **Title:** Clear, concise description of changes
   - **Description:** What changed, why, and any relevant context
   - Link any related issues
4. Click **"Create pull request"**

#### Review & Approval

- **Required:** 1 approval from a team member before merging
- Any team member can review and approve PRs
- Address any feedback or requested changes
- Once approved, the PR can be merged

#### Merging

After approval, you or another team member can merge the PR:

1. Click **"Merge pull request"** on GitHub
2. Choose merge strategy (typically **"Squash and merge"** for clean history)
3. Delete the branch after merging

---

## Quick Start

### 1. Set the Test API Key

Before running the application, set the `TEST_API_KEY` environment variable:

<details>
<summary><b>macOS / Linux</b></summary>

```bash
export TEST_API_KEY="sk_test_000000000000000000000000000000"
```
</details>

<details>
<summary><b>Windows (PowerShell)</b></summary>

```powershell
$env:TEST_API_KEY="sk_test_000000000000000000000000000000"
```
</details>

<details>
<summary><b>Windows (Command Prompt)</b></summary>

```cmd
set TEST_API_KEY=sk_test_000000000000000000000000000000
```
</details>

### 2. Build and Run

```bash
dotnet build Wsdc.Submissions.sln
cd Wsdc.Submissions.Apps.RestAPI && dotnet run
```

### 3. Test the API

Open `https://localhost:7017/swagger` and use the test key: `sk_test_000000000000000000000000000000`

In Swagger UI: Click 🔓 **Authorize** → Enter the key → Click **Authorize**

---

## 🔌 Key Integration Points

### 1. `IWsdcSubmissionsService`: Submission Logic
This is where you receive the **validated event model** and persist it to the WSDC system:

```csharp
public interface IWsdcSubmissionsService
{
    Task<ServiceResponse<SubmissionResultResponse>> SubmitEventDataAsync(EventResultsRequest request);
}
```

**Current implementation:** `WsdcSubmissionsService`. Implement your persistence logic here to save validated data to WSDC.

---

### 2. `IAccountRepository`: Authentication Backend
Implement this interface to connect to your account/user data store:

```csharp
public interface IAccountRepository
{
    Task<Account?> GetByApiKeyHashAsync(string apiKeyHashLookup);
}
```

**Account model:** `Id` (portal `users.id`), `Name`, `Email`, `HashedApiKey` (BCrypt), `ApiKeyHashLookup` (SHA256), `IsActive`

**Current implementation:** `MySqlAccountRepository` reads `wsdc.users` on the admin UI MySQL database when `ConnectionStrings:Wsdc` is set.
The admin UI writes the bcrypt hash and the SHA-256 lookup. This service only reads them.

Set the connection string in the environment, or in gitignored `appsettings.Development.json`.
Do not commit a password.
Local development uses the same host, port, database, and user as `Wsdc.Backend/.env` (`127.0.0.1:3307`, database `wsdc`).

```bash
export ConnectionStrings__Wsdc="Server=127.0.0.1;Port=3307;Database=wsdc;User ID=...;Password=...;CharSet=utf8mb4;SslMode=Preferred"
```

When that variable is empty, the API uses `InMemoryAccountRepository` and `TEST_API_KEY` so local runs and the unit tests stay unchanged.

---

### 3. `IWsdcRegistryRepository`: Sanctioned Event Lookup
Implement this to let the API check submitted event details against the WSDC's own record:

```csharp
public interface IWsdcRegistryRepository
{
    Task<RegisteredEvent?> GetEventAsync(string eventId);
}
```

**Current implementation:** `NullWsdcRegistryRepository`, which holds no events. Every lookup misses,
so the comparison is skipped and no submission is flagged on the basis of data the service does not
have. Mismatches are reported as warnings rather than errors, because the registry record may be the
stale side.

**To integrate:** Create your implementation and register in `Program.cs`:
```csharp
builder.Services.AddSingleton<IWsdcRegistryRepository, YourWsdcRegistryRepository>();
```

---

## Running the Tests

```bash
dotnet test Wsdc.Submissions.UnitTests/Wsdc.Submissions.UnitTests.csproj
```

Tests tagged `Category=Integration` boot a real web host to check Swagger and OpenAPI generation.
Hosting a repo on a WSL filesystem from a Windows SDK stalls during startup, so exclude them when
working that way:

```bash
dotnet test Wsdc.Submissions.UnitTests/Wsdc.Submissions.UnitTests.csproj --filter "Category!=Integration"
```

The suite is organised in two styles. `Scenarios/` builds a complete, valid submission and breaks one
thing, with a `DEFECT` comment marking the change and naming the error code it should produce.
`Validators/FieldRulesTests` is table-driven, covering the many accepted and rejected values each
field format allows.

---

## Solution Structure

| Project | Purpose |
|---------|---------|
| `Wsdc.Submissions` | Core types (`ServiceResponse<T>`, `ServiceError`), utilities, converters, extensions |
| `Wsdc.Submissions.Models` | DTOs, domain models, and enums for event data |
| `Wsdc.Submissions.Services` | Business logic, validation (FluentValidation), submission services |
| `Wsdc.Submissions.Repositories` | Data access interfaces & implementations (account management, WSDC registry lookup) |
| `Wsdc.Submissions.Apps.RestAPI` | Web API, middleware, Swagger, controllers |
| `Wsdc.Submissions.Apps.DocBuilder` | Documentation generator tool for POCO models |
| `Wsdc.Submissions.UnitTests` | Rule scenarios, field-format tests and Swagger/OpenAPI guards |

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/results/validate` | Validate event data (no submission) |
| `POST` | `/api/results/submit` | Validate and submit event data |
| `GET` | `/api/schemas/results` | Get JSON Schema for request format |

All endpoints require `Authorization` header (except `/swagger`).

**Response format:** `ServiceResponse<T>` with `data`, `hasErrors`, `errors[]`, `hasWarnings` and `warnings[]`

`errors[]` blocks the submission and returns `400`. `warnings[]` does not: findings such as Chart 6 tier
violations are flagged for WSDC follow-up while the submission is still accepted with `200`, so a
successful response can carry both `data` and `warnings`.

---

## Authentication

Include header: `Authorization: Bearer <your-api-key>`

In Swagger UI: Click 🔓 Authorize → enter key → Authorize

---

## Tech Stack

.NET 10 | FluentValidation | NJsonSchema | Serilog | Swashbuckle (OpenAPI) | xUnit | Shouldly

---

## Roadmap

- [ ] Results persistence (update `IWsdcSubmissionsService`)
- [x] Account lookup (`MySqlAccountRepository` when `ConnectionStrings:Wsdc` is set; in-memory otherwise)
- [ ] WSDC registry lookup (replace `NullWsdcRegistryRepository`) so submitted event details can be
      checked against the sanctioned record, and so tier rules can be sized from registered entries
      rather than from the first submitted round
- [ ] Rank verification: apply the prelim callback and finals relative placement algorithms and warn
      when the calculated order disagrees with the submitted rank

