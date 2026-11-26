# VISANION backend

Backend API for VISANION, a platform that prepares people for visa interviews. The architecture and coding
rules are in [`CLAUDE.md`](CLAUDE.md).

## Local development

Requirements: .NET SDK 10.0.404 (pinned in `global.json`), Docker and OpenSSL.

```bash
docker compose up -d
dotnet tool restore

dotnet user-secrets set "ConnectionStrings:Database" \
  "Host=localhost;Port=5432;Database=visanion;Username=postgres;Password=postgres" \
  --project src/API/Visanion.Api

dotnet user-secrets set "Authentication:SigningKey" \
  "$(openssl ecparam -name prime256v1 -genkey -noout | openssl pkcs8 -topk8 -nocrypt)" \
  --project src/API/Visanion.Api

dotnet run --project src/API/Visanion.Api
```

In Development the API applies migrations on startup (`Database:ApplyMigrationsOnStartup`) and serves Swagger UI
at `/swagger` (OpenAPI document at `/openapi/v1.json`). Neither is available in other environments.

To try the API in Swagger: `POST auth/register`, then `POST auth/login`, copy `data.accessToken` into
**Authorize**, then `POST users/me` to create the profile.

Add a migration:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet tool run dotnet-ef migrations add <Name> \
  --context <Module>DbContext \
  -p src/Modules/<Module>/Visanion.Modules.<Module>.Infrastructure \
  -s src/API/Visanion.Api \
  -o Database/Migrations
```

Production configuration comes from environment variables: `ConnectionStrings__Database` and
`Authentication__SigningKey` (a PEM encoded P-256 private key). `Authentication:Issuer`, `Authentication:Audience`
and the token lifetimes have defaults in `appsettings.json`.

## Authentication

The API runs its own accounts; there is no external identity provider.

- Accounts live in the Users module (ASP.NET Core Identity, `users.accounts`). Passwords are hashed by Identity;
  five wrong passwords lock the account for fifteen minutes.
- `POST auth/login` returns an access token (JWT, ES256, `Authentication:AccessTokenMinutes`, 15 by default) and a
  refresh token (`Authentication:RefreshTokenDays`, 30 by default).
- `POST auth/refresh` rotates the refresh token. Only its SHA-256 hash is stored, on a session; presenting the
  previous token again revokes the session, because it means the token was copied.
- `POST auth/logout` revokes the session. An access token stays valid until it expires.
- The `auth/*` endpoints are public and rate limited per IP (`RateLimiting:authentication`).

Access token claims:

| Claim | Example | Used for |
|---|---|---|
| `sub` | `"0c9d…"` | the account id, also the profile id |
| `app_roles` | `"admin"` | roles beyond `user`; every signed-in user is a `user` |
| `time_zone` | `"Asia/Tashkent"` | the user's calendar date (`ITimeZoneContext`), UTC when missing |

Roles and the time zone are read at login and refresh, so a change reaches the token at the next refresh.

Not built yet: email confirmation and password reset (they need email delivery), and account deletion.

## Outbox and background jobs

Each module that publishes integration events registers an outbox processor for its schema. Hangfire runs it as
a recurring job (`Outbox:Cron`, every minute by default). A batch is claimed with `FOR UPDATE SKIP LOCKED`, each
handler runs in its own scope, and a failed message is retried up to `Outbox:MaxAttempts` times with only its
error code stored. The processor marks messages with plain SQL: it is plumbing shared by every module and knows
only the module's schema, not its `DbContext`.

The Hangfire dashboard is at `/hangfire` and requires the admin role.

## Users module

Schema `users`. Owns accounts, sessions, profiles, consents and application roles.

- `accounts` and `account_*` are Identity's tables. `sessions` holds one row per signed-in device.
- A profile is created once after sign-up (`POST users/me`); its id is the account id.
- Consents keep their history. Granting a new version withdraws the active one; withdrawing keeps the row with
  `withdrawn_on_utc`. A partial unique index allows one active consent per type and user.
- `users.user_roles` holds roles beyond the default `user` role. There is no endpoint for role changes yet; add
  the first admin with SQL after that user has created a profile:

  ```sql
  INSERT INTO users.user_roles (user_id, role) VALUES ('<account-id>', 'admin');
  ```
- Onboarding answers are kept per user and visa type (`onboardings`, `onboarding_answers`), so a user preparing for
  two visas has two sets. `PUT users/me/onboardings/{visaTypeId}` replaces the whole set: the answers are checked
  against the visa type's active questions from Catalog (through the `ICatalogService` adapter in
  `Visanion.Modules.Users.Catalog`), and a wrong answer comes back as a field error `answers.<key>`. Values are
  stored as normalized text: numbers in invariant format, dates as `yyyy-MM-dd`, yes/no as `true`/`false`.
  The interview will read them as the consul's context about the user.

## Catalog module

Schema `catalog`. Owns the content admins edit: countries, visa types, the question bank and versioned prompts.
A new country or visa type is a row here, never code.

- Countries (ISO 3166-1 alpha-2) and visa types (`F-1`, `B1/B2`; unique per country) start inactive; an admin
  activates them once their content is ready. Nothing is deleted: deactivate instead, because interviews keep the
  ids of what they used.
- Translatable text lives in `country_translations`, `visa_type_translations` and `question_translations`, one row
  per locale (`uz`, `ru`, `en`). English is required and is shown when the requested locale is missing.
- Prompts are versioned per purpose (`InterviewConsul`, `InterviewFeedback`, `DocumentCheck`) and visa type.
  A new version starts as a draft and only a draft can be edited. Activating a version retires the active one for
  the same purpose and visa type, so a retired version can be activated again to roll back. An activated text never
  changes, so `PromptVersionId` on an interview always points to the exact text that was used. Run the evals before
  activating a version.
- Onboarding questions are defined per visa type: a stable `key` (`university_name`), an answer type (`Text`,
  `Number`, `Date`, `YesNo`), whether it is required, a sort order and the text in each locale. The key and the
  answer type never change after creation, because users' answers are stored under the key; deactivate a question
  and add a new one instead. Signed-in users read the active questions with
  `GET catalog/visa-types/{visaTypeId}/onboarding-questions?locale=`.
- Public endpoints (rate limited): `GET catalog/countries` and `GET catalog/countries/{code}/visa-types`, both with
  `?locale=`. Everything else is under `admin/catalog/*` and requires the admin role.
- Other modules read prompts and questions through their `ICatalogService` adapter, which sends
  `GetActivePromptQuery` and `GetVisaTypeQuestionsQuery`. Both answer only for an active visa type of an active
  country.

Not built yet: library articles and the list of required documents per visa type.

