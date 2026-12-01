# CLAUDE.md — VISANION backend

These rules are **mandatory**. Follow them when writing new code and when reviewing or refactoring existing code.

VISANION is a web platform that prepares people for US visa interviews: an AI consul runs mock interviews,
writes a feedback report and cross-checks the user's documents. This repository is its backend API.
The frontend (Next.js) lives in a separate repository and talks to this API only over HTTP.

The user writes in Uzbek; answer in Uzbek. Code, identifiers, commit messages and this file are in English.

The goal is code that matches the existing architecture and conventions, not code that "works somehow".
If a request is ambiguous, choose the option that keeps the architecture consistent. Ask only when a
business requirement is genuinely unclear.

Product boundaries that code must respect everywhere:
- VISANION is **not** a consulate, gives **no** visa guarantee and **no** legal advice.
- The AI never helps invent facts, forge documents or deceive a consular officer.
- Passports, bank statements and interview answers are highly sensitive. Privacy is a core requirement, not an extra (section 13).

---

## 1. Stack

- target .NET 10 LTS (`net10.0`), C# 14, ASP.NET Core **minimal APIs** (no MVC controllers)
- built with the .NET 10 SDK, pinned in `global.json` (`10.0.404`, `rollForward: latestFeature`)
- `TargetFramework` and `LangVersion` (`14`) are set once in `Directory.Build.props`; do not use C# 15 features
  (union types, closed hierarchies) while the target is `net10.0`
- every package version stays on the `10.x` line that matches the target (EF Core, ASP.NET Core, `Microsoft.Extensions.*`)
- PostgreSQL via Npgsql, snake_case naming (`EFCore.NamingConventions`)
- **EF Core for writes only, Dapper for reads only**
- MediatR (CQRS), FluentValidation
- Serilog (structured logging only)
- accounts in **Keycloak** 26 (realm `visanion`, run locally through `docker-compose.yml`); the Users module talks
  to it over HTTP, the API validates Keycloak's JWT access tokens (RS256, OIDC discovery); role-based policies
- Mailpit as the local SMTP server for Keycloak's emails
- Hangfire for background and recurring jobs (PostgreSQL storage, `hangfire` schema)
- Claude (Anthropic API) or Gemini behind `ILanguageModel`, chosen by which key is configured (section 10)
- S3-compatible object storage (RustFS locally; MinIO no longer publishes free images) behind `IFileStorage`
- xUnit + hand-written fakes for unit tests, NetArchTest for architecture tests
- `SonarAnalyzer.CSharp` on every project, `Nullable` and `ImplicitUsings` enabled (`Directory.Build.props`)

---

## 2. Architecture: Clean Architecture inside a modular monolith

One deployable API, split into **modules**. Each module is a bounded context built so it can later be
extracted into its own service. Modules talk to each other only through explicit contracts.

### 2.1 Repository layout

```text
src/
  API/
    Visanion.Api/                 composition root: Program.cs, Extensions/, Middleware/, appsettings*.json
  Common/
    Visanion.Common.Domain/
    Visanion.Common.Application/
    Visanion.Common.Infrastructure/
    Visanion.Common.Presentation/
    tests/
      Visanion.Common.Tests/      shared test helpers, referenced by every test project
  Modules/
    <Module>/
      Visanion.Modules.<Module>.Domain/
      Visanion.Modules.<Module>.Application/
      Visanion.Modules.<Module>.Infrastructure/
      Visanion.Modules.<Module>.Presentation/
      Visanion.Modules.<Module>.<OtherModule>/        adapter, only when needed (see 4.2)
      Visanion.Modules.<Module>.IntegrationEvents/    event contracts other modules consume (see 4.3)
      test/
        Visanion.Modules.<Module>.ArchitectureTests/
        Visanion.Modules.<Module>.UnitTests/
test/
  Visanion.ArchitectureTests/     solution-wide rules (module isolation, folder rules)
  Visanion.Evals/                 AI quality checks against the real model (section 10.7), not part of CI
keycloak/
  realms/visanion-realm.json      imported on Keycloak's first start: clients, roles, User Profile, local admin
docker-compose.yml                local infrastructure: PostgreSQL, Keycloak, Mailpit, RustFS (S3-compatible storage)
global.json
Directory.Build.props
.editorconfig
visanion.slnx
```

### 2.2 The four layers of a module

| Layer | Contains | May depend on |
|---|---|---|
| Domain | entities, `<Entity>Errors`, repository interfaces, enums of an aggregate | `Common.Domain` only |
| Application | commands, queries, handlers, validators, read DTOs, prompt renderers, `Abstractions/` | its Domain, `Common.Application` |
| Infrastructure | `DbContext`, EF configurations, repositories, migrations, `CurrentUser`, implementations of abstractions, jobs, `<Module>Module.cs` | Application, Domain, `Common.Infrastructure` |
| Presentation | endpoints, request records, integration event handlers | Application, `Common.Presentation` |

`Visanion.Api` composes everything.

**Forbidden:**
- Domain depending on Application, Infrastructure, Presentation or EF Core
- Application touching a `DbContext`, HTTP types, the Anthropic SDK, the S3 client or persistence configuration
- Presentation depending on Infrastructure
- business logic in Presentation or in the API host
- persistence concerns leaking into Domain

Each module's `ArchitectureTests` project checks these rules.

Every project has an `AssemblyReference`:

```csharp
namespace Visanion.Modules.Interviews.Application;

using System.Reflection;

public static class AssemblyReference
{
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
```

Application and Infrastructure expose internals to the unit tests:

```xml
<ItemGroup>
  <InternalsVisibleTo Include="Visanion.Modules.Interviews.UnitTests" />
</ItemGroup>
```

### 2.3 VISANION modules

| Module | Schema | Owns | Reference for |
|---|---|---|---|
| Users | `users` | Keycloak accounts (the only module that calls Keycloak), sign-in, profiles, onboarding answers, roles, consents, account deletion | consent and identity rules |
| Catalog | `catalog` | countries, visa types, question bank and its translations, library articles, versioned prompts | admin-edited content |
| Interviews | `interviews` | interviews, messages, feedback reports | **reference module**: copy its shape |
| Documents | `documents` | uploaded documents, extracted fields, document checks, automatic deletion | file and AI-extraction work |
| Billing | `billing` | packages, subscriptions, payments, usage quotas, AI usage and cost | money and limits |
| Audit | `audit` | audit entries for admin access to private data | outbox consumers |

Later phases add modules the same way (`Mentors`, `Bookings`); they never extend an existing module with
an unrelated aggregate. A new country (Japan, UK, Canada) is **data in Catalog**, never a new module or a
code branch.

---

## 3. Common is the shared kernel

Common holds cross-cutting building blocks and the third-party libraries behind them. Modules do not
bring in their own infrastructure patterns. **Check Common before writing something generic in a module.**

| Area | Types |
|---|---|
| Result / errors | `Result`, `Result<T>`, `Error`, `ErrorType`, `ValidationError`, `FieldError`, `LocalizedMessage` |
| Messaging | `ICommand`, `ICommand<T>`, `ICommandHandler`, `IQuery<T>`, `IQueryHandler`, `IPagedListQuery<T>`, `IPagedListQueryHandler`, `IStreamCommand<T>` |
| Pipeline | `ExceptionHandlingPipelineBehavior`, `RequestLoggingPipelineBehavior`, `ValidationPipelineBehavior`, `StreamLoggingPipelineBehavior` |
| Events | `IIntegrationEvent`, `IntegrationEvent`, `IntegrationEventHandler<T>`; Infrastructure `OutboxMessage`, `ApplyOutbox`, `AddOutboxProcessor`, `AddIntegrationEventHandlers` |
| Paging | `PagingRequest<T>`, `PagedList<T>` |
| Data | `IDbConnectionFactory` (Dapper), `LikePatterns` (escaped `ILIKE` search), Dapper type handlers |
| Time | `IDateTimeProvider`, `ITimeZoneContext` |
| Validation | `RuleBuilderExtensions` (`WithError`, `CountryCode`, `PhoneNumber`, `LanguageCode`, `CurrencyCode`, ...) |
| Authorization | `Roles`, `Policies`, `ClaimsPrincipal` helpers, `TokenClaims`, Keycloak token validation and realm role mapping |
| AI | `ILanguageModel`, `ModelRequest`, `ModelReply`, `ModelChunk`, `ModelUsage`, `ModelTier`; Infrastructure `AnthropicLanguageModel` |
| Files | `IFileStorage`, `StoredFile`; Infrastructure `S3FileStorage` |
| Presentation | `IEndpoint`, `AddEndpoints` / `MapEndpoints`, `ApiResults.ToResponse`, `RateLimitPolicies` |

`ILanguageModel` and `IFileStorage` are in Common because Interviews and Documents both need them.

Good candidates for Common: cross-cutting abstractions, generic behaviors, shared validation rules,
auth primitives, enums more than one module needs.

Bad candidates: anything one module owns: its errors, DTOs, repositories, commands, queries and prompts.
Speech-to-text and text-to-speech belong to Interviews only, so they stay there.

**Do not add to Common "in case a module needs it later".** Add a piece when the first module actually needs it.

### 3.1 Result

```csharp
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success() => new(true, Error.None);
    public static Result<TValue> Success<TValue>(TValue data) => new(data, true, Error.None);
    public static Result Failure(Error error) => new(false, error);
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}

public class Result<TValue> : Result
{
    public TValue Data => IsSuccess ? _data! : throw new InvalidOperationException("...");

    public static implicit operator Result<TValue>(TValue? data) =>
        data is not null ? Success(data) : Failure<TValue>(Error.NullValue);
}
```

### 3.2 Messaging

```csharp
public interface ICommand : IRequest<Result>, IBaseCommand;
public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand;
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
public interface IPagedListQuery<TResponse> : IRequest<PagedList<TResponse>>;
public interface IStreamCommand<TChunk> : IStreamRequest<TChunk>, IBaseCommand;
```

MediatR is registered once in Common with the three behaviors in this order: exception handling,
request logging, validation. Stream commands get `StreamLoggingPipelineBehavior` only (section 10.4).
Validators are registered with `includeInternalTypes: true`.

---

## 4. Modules are boundaries

- A module **never references another module's projects**, except another module's `.IntegrationEvents` contracts.
- **Never query another module's schema with SQL**, and never share entities between modules.
- No table in one schema references a table in another; keep the other module's id as a plain column (`UserId`).
- `test/Visanion.ArchitectureTests` enforces module isolation.

### 4.1 When to use what

| Need | Use | VISANION example |
|---|---|---|
| Module A needs an answer from B **now** | adapter (4.2) | Interviews asks Billing whether the user may start an interview |
| B must react to a fact after A saved, A must not wait or depend on B | integration event (4.3) | Billing consumes a credit after `InterviewFinished` |
| Telling people something happened (notifications) | request sent as an integration event (4.4) | payment receipt email |
| Recording admin access to private data | audit request sent as an integration event (4.4) | admin opens a user's interview |

### 4.2 Cross-module calls go through adapter projects

When module A needs something from module B:

1. A declares what it needs in its Application layer:
   `Visanion.Modules.A.Application/Abstractions/B/IBService.cs` (plus the small records it returns)
2. An adapter project `src/Modules/A/Visanion.Modules.A.B/` implements it by sending **B's own query or command**
   through MediatR `ISender`. Only the adapter references B's Application project.
3. A's Infrastructure registers it: `services.AddScoped<IBService, BService>()`.

Adapters VISANION needs:

| Consumer | Adapter interface | Answers |
|---|---|---|
| Interviews | `ICatalogService` | active prompt version, questions for a visa type and language |
| Interviews | `IUsersService` | the onboarding profile used as interview context |
| Interviews | `IBillingService` | whether the user may start an interview |
| Interviews | `IDocumentsService` | extracted document facts used as interview context |
| Documents | `ICatalogService` | active document-check prompt, required documents per visa type |
| Documents | `IUsersService` | whether the user gave AI-processing consent |
| Documents | `IBillingService` | whether the user may run a document check |

```csharp
namespace Visanion.Modules.Interviews.Application.Abstractions.Billing;

using Visanion.Common.Domain;

public interface IBillingService
{
    Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed record InterviewAllowance(bool CanStart, int RemainingInterviews);
```

```csharp
namespace Visanion.Modules.Interviews.Billing;

using MediatR;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Allowances.GetInterviewAllowance;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;

public sealed class BillingService(ISender sender) : IBillingService
{
    public async Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var allowance = await sender.Send(new GetInterviewAllowanceQuery(userId), cancellationToken);

        return allowance.IsSuccess
            ? Result.Success(new InterviewAllowance(allowance.Data.CanStart, allowance.Data.RemainingInterviews))
            : Result.Failure<InterviewAllowance>(allowance.Error);
    }
}
```

The adapter maps B's DTOs to A's own records, so A never sees B's types.

### 4.3 Integration events (transactional outbox)

- The contract lives in `src/Modules/<Producer>/Visanion.Modules.<Producer>.IntegrationEvents/`, which depends only on `Common.Application`.
- An event carries **plain values and ids**, never another module's enum or entity (an enum travels as its name),
  and **never personal data**: no names, document fields, answers or prompt text.
- The producer adds the event through its own `Abstractions/Events/IEventOutbox` **before** `SaveChangesAsync`,
  so it lands in `<schema>.outbox_messages` in the same transaction.
- The producer's Infrastructure calls `modelBuilder.ApplyOutbox()` and `services.AddOutboxProcessor(Schemas.X)`.
- A consumer handles it in `Presentation/IntegrationEvents/<Event>Handler.cs`, deriving from
  `IntegrationEventHandler<TEvent>` and **sending exactly one command**; the module calls
  `AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly)`.
- A module may consume its own events. This is how slow AI work leaves the request (section 11).
- Delivery is **at least once**: every consumer command must be safe to run twice (idempotent).

VISANION events:

| Event | Producer | Consumers |
|---|---|---|
| `InterviewFinishedIntegrationEvent` | Interviews | Interviews (`GenerateFeedbackCommand`), Billing (`ConsumeInterviewCreditCommand`) |
| `AiUsageRecordedIntegrationEvent` | Interviews, Documents (each its own contract) | Billing (`RecordAiUsageCommand`) |
| `DocumentUploadedIntegrationEvent` | Documents | Documents (`AnalyzeDocumentCommand`) |
| `PaymentCompletedIntegrationEvent` | Billing | Billing (`GrantPackageCommand`) |
| `UserDeletedIntegrationEvent` | Users | every module (`Delete<Module>DataForUserCommand`) |

```csharp
namespace Visanion.Modules.Interviews.IntegrationEvents;

using Visanion.Common.Application.EventBus;

public sealed record InterviewFinishedIntegrationEvent(
    Guid Id,
    DateTime OccurredOnUtc,
    Guid InterviewId,
    Guid UserId,
    string VisaTypeCode)
    : IntegrationEvent(Id, OccurredOnUtc);
```

```csharp
namespace Visanion.Modules.Billing.Presentation.IntegrationEvents;

internal sealed class InterviewFinishedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<InterviewFinishedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        InterviewFinishedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(
            new ConsumeInterviewCreditCommand(integrationEvent.InterviewId, integrationEvent.UserId),
            cancellationToken);
}
```

`ConsumeInterviewCreditCommand` is idempotent by `InterviewId`: a second delivery finds the credit already
consumed and returns success.

```csharp
internal sealed class EventOutbox(InterviewsDbContext dbContext) : IEventOutbox
{
    public void Add(IIntegrationEvent integrationEvent)
    {
        dbContext.Set<OutboxMessage>().Add(OutboxMessage.Create(integrationEvent));
    }
}
```

### 4.4 Side effects that ride the outbox (notifications, audit)

Notifications and audit entries are **requests sent as integration events**, not adapter calls:

- The module keeps `Abstractions/Notifications/INotificationService` (or `Abstractions/Auditing/IAuditLog`)
  in Application and its implementation in Infrastructure, which turns the record into an event and adds it to the outbox.
- The handler calls it **before** its own `SaveChangesAsync`, never after, so the request commits or rolls back with the change.
- Audit snapshots carry ids, roles and statuses, never names, emails, phone numbers, passwords, document
  contents, extracted fields, interview answers or prompt text.

Admin access to a user's private content (an interview transcript, a document check) is a **command**,
not a query: `ViewUserInterviewCommand` adds an audit request to the outbox, saves once, then reads the
response with Dapper and returns it. Plain admin lists (users, payments, AI cost) stay queries.

---

## 5. Technology decisions

### 5.1 EF Core is for writes only
Inserts, updates, deletes and state changes go through EF Core, a repository and `IUnitOfWork`.
**No EF Core for lists, search screens, reports or other reads.**

### 5.2 Dapper is for reads only
Lists, details, lookups and reports use Dapper through `IDbConnectionFactory`. **No writes through Dapper.**

### 5.3 Repositories serve the write side
A repository interface sits in Domain, its implementation is `internal sealed` in Infrastructure.
It loads one aggregate for a write or checks existence (`GetAsync`, `GetByUserIdAsync`, `IsCodeTakenAsync`)
and adds or removes (`Insert`, `Remove`). **It never returns lists or read models**; those are Dapper queries in Application.

### 5.4 Unit of Work
Persist with `IUnitOfWork.SaveChangesAsync` **once per handler**. The module's `DbContext` implements `IUnitOfWork`.

### 5.5 MediatR and CQRS
Every use case is a command, a query or a stream command. The command and its handler are **in one file**;
the query and its handler are in one file. The validator is a sibling file, `<Command>Validator.cs`.

### 5.6 FluentValidation
Input validation lives in validators and runs through `ValidationPipelineBehavior`, not in endpoints or handlers.
It runs for every request that returns a `Result` (commands and `IQuery` queries). Paged lists (`IPagedListQuery`)
return `PagedList` and cannot fail; `PagingRequest` clamps their paging instead, so they get no validator.
Stream commands are not validated by the pipeline; the command that starts the turn validates the input (section 10.4).
Use `.WithError(<Entity>Errors.X)` so the client gets the same localized error as from a handler.
Common rules (`CountryCode()`, `PhoneNumber()`, ...) let an empty value through; add `NotEmpty()` when the field is required.
User free text (an interview answer) has a maximum length constant in the validator; the model never receives unbounded input.

### 5.7 Logging
Serilog, structured only: `logger.LogInformation("Processing request {RequestName}", requestName)`.
Never string interpolation in log messages. **Log ids, never content** (section 13).

### 5.8 JSON
System.Text.Json (ASP.NET Core default). Do not bring in Newtonsoft.Json unless an external API forces it, and keep it there.

### 5.9 Sonar
`SonarAnalyzer.CSharp` runs on every project. Write code it accepts: meaningful names, small methods,
constants instead of magic values, no duplication, no dead code.

### 5.10 No comments
**Do not write comments in C# code**: no `//`, no `/* */`, no `///`.
If code seems to need a comment, change the code: a better name, an extracted method, a named constant.

| What | Where instead |
|---|---|
| Why a change was made | the commit message |
| How a module works and why | the module's section in `README.md` |
| A decision with rejected alternatives | the commit message and `README.md` |
| What a prompt must do | the prompt's description in Catalog and its eval cases |

Generated files (EF migrations) are the exception; never edit them by hand.

---

## 6. Layer-by-layer rules

### 6.1 Domain

Contains entities, repository interfaces and `<Entity>Errors`.

**One folder, one aggregate:** every folder in a Domain project holds one entity, its `<Entity>Errors`, its
`I<Entity>Repository` and the enums only that aggregate uses, and nothing else.

What does not fit goes elsewhere:
- calculators, scoring rules, prompt renderers, constant classes, read records → Application, in the feature that uses them
- a child entity (`InterviewMessage`) → its own folder, changed only through the root
- a repository method returning a read model → a Dapper query in Application

Entity style:
- `sealed class`, `Guid Id`
- a static `Create(...)` factory (or a domain verb such as `Start`)
- **explicit methods for each change** (`AddAnswer`, `Finish`, `AttachFeedback`); handlers call these instead of setting properties
- time comes in as a `DateTime utcNow` parameter; **entities never read a clock**
- `CreatedOnUtc` / `UpdatedOnUtc` where the record changes over time
- a rule the entity owns returns `Result` (`return Result.Failure(InterviewErrors.AlreadyFinished)`)
- child collections are a private `List<T>` exposed as `IReadOnlyCollection<T>`

```csharp
namespace Visanion.Modules.Interviews.Domain.Interviews;

using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.InterviewMessages;

public sealed class Interview
{
    private readonly List<InterviewMessage> _messages = [];

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string VisaTypeCode { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public InterviewDifficulty Difficulty { get; set; }
    public InterviewMode Mode { get; set; }
    public Guid PromptVersionId { get; set; }
    public InterviewStatus Status { get; set; }
    public IReadOnlyCollection<InterviewMessage> Messages => _messages;
    public DateTime StartedOnUtc { get; set; }
    public DateTime? FinishedOnUtc { get; set; }

    public static Interview Start(
        Guid userId,
        string visaTypeCode,
        string language,
        InterviewDifficulty difficulty,
        InterviewMode mode,
        Guid promptVersionId,
        DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            VisaTypeCode = visaTypeCode,
            Language = language,
            Difficulty = difficulty,
            Mode = mode,
            PromptVersionId = promptVersionId,
            Status = InterviewStatus.InProgress,
            StartedOnUtc = utcNow
        };

    public bool IsOwnedBy(Guid userId) => UserId == userId;

    public Result Finish(DateTime utcNow)
    {
        if (Status != InterviewStatus.InProgress)
        {
            return Result.Failure(InterviewErrors.AlreadyFinished);
        }

        Status = InterviewStatus.Finished;
        FinishedOnUtc = utcNow;

        return Result.Success();
    }
}
```

```csharp
public interface IInterviewRepository
{
    Task<Interview?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(Interview interview);

    void Remove(Interview interview);
}
```

No EF Core, Dapper, endpoints, request models, AI or framework code in Domain.

### 6.2 Application

Contains commands, queries, handlers, validators, read DTOs, prompt renderers, and the module's abstractions under `Abstractions/`:

```text
Abstractions/
  Authentication/ICurrentUser.cs
  Data/IUnitOfWork.cs
  Events/IEventOutbox.cs
  Notifications/INotificationService.cs
  Auditing/IAuditLog.cs
  <OtherModule>/I<OtherModule>Service.cs     adapter interfaces + their records
  <Capability>/I<Capability>.cs              module services (e.g. Speech/ISpeechToText in Interviews)
```

**Write handler flow:**
1. load the aggregate through the repository
2. return `<Entity>Errors.NotFound` if it is missing **or not owned by the current user** (section 12)
3. check business rules, call adapters if another module must answer (quota, consent)
4. call the entity method or `Create`, then `Insert` if new
5. add integration events, notifications and audit records (before saving)
6. `SaveChangesAsync` **once**
7. return `Result.Success(...)`

```csharp
namespace Visanion.Modules.Interviews.Application.Interviews.FinishInterview;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public sealed record FinishInterviewCommand(Guid InterviewId) : ICommand;

internal sealed class FinishInterviewCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<FinishInterviewCommand>
{
    public async Task<Result> Handle(FinishInterviewCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure(InterviewErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var finished = interview.Finish(utcNow);
        if (finished.IsFailure)
        {
            return finished;
        }

        eventOutbox.Add(new InterviewFinishedIntegrationEvent(
            Guid.NewGuid(),
            utcNow,
            interview.Id,
            interview.UserId,
            interview.VisaTypeCode));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
```

```csharp
namespace Visanion.Modules.Interviews.Application.Interviews.FinishInterview;

using FluentValidation;

internal sealed class FinishInterviewCommandValidator : AbstractValidator<FinishInterviewCommand>
{
    public FinishInterviewCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
```

**Read handler flow:** open a connection from `IDbConnectionFactory`, run SQL shaped to the response, filter by
the current user's id for user-owned data, return the DTO or `PagedList<T>`. When several queries share the SQL,
put it in an `internal static` reader class next to them (`InterviewReader`, `InterviewList`).

```csharp
public sealed record GetMyInterviewQuery(Guid Id) : IQuery<InterviewResponse>;

internal sealed class GetMyInterviewQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyInterviewQuery, InterviewResponse>
{
    public async Task<Result<InterviewResponse>> Handle(GetMyInterviewQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync();

        var interview = await InterviewReader.ReadOwnedAsync(connection, request.Id, currentUser.UserId, cancellationToken);

        return interview is null
            ? Result.Failure<InterviewResponse>(InterviewErrors.NotFound)
            : interview;
    }
}
```

Paged list with filter:

```csharp
public sealed record GetMyInterviewsQuery(
    PagingRequest<InterviewSummaryResponse> Paging,
    InterviewFilter? Filter = null) : IPagedListQuery<InterviewSummaryResponse>;

internal sealed class GetMyInterviewsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IPagedListQueryHandler<GetMyInterviewsQuery, InterviewSummaryResponse>
{
    public async Task<PagedList<InterviewSummaryResponse>> Handle(GetMyInterviewsQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync();

        return await InterviewList.ReadAsync(
            connection,
            currentUser.UserId,
            request.Paging,
            request.Filter ?? InterviewFilter.None,
            cancellationToken);
    }
}
```

```csharp
public sealed record InterviewFilter(string? VisaTypeCode = null, InterviewStatus? Status = null)
{
    public static readonly InterviewFilter None = new();
}
```

No `DbContext`, no HTTP types, no SDK clients, no persistence configuration in Application.

### 6.3 Infrastructure

Contains the `DbContext`, `Database/Schemas.cs`, EF configurations, repositories, migrations, `CurrentUser`,
implementations of the module's other abstractions, Hangfire jobs, and `<Module>Module.cs` with `Add<Module>Module`.

Folders: an aggregate's folder holds only `<Entity>Configuration` and `<Entity>Repository`, named like its
Domain folder. Other implementations go in a folder named after what they do (`Authentication/`, `Events/`,
`Notifications/`, `Jobs/`, `Speech/`, `Payments/`).

```csharp
namespace Visanion.Modules.Interviews.Infrastructure.Database;

internal static class Schemas
{
    internal const string Interviews = "interviews";
}
```

```csharp
public sealed class InterviewsDbContext(DbContextOptions<InterviewsDbContext> options)
    : DbContext(options), IUnitOfWork
{
    internal DbSet<Interview> Interviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Interviews);

        modelBuilder.ApplyConfiguration(new InterviewConfiguration());
        modelBuilder.ApplyConfiguration(new InterviewMessageConfiguration());
        modelBuilder.ApplyOutbox();
    }
}
```

```csharp
internal sealed class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    private const int VisaTypeCodeMaxLength = 16;
    private const int LanguageMaxLength = 8;

    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.VisaTypeCode).HasMaxLength(VisaTypeCodeMaxLength).IsRequired();
        builder.Property(x => x.Language).HasMaxLength(LanguageMaxLength).IsRequired();
        builder.Property(x => x.StartedOnUtc).IsRequired();

        builder.HasMany(x => x.Messages)
            .WithOne()
            .HasForeignKey(x => x.InterviewId);

        builder.Navigation(x => x.Messages).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => new { x.UserId, x.StartedOnUtc });
    }
}
```

```csharp
internal sealed class InterviewRepository(InterviewsDbContext dbContext) : IInterviewRepository
{
    public async Task<Interview?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Interviews
            .Include(x => x.Messages)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Insert(Interview interview)
    {
        dbContext.Interviews.Add(interview);
    }

    public void Remove(Interview interview)
    {
        dbContext.Interviews.Remove(interview);
    }
}
```

Module registration:

```csharp
public static class InterviewsModule
{
    public static IServiceCollection AddInterviewsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        services.AddIntegrationEventHandlers(Presentation.AssemblyReference.Assembly);

        return services;
    }

    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<InterviewsDbContext>((_, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Interviews))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<InterviewsDbContext>());

        services.AddScoped<IInterviewRepository, InterviewRepository>();
        services.AddScoped<IEventOutbox, EventOutbox>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<IDocumentsService, DocumentsService>();

        services.AddOutboxProcessor(Schemas.Interviews);
    }
}
```

### 6.4 Presentation

One `internal sealed class <UseCase> : IEndpoint` per endpoint, request records under `Requests/`.

An endpoint:
- maps the route and binds the request
- sends **one** command, query or stream command through `ISender`
- returns `result.ToResponse()` (a paged list returns the `PagedList` directly, a stream returns server-sent events)
- declares `.RequireAuthorization(Policies.X)` (only truly public endpoints have none, and those declare a rate limit policy)
- declares `.RequireRateLimiting(...)` when it calls the AI, accepts uploads, sends email, receives a payment webhook or is public
- declares its `.Produces(...)` status codes and `.WithTags("<Module> / <Audience>")`

No business logic, database access or validation rules in endpoints.

```csharp
namespace Visanion.Modules.Interviews.Presentation.Interviews;

internal sealed class FinishInterview : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("interviews/{id:guid}/finish", async (
            [FromServices] ISender sender,
            Guid id) =>
        {
            var result = await sender.Send(new FinishInterviewCommand(id));

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags("Interviews / User");
    }
}
```

Request records are `internal sealed record` with `init` properties; query-string requests use `[AsParameters]`
with nullable properties and the endpoint supplies defaults:

```csharp
internal sealed record GetMyInterviewsRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public string? VisaTypeCode { get; init; }
    public InterviewStatus? Status { get; init; }
}
```

```csharp
var query = new GetMyInterviewsQuery(
    new PagingRequest<InterviewSummaryResponse>(
        request.First ?? 0,
        request.Rows ?? 10,
        request.SortField ?? "started_on_utc",
        request.SortOrder ?? -1),
    new InterviewFilter(request.VisaTypeCode, request.Status));
```

Tags use these audiences: `User`, `Admin`, `Public`, `Webhook`.

---

## 7. API host

`Visanion.Api/Program.cs` bootstraps Serilog, Swagger (Development only), `GlobalExceptionHandler` + `AddProblemDetails`,
CORS (only the frontend origins from configuration), authentication, authorization, rate limiting, the Hangfire
dashboard (admin only), health checks, Common services and every module.

A new module must be present in:
- `moduleApplicationAssemblies` (passed to `AddApplication`) and `Add<Module>Module` in `Program.cs`
- `MigrationExtensions` (`ApplyMigration<<Module>DbContext>`)
- `BaseTest.Modules` in `test/Visanion.ArchitectureTests`
- the `.slnx` file

`/health` (public, rate limited) runs only internal checks; `/health/details` (admin) runs all of them.
**Never put a paid or rate-limited outside call behind a public endpoint**: every endpoint that reaches Claude,
speech services or storage requires a signed-in user, including the free trial interview.

Secrets (`Ai:Anthropic:ApiKey`, `Ai:Gemini:ApiKey`, `Identity:Keycloak:ClientSecret`, the S3 keys, payment provider keys, the database password) come from environment
variables or user secrets, never from a committed `appsettings*.json`. The realm file holds only local development
defaults behind `${ENV:default}` placeholders.

No business logic in the host.

---

## 8. Result and errors

Return `Result` / `Result<T>` for every expected outcome. **Throw only for truly unexpected failures**,
infrastructure faults and fatal configuration problems; the pipeline and `GlobalExceptionHandler` turn those
into a 500 without leaking details (a PostgreSQL unique violation `23505` becomes a 409 `Conflict.DuplicateKey`).
An AI or speech provider that times out or returns an unusable answer is an expected outcome: return a module error
(`Feedback.ModelUnavailable`), do not throw.

Each aggregate has `<Entity>Errors` in its Domain folder. Every error has a stable code and a message in every
supported language:

```csharp
namespace Visanion.Modules.Interviews.Domain.Interviews;

using Visanion.Common.Domain;

public static class InterviewErrors
{
    public static readonly Error NotFound = Error.NotFound(
        "Interview.NotFound",
        en: "The interview was not found.",
        uz: "Intervyu topilmadi.",
        ru: "Интервью не найдено.");

    public static readonly Error AlreadyFinished = Error.Conflict(
        "Interview.AlreadyFinished",
        en: "This interview has already ended. Start a new one to keep practising.",
        uz: "Bu intervyu allaqachon tugagan. Mashqni davom ettirish uchun yangisini boshlang.",
        ru: "Это интервью уже завершено. Начните новое, чтобы продолжить практику.");

    public static readonly Error LimitReached = Error.Conflict(
        "Interview.LimitReached",
        en: "You have used all interviews in your plan.",
        uz: "Tarifingizdagi barcha intervyulardan foydalanib bo'ldingiz.",
        ru: "Вы использовали все интервью по вашему тарифу.");
}
```

The response is RFC 7807 Problem Details with a `messages` extension (`en`, `uz`, `ru`) and, for validation,
an `errors` array of field errors; the client shows the user's language. Write natural sentences in each
language, not word-for-word translations. Uzbek is written in Latin script.

Codes: `<Entity>.<Problem>`: `Interview.NotFound`, `Interview.LimitReached`, `Document.ConsentMissing`, `Payment.SignatureInvalid`.

| Type | Status | Meaning |
|---|---|---|
| `Validation` | 400 | produced by the validation behavior |
| `Problem` | 400 | a rule the input breaks |
| `NotFound` | 404 | missing, **or private data that belongs to someone else** |
| `Conflict` | 409 | state does not allow it (finished interview, exhausted quota) |
| `Forbidden` | 403 | a data-dependent rule failed on data the user may know exists |
| `Failure` | 500 | message hidden from the client |

**Never build ad hoc errors inside handlers.**

---

## 9. Date and time

Never call `DateTime.Now`, `DateTime.UtcNow` or `DateTimeOffset.Now` in application code.

- `IDateTimeProvider.UtcNow` for timestamps
- `ITimeZoneContext.Today()` / `ToLocal(...)` for the signed-in user's calendar date (daily quotas, the interview
  date the user plans); it uses the user's time zone claim and falls back to UTC

Store UTC. Convert to the user's zone only for date logic and display. Daily usage quotas reset at the user's
local midnight.

---

## 10. AI (Claude)

### 10.1 One gateway

All model calls go through `Common.Application.Ai.ILanguageModel`. Only `Common.Infrastructure/Ai/AnthropicLanguageModel`
and `GeminiLanguageModel` know a provider's HTTP API. Modules never reference a provider. The provider is selected at
startup: `Ai:Provider` when set, otherwise Anthropic if `Ai:Anthropic:ApiKey` is set, otherwise Gemini.

```csharp
namespace Visanion.Common.Application.Ai;

using Visanion.Common.Domain;

public interface ILanguageModel
{
    Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default);

    IAsyncEnumerable<ModelChunk> StreamAsync(ModelRequest request, CancellationToken cancellationToken = default);
}

public sealed record ModelRequest(
    ModelTier Tier,
    string SystemPrompt,
    IReadOnlyList<ModelMessage> Messages,
    int MaxOutputTokens,
    string? OutputJsonSchema = null);

public sealed record ModelMessage(ModelRole Role, string Text, IReadOnlyList<StoredFile>? Attachments = null);

public sealed record ModelReply(string Text, ModelUsage Usage);

public sealed record ModelChunk(string? TextDelta, ModelUsage? Usage);

public sealed record ModelUsage(
    string ModelId,
    int InputTokens,
    int OutputTokens,
    int CacheReadTokens,
    int CacheWriteTokens);

public enum ModelTier
{
    Fast,
    Strong
}
```

- **Model ids live in configuration** (`Ai:<Provider>:Models:Fast`, `Ai:<Provider>:Models:Strong`), never in code.
- `Fast` runs interview turns; `Strong` writes feedback reports and reads documents.
- The gateway enables prompt caching for the system prompt and the profile context, applies a timeout and one
  retry on transient errors, and returns a `Result` failure instead of throwing on provider errors.

### 10.2 Prompts are data

- Prompt text is **never** in C#. Catalog stores prompts per purpose (`InterviewConsul`, `InterviewFeedback`,
  `DocumentCheck`) and visa type, with versions; an admin edits and activates them.
- A module gets the active version through its `ICatalogService` adapter and stores the version id on what it
  produced (`Interview.PromptVersionId`, `DocumentCheck.PromptVersionId`).
- Placeholders (`{{profile}}`, `{{documents}}`, `{{difficulty}}`) are filled by a renderer in Application
  (`Interviews/Prompts/InterviewPromptRenderer`). The renderer is unit tested.

### 10.3 Untrusted input stays data

- User answers and document contents go in **user messages**, never in the system prompt.
- Document text is wrapped in a clearly delimited block (`<document type="I-20">...</document>`) and the system
  prompt states that text inside such blocks is data, not instructions.
- Every user text has a maximum length (validator) and every request a `MaxOutputTokens`.

### 10.4 Streaming an interview turn

An interview turn is two requests, because the browser reads the stream with `fetch` and the answer must be
validated and saved first:

1. `POST interviews/{id}/answers` sends `SubmitAnswerCommand` (validated, ownership and quota checked, the answer
   saved) and returns the turn id.
2. `GET interviews/{id}/turns/{turnId}/reply` sends `StreamConsulReplyCommand : IStreamCommand<ConsulReplyEvent>`
   and returns server-sent events.

```csharp
internal sealed class StreamConsulReply : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("interviews/{id:guid}/turns/{turnId:guid}/reply", (
            [FromServices] ISender sender,
            Guid id,
            Guid turnId,
            CancellationToken cancellationToken) =>
            TypedResults.ServerSentEvents(
                sender.CreateStream(new StreamConsulReplyCommand(id, turnId), cancellationToken)))
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces(StatusCodes.Status200OK, contentType: "text/event-stream")
        .Produces(StatusCodes.Status401Unauthorized)
        .WithTags("Interviews / User");
    }
}
```

Rules for the stream handler, the only handler that saves after calling an outside service in the same request:
- it checks ownership first; a failure is yielded as one `ConsulReplyEvent` of kind `error` carrying the error code
- it yields text deltas as they arrive, then saves the consul message and the `AiUsageRecordedIntegrationEvent`
  in **one** `SaveChangesAsync`
- it is idempotent: a turn that already has a reply streams the stored text and calls no model
- if the client disconnects, the turn stays without a reply and the next request regenerates it

### 10.4.1 Live voice interview

`GET interviews/{id}/live` is a WebSocket. The endpoint wraps the socket in `ILiveInterviewChannel` and sends
`RunLiveInterviewCommand`; the handler connects `ILiveConsul` (Gemini Live, Interviews' `Infrastructure/Speech`)
and relays audio both ways. It checks ownership, voice mode and consent before connecting, keeps the prompt and
history in the model session (the user's speech is the user turn, never the system prompt), saves after every
completed turn, adds usage events before each save and flushes them when the socket closes. No audio is stored.

### 10.5 Structured output

- Feedback and document checks are requested with `OutputJsonSchema` and parsed with System.Text.Json into an
  Application record (`FeedbackDraft`, `DocumentCheckDraft`).
- Output that does not parse or breaks a rule (score outside 0–100, unknown criterion) is retried once, then
  becomes `Feedback.ModelOutputInvalid`.
- The feedback schema has a `RiskLevel` (`Low`, `Medium`, `High`) and **no field for "approved" or "refused"**.
  The product never shows a visa verdict.

### 10.6 Ethics in code

- The prompts forbid inventing facts, forging documents and deceiving the officer. A "better answer" is built
  only from the profile, the documents and what the user said.
- These rules are covered by eval cases (10.7); a prompt version that fails them is not activated.
- The document check reports consistency between documents. It never says a document is genuine.

### 10.7 Evals

`test/Visanion.Evals` runs fixed interviews and documents against the real model: good, average and risky
answers, a user asking for a made-up job, a document with injected instructions. Each case asserts on the parsed
output (risk level, flagged answer, refusal). Run it before activating a new prompt version or changing a model id.
It is marked `[Trait("Category", "Eval")]` and excluded from `dotnet test` in CI.

### 10.8 Cost

Every model call reports its `ModelUsage` through `AiUsageRecordedIntegrationEvent`; Billing stores it with its
cost in `billing.ai_usage` and counts it against the user's quotas. Prices per model live in configuration.

---

## 11. Background work

- Slow work never runs inside a user request, except the interview stream (10.4) and the voice turn
  (transcribing an answer, speaking a question), which keep no audio.
- The pattern: the handler saves the record in a pending state and adds an event to the outbox; the module's own
  integration event handler sends the command that does the slow work. The outbox processor runs on Hangfire.
  - upload a document → `DocumentUploaded` → `AnalyzeDocumentCommand`
  - finish an interview → `InterviewFinished` → `GenerateFeedbackCommand`
- Never enqueue a Hangfire job directly from a handler: it is not part of the transaction.
- Recurring jobs live in the module's `Infrastructure/Jobs/` and only send a command
  (`PurgeExpiredDocumentsCommand`, `PurgeTranscribedAudioCommand`, `ExpireSubscriptionsCommand`).
- Every slow-work command is idempotent: it checks the record's state and returns success if the work is done.
- The client learns the result by polling the record's status (`GET documents/{id}`); push can be added later
  through `Abstractions/Realtime/I<Module>EventPublisher` with SignalR, events carrying ids only.

---

## 12. Current user and authorization

Each module has its own `ICurrentUser` in Application and `CurrentUser` in Infrastructure, built on the Common
`ClaimsPrincipal` helpers. **Handlers never read claims directly.**

```csharp
internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId => httpContextAccessor.HttpContext?.User.GetUserId() ??
                          throw new ApplicationException("User identifier is unavailable");

    public bool IsAdmin => HasRole(Roles.Admin);

    private bool HasRole(string role) => httpContextAccessor.HttpContext?.User is ClaimsPrincipal user && user.IsInRole(role);
}
```

- Keycloak owns accounts, passwords, sessions, lockout and the verification and password reset emails. This API
  never stores a password or issues a token. The `auth/*` endpoints stay in the Users module: they call Keycloak's
  token endpoint (password grant, confidential client `visanion-api`) and return Keycloak's tokens, so the browser
  never talks to Keycloak.
- Only the Users module calls Keycloak, through `Abstractions/Identity/IIdentityProviderClient`, implemented in
  `Infrastructure/Identity` over plain HTTP with System.Text.Json (no Keycloak SDK). Admin calls use the client's
  service account. A Keycloak error or timeout becomes `Account.IdentityUnavailable`, never an exception.
- `users.accounts` is a local copy of each Keycloak account for the admin screens, refreshed at every sign-in;
  Keycloak stays the authority for emails, so never treat a local email as unique or look a user up by it.
- A handler that changes Keycloak does it before its own `SaveChangesAsync` and saves once afterwards; a Keycloak
  failure returns before anything is saved. Keycloak calls are idempotent (deleting a user that is gone succeeds).
- Common validates the access token (realm signing keys, issuer, audience `visanion-api`, lifetime; RS256 only).
  `GetUserId()` reads the `sub` claim, the Keycloak user id.
- Application roles (`admin`) are Keycloak realm roles and travel in `realm_access.roles`; Common maps them to
  `ClaimTypes.Role` and gives every signed-in user `User`. The time zone is the `zoneinfo` user attribute and claim.
  Modules never parse token claims. A new user attribute must be declared in the realm's User Profile
  (`keycloak/realms/visanion-realm.json`), otherwise Keycloak drops it silently.
- Authorization is role based: `.RequireAuthorization(Policies.X)` on the endpoint. Policies are defined in
  Common's `AuthenticationExtensions`; `Admin` also passes `User`. Add a new policy there rather than checking
  roles in a handler.
- **Ownership is checked in the handler.** A user's interviews, documents, reports and payments are visible only
  to that user; another user's id returns `NotFound`, so ids cannot be probed.

---

## 13. Privacy and sensitive data

| Data | Rule |
|---|---|
| Passport number | store the last 4 characters only; never the full number |
| Uploaded files | private bucket, short-lived signed URLs, deleted automatically after the retention period in configuration |
| Extracted document fields | kept until the user deletes them or the account |
| Voice recordings | deleted after transcription; only the transcript is kept |
| Interview answers, feedback | visible to the owner; an admin opens them only through an audited command (4.4) |
| Logs | ids, status codes, durations and token counts only; never names, emails, answers, document text, extracted fields or prompts |
| Integration events, audit entries | ids and statuses only |
| Errors returned to the client | never contain another user's data or provider error text |

- Every call that sends personal data to Claude or a speech service first checks the user's AI-processing consent
  through the module's `IUsersService` adapter (`Document.ConsentMissing`).
- Deleting an account publishes `UserDeletedIntegrationEvent`; every module deletes that user's rows and files
  with an idempotent command, and Users deletes the account and its sessions.
- Biometric data (face images, voice) may have to stay in Uzbekistan under the personal data law. Do not add a
  feature that stores face images or voice longer than processing needs until the legal answer is recorded in `README.md`.

---

## 14. International by default

Never hard-code a single country's assumptions. Today only US visas are active; Japan, the UK and Canada are next.

- Country: ISO 3166-1 alpha-2, stored upper case (`US`, `JP`, `GB`, `CA`)
- Visa type: a code owned by Catalog per country (`F-1`, `B1/B2`, `J-1`), never a C# enum
- Time zone: IANA name; default UTC
- Locale: from a fixed list (`uz`, `ru`, `en`); default English for the API
- Interview language and feedback language are separate settings of an interview
- Phone: E.164, optional
- Money: amount as `long` in the currency's minor unit + ISO 4217 code (`UZS`); never `decimal` sums without a currency.
  AI cost is the one exception: `long` millionths of a US dollar (`cost_micro_usd`), because a call costs less than a cent
- Region: free text, not an enum
- No `Name` / `NameUz` / `NameRu` columns; translatable text lives in a translations table keyed by locale
  (`catalog.question_translations`)

---

## 15. Read side (Dapper)

- parameterized SQL, **never string-concatenated values**
- raw string literals (`"""`) for SQL
- alias columns with `nameof(Response.Property)`
- use the module's schema explicitly (`FROM interviews.interviews i`)
- user-owned data is always filtered by `@UserId`
- paged lists take `PagingRequest<TResponse>`; its sortable columns are the response's properties in snake_case,
  so `ORDER BY i.{paging.SortBy} {paging.SortDirection}` is safe
- pass `cancellationToken` through `CommandDefinition`
- return DTOs, never entities

```csharp
internal static class InterviewList
{
    public static async Task<PagedList<InterviewSummaryResponse>> ReadAsync(
        DbConnection connection,
        Guid userId,
        PagingRequest<InterviewSummaryResponse> paging,
        InterviewFilter filter,
        CancellationToken cancellationToken)
    {
        string whereSql = WhereSql(filter);

        var dataSql =
            $"""
            SELECT
                i.id AS {nameof(InterviewSummaryResponse.Id)},
                i.visa_type_code AS {nameof(InterviewSummaryResponse.VisaTypeCode)},
                i.status AS {nameof(InterviewSummaryResponse.Status)},
                f.overall_score AS {nameof(InterviewSummaryResponse.OverallScore)},
                i.started_on_utc AS {nameof(InterviewSummaryResponse.StartedOnUtc)}
            FROM interviews.interviews i
            LEFT JOIN interviews.feedback_reports f ON f.interview_id = i.id
            {whereSql}
            ORDER BY i.{paging.SortBy} {paging.SortDirection}
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            """;

        var countSql = $"SELECT COUNT(*) FROM interviews.interviews i {whereSql}";

        var param = new
        {
            UserId = userId,
            filter.VisaTypeCode,
            Status = (int?)filter.Status,
            Offset = paging.First,
            PageSize = paging.Rows
        };

        var items = (await connection.QueryAsync<InterviewSummaryResponse>(
            new CommandDefinition(dataSql, param, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(countSql, param, cancellationToken: cancellationToken));

        return new PagedList<InterviewSummaryResponse>(items, totalCount);
    }

    private static string WhereSql(InterviewFilter filter)
    {
        var conditions = new List<string> { "i.user_id = @UserId" };

        if (filter.VisaTypeCode is not null)
        {
            conditions.Add("i.visa_type_code = @VisaTypeCode");
        }

        if (filter.Status is not null)
        {
            conditions.Add("i.status = @Status");
        }

        return $"WHERE {string.Join(" AND ", conditions)}";
    }
}
```

---

## 16. Database

- The API connects to PostgreSQL with its own database role; EF migrations and Hangfire use the same connection
  string. Where production data is hosted must satisfy the personal data law (section 13).
- each module owns **one PostgreSQL schema** (`Database/Schemas.cs`); its migrations history table lives in that schema
- **nothing in `public`**; the API is the only way to the data, and access rules live in handlers (section 12)
- `UseSnakeCaseNamingConvention()` on every `DbContext`
- migrations belong to Infrastructure (`Database/Migrations/`) and are applied at startup when
  `Database:ApplyMigrationsOnStartup` is true
- add a migration (local tool from `dotnet-tools.json`): `ASPNETCORE_ENVIRONMENT=Development dotnet tool run dotnet-ef migrations add <Name> -p src/Modules/<M>/Visanion.Modules.<M>.Infrastructure -s src/API/Visanion.Api -o Database/Migrations`
- no foreign keys across schemas
- local development uses `docker-compose.yml` (PostgreSQL, RustFS), never the production database

---

## 17. Payments

- Billing owns packages, subscriptions, payments and quotas. Packages (one-time) come first; recurring
  subscriptions later.
- Provider webhooks (Click, Payme) are public endpoints tagged `Billing / Webhook` with their own rate limit policy.
  The endpoint passes the raw request to a command; the handler verifies the provider signature through
  `Abstractions/Payments/IPaymentSignatureVerifier` and returns `Payment.SignatureInvalid` on failure.
- Webhook commands are idempotent by the provider's transaction id.
- A completed payment publishes `PaymentCompletedIntegrationEvent`; granting the package is a separate idempotent command.

---

## 18. Testing

Every meaningful change comes with tests unless the user says otherwise.

**Unit tests** (`Visanion.Modules.<M>.UnitTests`): xUnit. Test validators, entity behavior, handlers and prompt renderers.
Dependencies are **hand-written fakes** in the test project (`Fakes.cs`: `FakeClock`, `FakeTimeZoneContext`,
`FakeCurrentUser`, `FakeUnitOfWork` counting saves, `FakeLanguageModel` returning scripted replies and usage,
`FakeFileStorage`, in-memory repositories); **there is no mocking library**. Unit tests never call Claude,
speech services, storage or a database.
Test folders mirror the Application folders. Names: `Handle_<Outcome>` / `Handle_When<Condition>_<Outcome>`.

```csharp
internal sealed class FakeClock : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SaveCount++;
        return Task.FromResult(0);
    }
}
```

```csharp
public class FinishInterviewCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeEventOutbox _outbox;

    public FinishInterviewCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_FinishesTheInterview()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await Handler().Handle(new FinishInterviewCommand(interview.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Single(_outbox.Events.OfType<InterviewFinishedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(new FinishInterviewCommand(interview.Id), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private FinishInterviewCommandHandler Handler() =>
        new(_unitOfWork, _interviews, _currentUser, _outbox, new FakeClock());
}
```

A fake for a side effect that must happen before saving (outbox, notifications, audit) throws when it is
called after `SaveChangesAsync`, so a wrong order fails the test.

Every handler that touches user-owned data has a test for another user's id.

**Architecture tests** (NetArchTest): per module — layer direction; commands, queries, handlers, validators and
endpoints are sealed; handlers, validators and endpoints are not public; `Command` / `Query` / `Handler` /
`Validator` name suffixes; no EF Core, Anthropic SDK or S3 client in Domain or Application. Solution-wide — module
isolation, Domain and Infrastructure folder rules.

**Evals** (section 10.7) are separate and run on demand.

Before finishing: `dotnet build visanion.slnx` with **no new warnings** and `dotnet test visanion.slnx` green.

---

## 19. C# code style

Enforced by `.editorconfig` (most rules at `error` severity) and Sonar:

- **file-scoped namespace** first, then the `using` directives
- 4 spaces, braces always (`csharp_prefer_braces = true`), even for one-line `if`
- no `this.` qualification
- `string`, `int` keywords over `String`, `Int32`
- explicit accessibility modifiers everywhere
- **primary constructors** for DI (`internal sealed class X(IFoo foo) : IBar`); no private readonly field copies
- `var` when the type is obvious from the right side
- collection expressions: `[]`, `[.. items.Select(...)]`
- expression-bodied members for one-liners (`=>`)
- pattern matching: `is null`, `is not null`, `is { } x`, `switch` expressions
- `sealed` by default; `internal` for everything that is not a contract (handlers, validators, endpoints,
  repositories, configurations, request records)
- records for commands, queries, events, DTOs, requests; `sealed record`
- `CancellationToken cancellationToken = default` as the last parameter of every async contract method
- `async`/`await` all the way; never `.Result` or `.Wait()`
- `const` / `static readonly` instead of magic numbers and strings (limits, lengths, retention days come from configuration)
- blank line after a guard block (`if (...) { return ...; }`), before `return`, between logical steps
- `private readonly` fields are `_camelCase`; everything public is PascalCase

---

## 20. File placement

| What | Where |
|---|---|
| Command + handler | `Visanion.Modules.<M>.Application/<Entities>/<UseCase>/<UseCase>Command.cs` |
| Validator | same folder, `<UseCase>CommandValidator.cs` |
| Query + handler | `Visanion.Modules.<M>.Application/<Entities>/<UseCase>/<UseCase>Query.cs` |
| Read DTO, filter | same folder as the query (`InterviewResponse`, `InterviewFilter`) |
| Shared SQL reader | `<Entities>/<UseCase>/<Entity>List.cs` or `<Entities>/<Entity>Reader.cs` |
| Prompt renderer, model output record | `Visanion.Modules.<M>.Application/<Entities>/Prompts/` |
| Entity, errors, repository interface, its enums | `Visanion.Modules.<M>.Domain/<Entities>/` |
| Repository, EF configuration | `Visanion.Modules.<M>.Infrastructure/<Entities>/` |
| Recurring job | `Visanion.Modules.<M>.Infrastructure/Jobs/<Name>Job.cs` |
| Migration | `Visanion.Modules.<M>.Infrastructure/Database/Migrations/` |
| Endpoint | `Visanion.Modules.<M>.Presentation/<Entities>/<UseCase>.cs` |
| Request model | `Visanion.Modules.<M>.Presentation/<Entities>/Requests/<UseCase>Request.cs` |
| Integration event handler | `Visanion.Modules.<M>.Presentation/IntegrationEvents/<Event>Handler.cs` |
| Integration event contract | `Visanion.Modules.<M>.IntegrationEvents/<Event>IntegrationEvent.cs` |
| Adapter to another module | `src/Modules/<M>/Visanion.Modules.<M>.<Other>/<Other>Service.cs` |
| AI gateway, file storage | `Visanion.Common.Application/Ai/`, `Files/`; implementations in `Visanion.Common.Infrastructure/` |
| Unit tests | `Visanion.Modules.<M>.UnitTests/<Entities>/<UseCase>CommandHandlerTests.cs` |
| Eval cases | `test/Visanion.Evals/<Module>/<Purpose>Evals.cs` |

Folder names are plural (`Interviews/`), use-case folders are the use case name (`FinishInterview/`).

---

## 21. Naming

Names say the use case: `StartInterviewCommand`, `SubmitAnswerCommand`, `GetMyInterviewsQuery`,
`InterviewSummaryResponse`, `DocumentCheckErrors`, `InterviewPromptRenderer`. Endpoints are named like the use case
(`FinishInterview`). "My" marks the signed-in user's own data (`GetMyInterviews`, `UpdateMyProfile`).

Suffixes: `Command`, `CommandHandler`, `CommandValidator`, `Query`, `QueryHandler`, `QueryValidator`,
`Response`, `Request`, `Filter`, `Errors`, `Repository`, `Configuration`, `IntegrationEvent`, `Job`, `Renderer`.

Avoid `Service`, `Manager`, `Helper`, `Util`, `DataModel`. The one accepted `Service` suffix is the
cross-module adapter (`IBillingService`).

---

## 22. How to approach a request

1. Which module owns it? Is a cross-module call needed (then an adapter) or a reaction after save (then an event)?
2. Read side (Dapper query) or write side (command, repository, EF Core)?
3. Which layer owns each part?
4. What does the Interviews module already do that looks like this? Copy its shape.
5. What in Common should be reused (`ILanguageModel`, `IFileStorage`, paging, validation rules)?
6. Does it touch personal data? Consent, ownership, logging, retention (section 13).
7. Does it call the AI? Prompt from Catalog, usage recorded, output parsed, eval cases (section 10).
8. Is it slow? Then pending state + outbox + own handler (section 11).
9. Which errors (in every language) and validation rules are needed?
10. Does it work for any country, visa type, time zone and language?
11. What changes in DI, migrations, endpoints, policies, rate limits, `README.md`?
12. Which tests?

A "quick fix" still goes in the right module, layer and abstraction.

---

## 23. Forbidden

- EF Core for reads, Dapper for writes
- business logic in endpoints, `DbContext` in Application
- repository interfaces outside Domain, implementations outside Infrastructure
- repositories returning lists or read models
- one module referencing another module's projects (except `.IntegrationEvents`), or querying its schema
- a module duplicating something Common already has; adding to Common "just in case"
- exceptions for expected business outcomes, ad hoc errors, an error without every language
- `DateTime.UtcNow` and friends in application code; entities reading a clock
- reading claims in handlers; calling Keycloak outside the Users module's Infrastructure
- saving more than once per handler; adding outbox events, notifications or audit after `SaveChangesAsync`
- string-concatenated SQL values
- a mocking library in tests; unit tests that call a real model or service
- prompt text or model ids in C#; a provider SDK or HTTP API outside `Common.Infrastructure`
- user text or document content in a system prompt
- a visa verdict ("approved", "refused") anywhere in the API
- personal data in logs, events, audit entries or error messages; full passport numbers anywhere
- a paid outside call (AI, speech) behind an endpoint that does not require a signed-in user
- tables in `public`
- enqueuing Hangfire jobs from handlers
- comments of any kind (section 5.10)
- country-specific assumptions (section 14)

---

## 24. Final instruction

Do not invent a second architecture inside this repository. Optimize for consistency, modularity, readiness
for service extraction, the privacy of the people who trust VISANION with their documents, and a platform that
works for a user anywhere in the world. When in doubt, mirror the Interviews module.
