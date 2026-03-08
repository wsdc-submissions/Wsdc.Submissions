# WSDC Submissions API

.NET 8.0 REST API for validating and submitting WSDC dance competition results.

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
    ├── id, name, startDate, endDate, timeZone
    ├── venueName, venueAddress1, venueAddress2, venueCity, venueStateOrProvince, venuePostalCode, venueCountry
    ├── Staff[]
    │   ├── wsdcId, name, email, phone
    │   └── type (Director, ChiefJudge, ChiefJudgeSecondary, RawScoreJudge, Scorer)
    ├── DivisionsRegistry[]
    │   ├── type, typeSecondary
    │   └── Rounds[]
    │       ├── type (Prelims, Quarters, Semis, Finals)
    │       ├── scoreCaptureType (Digital | Paper)
    │       └── Competitors[]
    │           ├── callback (Yes, No, Alt) — prelims only
    │           ├── rank
    │           ├── Participants[]
    │           │   ├── wsdcId, name
    │           │   └── type (Leader, Follower)
    │           └── Judges[]
    │               ├── wsdcId, name, violation
    │               └── score (prelims: "10", "4.5", "4.3", "4.2", "0" | finals: placement "1", "2", etc.)
    └── DivisionsNonRegistry[]
```

---

## Contributing

### Prerequisites

Before you can contribute to this project, you'll need:

#### 1. Development Environment

**Choose an IDE** (pick one based on your preference):
- [Visual Studio Code](https://code.visualstudio.com/) — Lightweight, cross-platform
- [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/) — Full-featured IDE

#### 2. .NET SDK 8.0

<details>
<summary><b>macOS</b></summary>

Download and install the .NET 8 SDK:
- [.NET 8.0 Downloads](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Direct download: .NET SDK 8.0.417 for macOS (x64)](https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.417/dotnet-sdk-8.0.417-osx-x64.pkg)

Verify installation:
```bash
dotnet --version  # Should show 8.0.x
```
</details>

<details>
<summary><b>Windows</b></summary>

Download and install the .NET 8 SDK:
- [.NET 8.0 Downloads](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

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
- `feature/description` — New features
- `bugfix/description` — Bug fixes
- `docs/description` — Documentation updates
- `refactor/description` — Code refactoring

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

### 1. `IWsdcSubmissionsService` — Submission Logic
This is where you receive the **validated event model** and persist it to the WSDC system:

```csharp
public interface IWsdcSubmissionsService
{
    Task<ServiceResponse<object>> SubmitEventDataAsync(EventResultsRequest request);
}
```

**Current implementation:** `WsdcSubmissionsService` — Implement your persistence logic here to save validated data to WSDC.

---

### 2. `IAccountRepository` — Authentication Backend
Implement this interface to connect to your account/user data store:

```csharp
public interface IAccountRepository
{
    Task<Account?> GetByApiKeyHashAsync(string apiKeyHashLookup);
}
```

**Account model:** `Id`, `Name`, `Email`, `HashedApiKey` (BCrypt), `ApiKeyHashLookup` (SHA256), `IsActive`

**Current implementation:** `InMemoryAccountRepository` (dev/testing only)

**To integrate:** Create your implementation and register in `Program.cs`:
```csharp
builder.Services.AddScoped<IAccountRepository, YourDatabaseAccountRepository>();
```

---

## Solution Structure

| Project | Purpose |
|---------|---------|
| `Wsdc.Submissions` | Core types (`ServiceResponse<T>`, `ServiceError`), utilities, converters, extensions |
| `Wsdc.Submissions.Models` | DTOs, domain models, and enums for event data |
| `Wsdc.Submissions.Services` | Business logic, validation (FluentValidation), submission services |
| `Wsdc.Submissions.Repositories` | Data access interfaces & implementations (account management) |
| `Wsdc.Submissions.Apps.RestAPI` | Web API, middleware, Swagger, controllers |
| `Wsdc.Submissions.Apps.DocBuilder` | Documentation generator tool for POCO models |

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/results/validate` | Validate event data (no submission) |
| `POST` | `/api/results/submit` | Validate and submit event data |
| `GET` | `/api/schemas/results` | Get JSON Schema for request format |

All endpoints require `Authorization` header (except `/swagger`).

**Response format:** `ServiceResponse<T>` with `data`, `hasErrors`, and `errors[]`

---

## Authentication

Include header: `Authorization: Bearer <your-api-key>`

In Swagger UI: Click 🔓 Authorize → enter key → Authorize

---

## Tech Stack

.NET 8.0 | FluentValidation | NJsonSchema | Serilog | Swashbuckle (OpenAPI)

---

## Roadmap

- [ ] Results persistence (update `IWsdcSubmissionsService`)
- [ ] Account lookup (replace `InMemoryAccountRepository`)

