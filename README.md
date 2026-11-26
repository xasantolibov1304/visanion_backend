# VISANION backend

Backend API for VISANION, a platform that prepares people for visa interviews. The architecture and coding
rules are in [`CLAUDE.md`](CLAUDE.md).

## Local development

Requirements: .NET SDK 10.0.404 (pinned in `global.json`) and Docker.

```bash
docker compose up -d
dotnet tool restore

dotnet user-secrets set "ConnectionStrings:Database" \
  "Host=localhost;Port=5432;Database=visanion;Username=postgres;Password=postgres" \
  --project src/API/Visanion.Api

dotnet run --project src/API/Visanion.Api
```

In Development the API applies migrations on startup (`Database:ApplyMigrationsOnStartup`) and validates tokens
issued by the Supabase CLI (`http://127.0.0.1:54321/auth/v1`). Override the issuer with
`Authentication__Issuer` to use another Supabase project.

Add a migration:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet tool run dotnet-ef migrations add <Name> \
  -p src/Modules/<Module>/Visanion.Modules.<Module>.Infrastructure \
  -s src/API/Visanion.Api \
  -o Database/Migrations
```

Production configuration comes from environment variables: `ConnectionStrings__Database`,
`Authentication__Issuer` (`https://<project-ref>.supabase.co/auth/v1`) and `Authentication__Audience`
(`authenticated`).

## Authentication

Supabase Auth issues the access tokens. The API validates them against the project's signing keys
(`<issuer>/.well-known/jwks.json`); only asymmetric keys (`ES256`, `RS256`) are accepted, so the project must use
the new JWT signing keys, not the legacy shared secret.

Two custom claims come from the Supabase custom access token hook (see the Users module):

| Claim | Example | Used for |
|---|---|---|
| `app_roles` | `["admin"]` | application roles; every signed-in, non-anonymous user also gets `user` |
| `time_zone` | `"Asia/Tashkent"` | the user's calendar date (`ITimeZoneContext`), UTC when missing |

Supabase's own `role` claim (`authenticated`) is never treated as an application role. Anonymous sessions
(`is_anonymous: true`) get no role and cannot call any user endpoint.

## Outbox and background jobs

Each module that publishes integration events registers an outbox processor for its schema. Hangfire runs it as
a recurring job (`Outbox:Cron`, every minute by default). A batch is claimed with `FOR UPDATE SKIP LOCKED`, each
handler runs in its own scope, and a failed message is retried up to `Outbox:MaxAttempts` times with only its
error code stored. The processor marks messages with plain SQL: it is plumbing shared by every module and knows
only the module's schema, not its `DbContext`.

The Hangfire dashboard is at `/hangfire` and requires the admin role.

## Users module

Schema `users`. Owns profiles, consents and application roles.

- A profile is created once after sign-up (`POST users/me`); its id is the Supabase user id (`sub`).
- Consents keep their history. Granting a new version withdraws the active one; withdrawing keeps the row with
  `withdrawn_on_utc`. A partial unique index allows one active consent per type and user.
- `users.user_roles` holds roles beyond the default `user` role. There is no endpoint for role changes yet; add
  the first admin with SQL:

  ```sql
  INSERT INTO users.user_roles (user_id, role) VALUES ('<supabase-user-id>', 'admin');
  ```

  A role change reaches the API when the user's token is next refreshed.

### Supabase custom access token hook

Apply this in the Supabase SQL editor of each project, then enable it under
Authentication → Hooks → Customize Access Token, choosing `users.custom_access_token_hook`. It is not part of the
EF migrations because the `supabase_auth_admin` role exists only in Supabase.

```sql
create or replace function users.custom_access_token_hook(event jsonb)
returns jsonb
language plpgsql
stable
as $$
declare
  claims jsonb := event -> 'claims';
  target_user_id uuid := (event ->> 'user_id')::uuid;
  roles jsonb;
  zone text;
begin
  select coalesce(jsonb_agg(r.role), '[]'::jsonb) into roles
  from users.user_roles r
  where r.user_id = target_user_id;

  select u.time_zone into zone
  from users.users u
  where u.id = target_user_id;

  claims := jsonb_set(claims, '{app_roles}', roles);

  if zone is not null then
    claims := jsonb_set(claims, '{time_zone}', to_jsonb(zone));
  end if;

  return jsonb_set(event, '{claims}', claims);
end;
$$;

grant usage on schema users to supabase_auth_admin;
grant execute on function users.custom_access_token_hook(jsonb) to supabase_auth_admin;
revoke execute on function users.custom_access_token_hook(jsonb) from authenticated, anon, public;
grant select (user_id, role) on users.user_roles to supabase_auth_admin;
grant select (id, time_zone) on users.users to supabase_auth_admin;
```

The hook reads only role names and the time zone; it has no access to names or other profile data.
