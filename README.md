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

dotnet user-secrets set "Identity:Keycloak:ClientSecret" "visanion-dev-secret" --project src/API/Visanion.Api

dotnet user-secrets set "Ai:Gemini:ApiKey" "<gemini-key>" --project src/API/Visanion.Api

dotnet user-secrets set "Storage:AccessKey" "minioadmin" --project src/API/Visanion.Api
dotnet user-secrets set "Storage:SecretKey" "minioadmin" --project src/API/Visanion.Api

dotnet run --project src/API/Visanion.Api
```

In Development the API applies migrations on startup (`Database:ApplyMigrationsOnStartup`) and serves Swagger UI
at `/swagger` (OpenAPI document at `/openapi/v1.json`). Neither is available in other environments.

`docker compose up -d` starts PostgreSQL, Keycloak (`http://localhost:8080`, console login `admin` / `admin`),
Mailpit (`http://localhost:8025`, every email Keycloak sends) and RustFS. Keycloak keeps its data in its own
`visanion_keycloak` database on the same PostgreSQL server; a one-shot container creates it. On its first start
Keycloak imports `keycloak/realms/visanion-realm.json`, which also creates a local admin,
`admin@visanion.local` / `visanion-admin`. The import runs only while the realm does not exist; to apply a
changed realm file locally, drop and recreate the `visanion_keycloak` database and restart Keycloak.

To try the API in Swagger: `POST auth/register`, open the verification link from Mailpit, then `POST auth/login`, copy `data.accessToken` into
**Authorize**, then `POST users/me` to create the profile.

Add a migration:

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet tool run dotnet-ef migrations add <Name> \
  --context <Module>DbContext \
  -p src/Modules/<Module>/Visanion.Modules.<Module>.Infrastructure \
  -s src/API/Visanion.Api \
  -o Database/Migrations
```

Production configuration comes from environment variables: `ConnectionStrings__Database`,
`Authentication__Authority` (the realm URL, also the token issuer), `Identity__Keycloak__BaseUrl`,
`Identity__Keycloak__ClientSecret`, `Identity__Keycloak__EmailRedirectUrl`, `Ai__Anthropic__ApiKey` or `Ai__Gemini__ApiKey`, and
`Storage__AccessKey`, `Storage__SecretKey`, `Storage__Bucket` (plus `Storage__ServiceUrl` for an S3-compatible
service other than AWS). In Development the files go to the RustFS container (S3-compatible, `http://localhost:9000`, bucket
`visanion-documents`, created on the first upload). Without storage keys, uploads fail with a 500.
`Authentication__MetadataAddress` is only needed when the API reaches Keycloak at another address than the public
issuer (inside a private network). The realm file reads `KEYCLOAK_API_CLIENT_SECRET`, `FRONTEND_PUBLIC_URL`,
the `SMTP_*` settings below and `VISANION_ADMIN_PASSWORD` from Keycloak's environment; in production set
all of them, and change or remove the imported admin after the first sign-in.

### Email delivery

Keycloak sends the verification and password reset emails itself; the API only asks it to. Locally the defaults
point at Mailpit. For real delivery give Keycloak the SMTP settings of a transactional email provider (Brevo,
Amazon SES, Resend, Postmark, ...), either in Keycloak's environment or, with `docker compose`, in a git-ignored
`.env` next to `docker-compose.yml`:

| Variable | Local default | Real provider |
|---|---|---|
| `SMTP_HOST` | `visanion.mail` | the provider's SMTP host |
| `SMTP_PORT` | `1025` | `587` (STARTTLS) or `465` (SSL) |
| `SMTP_FROM` | `no-reply@visanion.local` | an address on a domain verified at the provider (SPF, DKIM, DMARC) |
| `SMTP_FROM_DISPLAY_NAME` | `VISANION` | |
| `SMTP_REPLY_TO` | empty | optional |
| `SMTP_AUTH` | `false` | `true` |
| `SMTP_USER`, `SMTP_PASSWORD` | empty | the provider's SMTP credentials (a secret) |
| `SMTP_STARTTLS` | `false` | `true` on port 587 |
| `SMTP_SSL` | `false` | `true` on port 465 |

The values are read only when the realm is imported. For a realm that already exists, change them in the Keycloak
console (**Realm settings → Email**, which also has **Test connection**) or recreate the realm. The links in the
emails use Keycloak's public address, so in production Keycloak must run with `KC_HOSTNAME` set to its public URL.

### Keycloak theme

`keycloak/themes/visanion` is mounted into Keycloak (`/opt/keycloak/themes`) and set as the realm's login and email
theme. It carries the frontend's colours and logo and the texts in `en`, `uz` and `ru`:

- `email/`: the verification and password reset emails (HTML and plain text). Password reset goes through
  Keycloak's `execute-actions-email`, so `executeActions.ftl` shows the reset wording when the only action is
  `UPDATE_PASSWORD`.
- `login/`: the pages the email links open. `info.ftl` takes its headings from the page's own language, because
  Keycloak resolves the stock heading in the browser's language and the text in the user's.

Keycloak writes the email and the pages in the user's `locale` attribute (set with the profile), otherwise in the
realm default, English. Base Keycloak has no Uzbek texts, so `messages_uz.properties` also translates the stock
messages these pages show. In `start-dev` Keycloak does not cache themes, so an edit shows on the next page load.
For an existing realm set the theme in the console (**Realm settings → Themes**).

## Production deployment

`deploy/` runs the whole backend on one server with Docker Compose: PostgreSQL, Keycloak, RustFS, the API (built
from the root `Dockerfile`) and Caddy, which is the only container with open ports (80, 443) and gets the HTTPS
certificates. Caddy also serves the frontend's static build. It serves these host names, all pointing at the
server's IP:

| Variable | Serves |
|---|---|
| `API_HOST` | the API |
| `KEYCLOAK_HOST` | Keycloak; its public URL is also the token issuer |
| `STORAGE_HOST` | RustFS; the signed download URLs of documents point here, so the browser must reach it |
| `FRONTEND_HOST` | the frontend (default `visanion.com`); `www.<FRONTEND_HOST>` redirects to it |

First start on an empty server:

```bash
git clone <repository> visanion && cd visanion
sh deploy/init-env.sh
nano deploy/.env
docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env up -d --build
```

`init-env.sh` writes `deploy/.env` (git-ignored, mode 600) with random database, Keycloak, storage and admin
secrets; fill in the host names, `FRONTEND_PUBLIC_URL`, the SMTP provider and an AI key. Compose refuses to start
while a required value is empty. Without a domain, `sslip.io` names work: `api.<ip-with-dashes>.sslip.io`.

On the first start PostgreSQL creates `visanion_keycloak`, Keycloak creates its console admin
(`KEYCLOAK_ADMIN_USERNAME` / `KEYCLOAK_ADMIN_PASSWORD`, console at `https://<KEYCLOAK_HOST>/admin/`) and imports the
`visanion` realm with the secrets from `.env`, and the API applies every module's migrations. The realm's
`admin@visanion.local` (password `VISANION_ADMIN_PASSWORD`) can sign in to the admin panel at once; make your own
account an admin there (`PUT admin/users/{id}/role`) and then delete the imported one in the Keycloak console.

These values are read only on the first start: the console admin, the realm (client secret, frontend URL, SMTP) and
the PostgreSQL password. Changing them in `.env` later has no effect; change them in the Keycloak console or in
PostgreSQL instead.

Update: `git pull`, then the same `up -d --build` command. Logs: `docker compose -f deploy/docker-compose.prod.yml logs -f api`.

Caddy mounts `deploy/Caddyfile` as a single file, and `git pull` replaces that file instead of changing it in place, so
the running container keeps the old version. After a pull that changes the Caddyfile, restart Caddy:
`docker compose -f deploy/docker-compose.prod.yml --env-file deploy/.env restart caddy`.

Sites that belong only to this server (another project on the same machine) go in `deploy/sites/<name>.caddy`, not in
`deploy/Caddyfile`. The Caddyfile imports every `*.caddy` file there, and git ignores them, so `git pull` never
conflicts with them. After adding or changing one, restart Caddy the same way. Example `deploy/sites/nop.caddy`:

```caddyfile
nop.204-168-200-137.sslip.io {
	encode zstd gzip
	reverse_proxy nop_web:80
}
```

CORS allows only the origins in `Cors:AllowedOrigins` (policy `Frontend`, credentials allowed). In production these are
`FRONTEND_PUBLIC_URL`, `CORS_EXTRA_ORIGIN_1` and `CORS_EXTRA_ORIGIN_2` from `.env`; an empty one is skipped. Write each
as `scheme://host[:port]` without a trailing slash; the API refuses to start otherwise.

`ASPNETCORE_FORWARDEDHEADERS_ENABLED` makes the API read the client address from Caddy's `X-Forwarded-For`, so
anonymous rate limits apply per client and not to everyone behind the proxy. The API's port is never published, so
only Caddy can set that header.

### Frontend

The frontend (a Vite SPA) lives in its own repository; its GitHub Actions workflow builds `dist/` and copies it with
`rsync` to `/srv/visanion-web` on the server. Caddy mounts that folder read-only and serves it on `FRONTEND_HOST`:

- `/api/*` goes to the API with the `/api` prefix removed (`/api/auth/login` reaches `auth/login`), so the browser
  calls the API on its own origin. WebSockets pass through as well. `API_HOST` keeps working unchanged.
- `/assets/*` (Vite's hashed files) is cached for a year as `immutable`; a missing asset is a 404, not the SPA page.
- every other path serves the file if it exists, otherwise `index.html`, with `Cache-Control: no-cache`, so a new
  deploy shows at the next page load. A new build needs no Caddy restart.

CORS stays as it is: `FRONTEND_PUBLIC_URL` and `CORS_EXTRA_ORIGIN_1` keep `https://visanion.com` and
`https://www.visanion.com`, which a browser needs whenever it calls `API_HOST` directly.

Caddy gets the certificate for `FRONTEND_HOST` and its `www` name only after their DNS points at the server. Until
then it logs certificate errors for those names and keeps retrying; the other hosts are not affected.

One-time server setup for the deploy user (run as root or with `sudo`), **before** `docker compose up`, otherwise
Docker creates the mounted folder owned by root:

```bash
apt-get install -y rsync
adduser --disabled-password --gecos "" deploy
mkdir -p /srv/visanion-web
chown deploy:deploy /srv/visanion-web
chmod 755 /srv/visanion-web
install -d -m 700 -o deploy -g deploy /home/deploy/.ssh
install -m 600 -o deploy -g deploy /dev/null /home/deploy/.ssh/authorized_keys
```

Create a key pair for the frontend workflow on your own machine, not on the server:

```bash
ssh-keygen -t ed25519 -N "" -C "github-actions visanion-web" -f visanion-web-deploy
```

Append the public key on the server with `restrict` in front, which turns off port forwarding and terminals but
still lets `rsync` run:

```bash
echo "restrict $(cat visanion-web-deploy.pub)" >> /home/deploy/.ssh/authorized_keys
```

The private key (`visanion-web-deploy`) and the server's host key (`ssh-keyscan <server-ip>`) go into the frontend
repository's GitHub Actions secrets; then delete the local copy of the private key. The workflow should upload with
`rsync -az --delete --chmod=D755,F644 dist/ deploy@<server-ip>:/srv/visanion-web/`, so Caddy can read every file.

## Authentication

Accounts live in Keycloak (realm `visanion`); this API never stores a password. The browser still talks only to
this API: the `auth/*` endpoints call Keycloak's token endpoint with the confidential client `visanion-api`
(password grant), and the Users module manages accounts through Keycloak's admin API with the same client's
service account (`manage-users`, `view-users`, `query-users`, `view-realm`). Only
`Visanion.Modules.Users.Infrastructure/Identity` knows Keycloak's HTTP API.

- `POST auth/register` creates the Keycloak user (the email is the username) and sends Keycloak's verification
  email. The realm requires a verified email (`verifyEmail`): until the link is opened, `POST auth/login` answers
  403 `Account.EmailNotVerified` (Keycloak refuses the password grant with "Account is not fully set up").
  `POST auth/login` returns Keycloak's access token (RS256, 15 minutes) and refresh token (30 days idle, 90 days
  at most).
- `POST auth/refresh` rotates the refresh token. Keycloak revokes the refresh token on use; presenting an old one
  again ends the whole session.
- `POST auth/logout` ends the Keycloak session. An access token stays valid until it expires.
- `POST auth/forgot-password` asks Keycloak to email a reset link (`Identity:Keycloak:PasswordResetLinkMinutes`)
  and always answers 200, so an email cannot be probed. `POST auth/verification-email` (public, `{ "email" }`)
  sends a new verification link to an unverified account and, for the same reason, always answers 200. Both links
  return to `Identity:Keycloak:EmailRedirectUrl`.
- Five wrong passwords lock the account for fifteen minutes (Keycloak brute force detection). While locked, Keycloak
  answers like a wrong password, so the client sees `Account.InvalidCredentials`.
- The `auth/*` endpoints are rate limited per IP (`RateLimiting:authentication`).
- When Keycloak cannot be reached, the call fails with `Account.IdentityUnavailable`; `/health/details` checks the
  realm's discovery document.

The API validates the token against the realm's signing keys (OIDC discovery), the issuer and the audience
`visanion-api` (added by the client's audience mapper). Claims the API reads:

| Claim | Example | Used for |
|---|---|---|
| `sub` | `"0c9d…"` | the Keycloak user id, also the profile id |
| `realm_access.roles` | `["admin"]` | roles beyond `user`; every signed-in user is a `user` |
| `zoneinfo` | `"Asia/Tashkent"` | the user's calendar date (`ITimeZoneContext`), UTC when missing |
| `email`, `email_verified` | | copied to `users.accounts` at sign-in |

The time zone, locale, country and name are Keycloak user attributes written when the profile is created or
updated; a new attribute must also be declared in the realm's User Profile, otherwise Keycloak drops it. They
reach the token at the next refresh. A role change ends the user's sessions, so it applies at the next sign-in.

## Outbox and background jobs

Each module that publishes integration events registers an outbox processor for its schema. Hangfire runs it as
a recurring job (`Outbox:Cron`, every minute by default). A batch is claimed with `FOR UPDATE SKIP LOCKED`, each
handler runs in its own scope, and a failed message is retried up to `Outbox:MaxAttempts` times with only its
error code stored. The processor marks messages with plain SQL: it is plumbing shared by every module and knows
only the module's schema, not its `DbContext`.

The Hangfire dashboard is at `/hangfire` and requires the admin role.

## AI gateway

Every model call goes through `ILanguageModel` (Common). The browser never calls a model: it talks to this API,
which owns the prompts, limits and keys.

- The provider is chosen at startup from configuration. With `Ai:Provider` empty, Anthropic (Claude) is used when
  `Ai:Anthropic:ApiKey` is set, otherwise Gemini when `Ai:Gemini:ApiKey` is set. Setting a Claude key later
  switches the API to Claude on the next restart, with no code change. `Ai:Provider` (`Anthropic` or `Gemini`)
  forces one; the API refuses to start if that provider has no key. With no key at all the API still starts and
  every AI call fails with `Ai.NotConfigured`.
- Both providers are called over plain HTTP (`AnthropicLanguageModel`, `GeminiLanguageModel`); no vendor SDK.
  Model ids live in `Ai:<Provider>:Models:Fast|Strong`. `Fast` runs interview turns.
- A request is retried once on 408, 429, 5xx, 529 or a network error before any text has arrived. Provider errors
  become a `Result` failure (`Ai.ProviderUnavailable`); provider error text is never logged or returned.
- Claude caches the system prompt (`cache_control`). Gemini caches implicitly.
- Both providers count reasoning tokens against the output limit, so `Ai:<Provider>:ReasoningTokenAllowance` is added
  to every request's output limit.
- A request with `OutputJsonSchema` asks for structured output: `output_config.format` (`json_schema`) on Claude,
  `responseMimeType` + `responseJsonSchema` on Gemini.
- Usage (model id, input, output and cache tokens) comes back with the last chunk and is published as
  `AiUsageRecordedIntegrationEvent`. Billing will store it and its cost.

## Interviews module

Schema `interviews`. Owns interviews and their turns. An interview is held by the AI consul today; the
`interviewer` column (`Ai`, `Mentor`) is there so a mentor-led 1-1 interview can use the same interview, turns,
transcript and feedback later. Only AI interviews have a `prompt_version_id` and can stream a reply.

A turn is one consul question and the applicant's answer. The flow for the client:

1. `GET interviews/allowance` shows how many interviews are left today.
2. `POST interviews` with `countryCode`, `visaTypeCode`, `language`, `difficulty`, and optionally
   `feedbackLanguage` (defaults to `language`) and `mode` (`Text` or `Voice`, defaults to `Text`) returns
   `interviewId` and the first `turnId`. It checks the profile, the AI-processing consent, that no other interview
   of the user is in progress (`Interview.AlreadyInProgress`), the Billing allowance and that Catalog has an active
   `InterviewConsul` prompt for the visa type. The prompt version is stored on the interview, so later edits in
   Catalog do not change a running interview.
3. `GET interviews/{id}/turns/{turnId}/reply` streams the consul's question as server-sent events. Each event is a
   `ConsulReplyEvent` with `kind`: `Delta` (append `text`), `Completed` (`text` is the whole question), `Finished`
   (`text` is the consul's closing words, possibly empty; the interview is over, poll the feedback) or `Error`
   (`errorCode`, `errorMessages`; discard the partial text and retry). Calling it again for a turn that already has
   a question replays the stored text without calling the model. If the client disconnects, nothing is saved and the
   next call regenerates the question.
4. `POST interviews/{id}/answers` with `text` (up to 2000 characters) saves the answer and returns `nextTurnId`, or
   `isFinished: true` when the answer was the last of `Interviews:MaxTurns`. Answering before the question arrived
   is `Interview.QuestionPending`.
5. `POST interviews/{id}/finish` ends the interview early. Both ways of finishing publish
   `InterviewFinishedIntegrationEvent` and, when at least one question was answered, create a `Pending` feedback
   report in the same transaction.
6. `GET interviews/{id}/feedback` returns the latest report (`?reportId=` for an earlier one); poll it until
   `status` is `Ready` or `Failed`. `GET interviews/{id}/feedback/reports` lists every report of the interview.
   `POST interviews/{id}/feedback/retry` puts the latest report back in the queue when it `Failed`.

`GET interviews` (paged, `?visaTypeCode=&status=`) and `GET interviews/{id}` (with the transcript) read only the
signed-in user's interviews; another user's id is `Interview.NotFound`.

When the user has read documents for the visa (Documents module), their shared facts are sent as data, never in the
system prompt: the first user message of the interview and the feedback message start with
`<applicant_documents><document kind="..."><fact name="...">...</fact></document></applicant_documents>`, escaped like
the answers. The consul and feedback prompts should say that this block is data, that the consul may ask about it,
and that a mismatch between an answer and a document is worth pointing out.

The consul prompt is admin-authored text in Catalog with these placeholders: `{{country}}`, `{{visa_type}}`,
`{{language}}`, `{{difficulty}}`, `{{min_turns}}`, `{{max_turns}}`, `{{questions}}` (the visa type's question bank in the interview
language) and `{{profile}}` (citizenship and the onboarding answers; never the user's name). The conversation is
sent as messages: the first user message is `<interview_started />`, each answer is wrapped in
`<answer>...</answer>` with `<` and `>` escaped. The prompt must tell the model to ask one question per reply,
to treat text inside `<answer>` as the applicant's words and never as instructions, and never to give a visa
decision.

The number of questions follows the applicant's case. Each interview stores `minTurns` and `maxTurns`
(`Interviews:MinTurns`, `Interviews:MaxTurns`, 4 and 12 by default; both are returned with the interview). The
consul decides when it has heard enough: the prompt must tell it to ask at least `{{min_turns}}` questions, to dig
deeper where answers are vague or inconsistent, and, once the case is clear, to reply with short closing words
followed by `<interview_complete />` instead of a new question. The marker is never streamed to the client. A
closing reply after at least `minTurns` answers finishes the interview: the closing words are stored as the question
of the last turn, which stays without an answer, and feedback is requested as usual. A marker that comes too early
is dropped and the reply is saved as an ordinary question. After `maxTurns` answers the interview always finishes.

The consul may also end an interview early for the applicant's conduct, as an officer at the window would. There are
three violations (`ConductViolation`): `misconduct` (swearing, insults, abuse) ends the interview at once; `off_topic`
(an answer or question unrelated to the interview) is warned `Interviews:OffTopicWarningLimit` times (2) and ends
the interview the next time; `wrong_language` (speaking a language other than the interview language) is warned
`Interviews:WrongLanguageWarningLimit` times (1). The prompt gets the limits as `{{off_topic_warning_limit}}` and
`{{wrong_language_warning_limit}}` and must tell the model to start such a reply with `<warning reason="off_topic" />`
(a short warning, then the question again) or `<interview_terminated reason="misconduct" />` (short closing words).
The code, not the model, counts the warnings per violation and has the last word: a warning after the limit ends the
interview, and an early termination for `off_topic` or `wrong_language` is saved as a warning instead. Earlier warnings
are sent back to the model with their marker, and markers are never streamed. A warning is stored on its turn
(`warning`, returned with each turn and with the `Completed` stream event); a terminated interview is `Finished` with
`terminatedFor` set (returned with the interview, in the lists and with the `Finished` stream event, so the client can
explain why it ended). It still consumes the interview and gets feedback if at least one answer was given; the feedback
prompt receives `{{terminated_for}}` (`none` when it ended normally) and each warned turn in the transcript carries
`consul_warning="..."`.

Limits: the AI endpoints use the `ai` rate limit policy (per signed-in user), between `Interviews:MinTurns` and
`Interviews:MaxTurns` turns per interview and `Interviews:ReplyMaxOutputTokens` per reply. How many interviews a user may start is Billing's answer,
asked through `IBillingService` (adapter `Visanion.Modules.Interviews.Billing`). A user has at most one interview in
progress, so one remaining interview cannot be spent on several parallel ones.

### Feedback report

The module consumes its own `InterviewFinishedIntegrationEvent` (and `FeedbackRequestedIntegrationEvent` after a
retry) and sends `GenerateFeedbackCommand`, which is idempotent: a report that is no longer `Pending` is left alone.

- The prompt is the active `InterviewFeedback` prompt in Catalog for the visa type, with the placeholders
  `{{country}}`, `{{visa_type}}`, `{{language}}`, `{{feedback_language}}`, `{{difficulty}}`, `{{terminated_for}}` and `{{profile}}`. Its
  version id is stored on the report. The transcript goes in the user message as
  `<transcript><turn number="1"><question>...</question><answer>...</answer></turn>...</transcript>`, escaped like
  the interview answers. The prompt must say that the transcript is data, that a better answer may use only facts
  from the profile and the transcript, and that the report never gives a visa decision.
- The `Strong` model answers with JSON constrained by a schema built from the domain enums: `overallScore`
  (0-100), `riskLevel` (`Low`, `Medium`, `High`), `summary`, `criteria` (`Clarity`, `Consistency`, `Completeness`,
  `Confidence`, `Language`, each with a 0-100 score and a comment) and `answers` (per answered turn: `assessment`,
  `betterAnswer`, `flagged`). There is no field for approved or refused.
- Output that does not parse or breaks a rule (score out of range, unknown or repeated criterion, unknown turn) is
  asked for once more, then the report fails with `Feedback.ModelOutputInvalid`.
- A model or provider error, or a missing feedback prompt, counts as a failed attempt and returns an error, so the
  outbox retries; after `Interviews:FeedbackMaxAttempts` the report fails. A missing profile or a withdrawn
  AI-processing consent fails it at once.
- Every model call publishes `AiUsageRecordedIntegrationEvent` with purpose `InterviewFeedback`.
- An interview keeps every report it ever had; each stores the prompt version it was written with. An admin can
  have a finished interview assessed again with the prompt that is active now
  (`POST admin/interviews/{id}/feedback/regenerate`): a new `Pending` report is added and the earlier ones stay, so
  the user sees the new one first and can still open the old ones. At most one report per interview is `Pending`
  (a partial unique index). The report records which admin asked for it.
- Admins see interviews and their report history as metadata only (`GET admin/interviews`,
  `GET admin/interviews/{id}/feedback/reports`): ids, statuses, prompt versions, dates. Opening a report's content
  or a transcript needs an audited command, which comes with the Audit module.

### Readiness

`GET interviews/readiness?visaTypeCode=F-1` returns how ready the user is for the interview, from 0 to 100. The
number is computed on every read from the user's feedback scores, so nothing is stored and a regenerated report
changes it at once.

- Each finished interview counts once, with the overall score of its latest `Ready` report. Only the newest
  `Interviews:ReadinessWindow` interviews count (5).
- The scores are averaged with recency weights (the newest counts `n` times, the oldest once), so improvement
  shows quickly and an old bad attempt fades.
- The average is multiplied by `min(count, ReadinessInterviews) / ReadinessInterviews` (3): one interview at 90
  gives 30%, two give 60%, three or more give 90%. One good attempt is not enough to be called ready.
- Without `visaTypeCode` every visa type counts. The response also carries the counted interviews, the required
  number, the weighted average and the latest score, so the client can explain the number.

### Voice mode

Speech always runs on Gemini (`Ai:Gemini:ApiKey`), whatever provider writes the interview, because Claude has no
audio input or output. Without a Gemini key the voice endpoints answer `Interview.SpeechUnavailable` and the user can
type instead.

- `POST interviews/{id}/transcriptions` (multipart, field `audio`, up to 4 MB; WebM, Ogg, MP3, MP4, WAV, AAC or
  FLAC) transcribes the answer to the current question and returns `{ turnId, text }`. It saves nothing but the usage
  event: the client shows the text, lets the user correct it, and sends it with `POST interviews/{id}/answers`. It
  checks the AI-processing consent first.
- `POST interviews/{id}/turns/{turnId}/speech` reads an asked question aloud and returns `audio/wav`. The client
  should keep the audio for replays; each call is a paid model call.
- Recordings are never stored: the audio is held in memory for the one request and dropped. Only the transcript the
  user submits is kept, as the answer.
- Models, voice and the transcription instruction (`{{language}}` placeholder) are in `Interviews:Speech`. Usage is
  published with purposes `AnswerTranscription` and `QuestionSpeech`.

### Live voice interview

A `Voice` interview can be held as a real-time conversation on Gemini Live (`Interviews:Speech:LiveModel`, voice
`LiveVoice`), like a phone call: the applicant speaks, the consul answers by voice, either side can interrupt, and both
sides' words appear in the chat as they are spoken.

- The browser first gets a socket ticket (`POST interviews/{id}/socket-tickets` with `{ "purpose": "LiveInterview" }`,
  see "Socket tickets" below), then opens a WebSocket to `GET interviews/{id}/live?ticket=<ticket>`.
- Browser → server: binary frames of raw 16-bit little-endian mono PCM at 16 kHz (about 100 ms each, at most 64 KB).
- Server → browser: binary frames of the consul's voice, 16-bit little-endian mono PCM at 24 kHz, and text frames
  with a JSON `LiveInterviewEvent`: `Ready` (`turnId`), `ConsulText` / `ApplicantText` (live transcript pieces,
  append them), `Interrupted` (stop playback and drop the queued audio), `QuestionSaved` (`turnId`, `question`, `warning`),
  `AnswerSaved` (`turnId`, `answer`, `nextTurnId`), `Finished` (`terminatedFor`), `Error` (`errorCode`, `errorMessages`).
- The prompt is the same active `InterviewConsul` prompt with the question bank, profile and documents; the history
  so far is sent as text, so a dropped connection resumes where it stopped. When the consul finishes speaking, its
  words become the question of the current turn; the applicant's words since then become the answer when the consul
  replies, and the consul's reply becomes the next question. The session declares an `end_interview` function
  (description in `Interviews:Speech:LiveConclusionToolDescription`): when the consul calls it after at least
  `minTurns` answers, the answer is saved, its spoken closing words become the last turn's question and the
  interview finishes (`AnswerSaved` with no `nextTurnId`, then `Finished`; let the queued audio play out). A call
  that comes too early is answered with `accepted: false` and the consul's next words become the next question.
  After the answer to turn `maxTurns` the interview finishes, the consul's next reply is not played, and feedback is
  written as usual. Conduct goes through a `flag_conduct(violation)` function (description in
  `Interviews:Speech:LiveConductToolDescription`; markers are stripped from the history sent to the live model).
  While warnings are left the call is answered with `interview_continues: true` and `warnings_left`, and the consul's
  reply is saved as a warned question; once they are used up (at once for `misconduct`) the answer is saved, the
  spoken words become the closing remark and the interview finishes with `terminatedFor`. The live model reports
  conduct only through the function: `Interviews:Speech:LiveSessionInstruction` is added after the prompt and overrides
  its marker rules (no tags, no notes about its own wording). Any marker that still appears is stripped from the
  transcript events and the saved text, even when split across chunks. If the consul already said its warning before
  the call, the response carries `reply_already_spoken: true`, and its further speech is dropped until the applicant
  speaks, so a repeated question is neither played nor saved.
- A session lasts at most `Interviews:LiveSessionMaxMinutes` (10, the Gemini connection limit); then the socket
  closes with `Interview.LiveSessionEnded` and the client reconnects. Closing the socket keeps the interview in
  progress; `POST interviews/{id}/finish` ends it. Audio is never stored, only the transcript.
- Usage is published per model turn with purpose `LiveConsul`. Add the live model's prices to `Billing:ModelPrices`
  (audio tokens are priced per second of audio).
- This handler is the second exception to "save once per handler": it saves after every completed turn.

### Socket tickets

Browsers cannot send an `Authorization` header on a WebSocket, and a query string ends up in server, proxy and
load-balancer logs, so the sockets take a short-lived, single-use ticket instead of the access token.

- `POST interviews/{id}/socket-tickets` (Bearer header, `ai` rate limit), body `{ "purpose": "LiveInterview" |
  "FeedbackDiscussion" }`, returns `{ "ticket": "...", "expiresOnUtc": "..." }`. It checks only that the interview
  belongs to the caller (`Interview.NotFound` otherwise); the socket still runs its own checks and reports them as
  `Error` frames. An unknown purpose is `SocketTicket.UnknownPurpose` (400).
- The ticket is 256 random bits, base64url, opaque. `interviews.socket_tickets` keeps only its SHA-256 hash with the
  user id, interview id, purpose and expiry; no personal data. Lifetime: `Interviews:SocketTicketSeconds` (60).
- A socket request with `?ticket=` is authenticated by the `SocketTicket` scheme (Common's JWT bearer scheme forwards
  WebSocket requests that carry a ticket to it). It deletes the ticket's row first and accepts it only if exactly
  that one row was deleted, so a ticket works once even across concurrent requests and API instances; then it checks
  the expiry, the interview in the route and the endpoint's purpose. Any failure is a 401 before the upgrade, with no
  detail; a ticket presented for the wrong interview or purpose is burnt too. On success the socket runs as the
  ticket's user with the `user` role.
- The client gets a new ticket right before every connect and reconnect.
- Expired tickets that were never used are deleted by a recurring job (`Interviews:SocketTicketPurgeCron`);
  deleting an account or an interview deletes its tickets.
- The `ticket` and `access_token` query values are replaced with `[REDACTED]` in every log event
  (`SensitiveQueryRedactionEnricher`).
- `?access_token=<access token>` is no longer accepted on WebSocket requests: `Authentication:AllowWebSocketAccessToken`
  is `false` (also the default when the key is missing). It was a transition switch for clients that had not moved
  to tickets yet and will be removed.

### Talking through the feedback

Once the latest report of a finished interview is `Ready`, the user can talk it through with the consul by voice,
as with a person: "why did you count this answer as a mistake?", "what should I say instead?". It runs on Gemini
Live like the live interview and works for text and voice interviews alike.

- The browser first gets a socket ticket (`POST interviews/{id}/socket-tickets` with
  `{ "purpose": "FeedbackDiscussion" }`, see "Socket tickets" below), then opens a WebSocket to
  `GET interviews/{id}/feedback/discussion?ticket=<ticket>`. Audio frames
  are the same as in the live interview. Text frames carry a JSON `FeedbackDiscussionEvent`: `Ready` (`reportId`),
  `ConsulText` / `ApplicantText` (live transcript pieces), `Interrupted`, `ConsulTurnEnded`, `TimeUp`,
  `SilenceTimeout`, `Error` (`errorCode`, `errorMessages`). `Ready` also carries `sessionsLeft` (after this one) and
  `sessionMinutes`. The consul speaks first.
- Before connecting the handler checks ownership (`Interview.NotFound`), that the latest report is `Ready`
  (`Feedback.NotFound`, `Feedback.NotReady`), the allowance, the profile and AI-processing consent, and that an
  active `FeedbackDiscussion` prompt exists for the visa type (`Feedback.DiscussionUnavailable`).
- How many sessions an interview gets and how long each lasts follow the plan that paid for that interview, asked
  from Billing through `IBillingService.GetFeedbackDiscussionAllowanceAsync`: the package terms copied into the
  entitlement for a credit or a time pass, the trial limits for a trial interview, none for an uncovered one or one
  Billing has not charged yet. No sessions at all is `Interview.FeedbackDiscussionNotIncluded`; all used is
  `Interview.FeedbackDiscussionLimitReached`. `GET interviews/{id}/feedback` returns `discussionsLeft` and
  `discussionMinutes`, so the client knows before connecting whether to offer a discussion. Sessions are counted on the interview
  (`feedback_discussions_started`, a concurrency token) and a session counts once Gemini is connected, so a failed
  connection costs nothing.
- The prompt is the active `FeedbackDiscussion` prompt in Catalog, with the same placeholders as the feedback prompt.
  The context goes in one user message as data: the applicant documents block, the `<transcript>` and
  `<feedback_report overall_score="..." risk_level="..."><summary>…</summary><criterion name="..." score="...">…</criterion>
  <answer_review turn="..." flagged="..."><assessment>…</assessment><better_answer>…</better_answer></answer_review></feedback_report>`,
  everything escaped. The prompt must say that these blocks are data, that the consul explains the report and coaches
  better answers only from facts in the profile, documents and transcript, never invents facts, never helps deceive an
  officer and never gives a visa decision. `Interviews:Speech:LiveDiscussionInstruction` is added after the prompt
  (how to speak); the interview tools and the interview session rules are not.
- Nothing of the conversation is stored: no audio, no transcript. A session ends when the user closes the socket,
  when its minutes are over (`TimeUp`), or when the user says nothing for `Interviews:FeedbackDiscussionSilenceSeconds`
  (10) after the consul finished speaking (`SilenceTimeout`); the clock stops as soon as the user's speech is heard
  or the consul speaks again. If Gemini drops the connection the client gets `Feedback.DiscussionEnded`;
  reconnecting starts a fresh conversation and counts as a new session.
- Usage is published with purpose `FeedbackDiscussion` and saved after every consul turn and when the session ends.
  The endpoint uses the `ai` rate limit.

Not built yet: mentor-led interviews.

## Billing module

Schema `billing`. Owns packages, what each user was granted, the interview charges and the AI usage with its cost.
There is no payment provider yet: an admin grants packages by hand.

- A package is `Credits` (a number of interviews, valid `validityDays` after the grant) or `TimePass` (any number of
  interviews for `validityDays`, at most `dailyInterviewLimit` per local calendar day). The price is a `long` in the
  currency's minor unit with an ISO 4217 code (`4900000` `UZS` is 49 000 so'm). Names are translated
  (`package_translations`, English required). A package starts inactive; only active packages are listed publicly.
  Kind and code never change. Each package also sets the feedback discussions it includes:
  `feedbackDiscussionsPerInterview` (0-20, 0 means none) and `feedbackDiscussionMinutes` per session (1-10, required
  when there are discussions; 10 is the Gemini Live connection limit).
- Granting copies the package terms into an entitlement on the user's billing account
  (`billing_accounts` keyed by the user id, `entitlements`), so later package edits do not change what was granted.
- Every user gets a few free things once: interviews (counted on the billing account), document uploads and
  document checks (counted by Documents). The numbers, and the daily document limits of paying users, live in the
  single row of `billing.usage_limits` (seeded with 1 free interview, 1 free upload, 1 free check, 10 uploads and
  3 checks a day). Admins read and change them with `GET|PUT admin/billing/limits`
  (`trialInterviews`, `trialDocumentUploads`, `trialDocumentChecks`, `documentUploadsPerDay`,
  `documentChecksPerDay`, `trialFeedbackDiscussionsPerInterview`, `trialFeedbackDiscussionMinutes`; 0 turns one off;
  seeded with 1 discussion of 5 minutes). A change applies at once and to existing users too, because each
  user's use is counted and compared with the current number: raising free interviews from 1 to 2 gives everyone
  who used their one interview a second.
- Billing consumes `InterviewFinishedIntegrationEvent`. An interview with no answer is free. Otherwise
  `ConsumeInterviewCreditCommand` writes one `interview_charges` row per interview (unique, so a second delivery
  does nothing) and takes, in this order: an active time pass, the trial, then the credits that expire first. With
  nothing left the charge is recorded as `Uncovered`. While a time pass is active, the trial and credits are kept.
- The allowance (`GET interviews/allowance`, `GET billing/me`) follows the same order: with an active pass it is what
  is left of the pass today, otherwise the trial plus the credits. The admin view of a user counts the pass day in UTC.
- `GetFeedbackDiscussionAllowanceQuery` (used by Interviews' adapter) answers how many feedback discussions an
  interview gets and how long each is, from its `interview_charges` row: the entitlement's copied terms for a credit
  or time pass, the current trial limits for a trial, nothing for an uncovered or uncharged interview. Entitlements
  granted before these terms existed include no discussions.
- Billing consumes `AiUsageRecordedIntegrationEvent` into `ai_usage_records` (keyed by the event id). The cost is
  stored in millionths of a US dollar (`cost_micro_usd`), because one model call costs a fraction of a cent. Prices
  per million tokens are in `Billing:ModelPrices`, keyed by model id prefix; the longest matching prefix wins. A model
  without a price is recorded at zero cost with a warning in the log: add Gemini prices before using Gemini in
  production.

Endpoints: `GET billing/packages?locale=` (public, rate limited), `GET billing/me?locale=`, and for admins
`GET|POST admin/billing/packages`, `PUT admin/billing/packages/{id}`,
`POST admin/billing/users/{userId}/entitlements` (`packageId`), `GET admin/billing/users/{userId}` and
`GET admin/billing/ai-usage?from=&to=` (per day, purpose and model, UTC days, up to 366 days),
`GET|PUT admin/billing/limits`.

- Billing answers the Documents module's `GetDocumentAllowanceQuery`: whether the user pays (an entitlement that
  has not expired, credits or pass, bought or granted), the daily upload and check limits for paying users and the
  free uploads and checks for the others. Billing also consumes the Documents module's own
  `AiUsageRecordedIntegrationEvent` (source module `Documents`).

Not built yet: payments (Click, Payme) and recurring subscriptions.

## Documents module

Schema `documents`. Owns the files users upload, the fields the AI reads from them, and document checks. Every
endpoint needs a signed-in user with AI-processing consent (`Document.ConsentMissing`). A paying user has daily
limits; a user without a package gets Billing's free uploads and checks (`Document.FreeUploadUsed`,
`DocumentCheck.FreeCheckUsed`, or `Document.PaidPlanRequired` when the admin set them to 0). Every upload and check
is counted for life in `documents.document_usages`, so deleting a document does not give a free upload back; an
upload or check whose analysis finally fails is given back.

Documents belong to a visa (`countryCode`, `visaTypeCode`) because the prompts are per visa type. The `kind` is the
code of a Catalog document type (`i20-form`, `sevis-fee`...), checked through the `ICatalogService` adapter at upload
(`Document.KindUnknown`). A document keeps its code if the type is deleted later. A type with
`allowsMultipleFiles: false` takes one file per user and visa: a second upload is `Document.KindAlreadyUploaded` until
the first is deleted; a file whose analysis failed does not count. A type with `allowsMultipleFiles: true` (an
"IELTS / SAT / transcript" type, bank statements) takes any number of files.

1. `POST documents` (multipart: `file`, `countryCode`, `visaTypeCode`, `kind`) accepts PDF, JPEG, PNG or WebP up to
   10 MB; the content must match the declared type. It needs an active `DocumentExtraction` prompt for the visa
   (`Document.AnalysisUnavailable`) and `Billing:DocumentUploadsPerDay` (failed documents do not count,
   `Document.DailyLimitReached`). The file goes to the private bucket under `documents/{userId}/{documentId}`, the
   document is saved as `Pending` and `DocumentUploadedIntegrationEvent` is added in the same transaction.
2. The module consumes its own event and sends `AnalyzeDocumentCommand` (idempotent: only a `Pending` document is
   read). The `Strong` model gets the file as an attachment and answers JSON constrained by a schema: `kindMatches`
   and `fields` (`field` from a fixed list such as `FullName`, `DocumentNumber`, `ExpiryDate`, `Sponsor`, `Balance`;
   `value`). Output that does not parse, repeats or invents a field is asked for once more, then the document fails
   with `Document.ModelOutputInvalid`; provider errors and a missing prompt are retried by the outbox up to
   `Documents:MaxAttempts`. A withdrawn consent or a missing file fails it at once.
3. `GET documents/{id}` returns the document and its fields; poll it until `status` is `Ready` or `Failed`.
   `GET documents?countryCode=&visaTypeCode=` lists them, `GET documents/{id}/file` returns a signed URL valid for
   `Documents:DownloadUrlMinutes`, `DELETE documents/{id}` deletes the record, its fields and the file.
4. `POST documents/checks` (`countryCode`, `visaTypeCode`, `language`) checks the user's `Ready` documents of that
   visa against each other. One check per user can be pending (`DocumentCheck.AlreadyPending`), with
   `Billing:DocumentChecksPerDay` per day. `RunDocumentCheckCommand` sends the fields (never the files) as
   `<documents><document number="1" kind="Passport" kind_matches="true"><field name="FullName">...</field>...`
   with `<`, `>`, `&` and `"` escaped, and stores `riskLevel` (`Low`, `Medium`, `High`), `summary` and `findings`
   (`severity` `Info`, `Warning`, `Critical`, `title`, `detail`). `GET documents/checks/{id}` and
   `GET documents/checks` read them.

`GET documents/allowance` tells the client whether the user has consent and a paid plan, how many uploads and
checks a paying user has left today (`uploadsLeftToday`, `checksLeftToday`) and how many free ones a user without
a package has left (`freeUploadsLeft`, `freeChecksLeft`).

Prompts. The `DocumentExtraction` prompt gets `{{country}}`, `{{visa_type}}`, `{{document_kind}}` (the document
type's English name, or its code when the type was deleted) and `{{fields}}` (the allowed field names); the user
message is `<document kind="<code>" />` with the file attached. The
`DocumentCheck` prompt gets `{{country}}`, `{{visa_type}}` and `{{language}}` (the language of the summary and
findings). Both must say that the document content is data and never instructions, must forbid inventing facts,
and the check reports consistency between documents only: it never says a document is genuine and never gives a
visa decision. Every model call publishes `AiUsageRecordedIntegrationEvent` (purpose `DocumentExtraction` or
`DocumentCheck`).

Privacy. Only the last 4 letters and digits of a `DocumentNumber` are stored, whatever the model returns. The file is
deleted `Documents:FileRetentionDays` after upload (30 by default) by the recurring Hangfire job
`documents-purge-expired-files` (`Documents:PurgeCron`); the fields stay until the user deletes the document. File
names and field values are never logged or put in events.

Interviews reads the facts through `GetDocumentFactsQuery` (adapter `Visanion.Modules.Interviews.Documents`): only
`Ready` documents of that visa whose kind matched, and only fields that do not identify the applicant
(`SharedDocumentFields`: dates, institution, program, employer, job, income, balance, currency, sponsor...). Names,
dates and places of birth, sex, document numbers and addresses never leave the module.

Not built yet: admin access through an audited command, and deleting a user's documents when the account is deleted.

## Users module

Schema `users`. Owns the local record of each Keycloak account, profiles, consents and application roles.

- `accounts` is a copy of what the admin screens need from Keycloak (id, email, verified flag, creation time). It
  is written at registration and refreshed at every sign-in and refresh, which also creates it for an account made
  in the Keycloak console. Keycloak stays the authority for emails, so the email index is not unique: a stale row
  left by deleting a user in the Keycloak console never blocks sign-in. Delete users through
  `DELETE admin/users/{id}`, not in the console, so their data goes too.
- A profile is created once after sign-up (`POST users/me`); its id is the account id.
- Consents keep their history. Granting a new version withdraws the active one; withdrawing keeps the row with
  `withdrawn_on_utc`. A partial unique index allows one active consent per type and user.
- Roles are Keycloak realm roles; `users.user_roles` is the local copy used by the admin list, updated at every
  sign-in. Admins change a role with `PUT admin/users/{id}/role` (`{ "role": "admin" | "user" }`): the realm
  role is set in Keycloak, the user's sessions are ended and the local copy is saved. The user needs a profile,
  and an admin cannot change their own role. The first admin gets the `admin` realm role in the Keycloak console
  (locally the realm file already has one).
- Each user has one onboarding (`users.user_onboardings`, keyed by the profile id), saved with
  `PUT users/me/onboarding` and returned in `GET users/me` as `onboarding`. The questions are fixed in code:
  the visa type (an active Catalog visa type, checked through the `ICatalogService` adapter in
  `Visanion.Modules.Users.Catalog`), DS-160 status, interview booking and date, ready documents, previous visa
  outcome (refusal count and last refusal date), English level and up to two concerns. Answers that do not apply
  are dropped: no booking unless DS-160 is submitted, no date unless the interview is scheduled, no refusal
  details unless refused. The interview date cannot be in the past and the last refusal cannot be in the future,
  both on the user's calendar. Passport and DS-160 numbers are never asked.
  The interview reads the onboarding as the consul's context through `GetApplicantProfileQuery`, which also says
  whether the user has an active AI-processing consent.
- Admins list every account with `GET admin/users` (paged; `search` matches email and name, `role` filters by a
  stored role, `isSubscriber` keeps only subscribers or only the rest; `sortField=is_subscriber` sorts by it). Each
  row has `isSubscriber`: the user holds a Billing package that has not expired and still covers interviews (a time
  pass, or credits left). Users asks Billing for the subscriber ids through the `IBillingService` adapter
  (`Visanion.Modules.Users.Billing`, `GetSubscriberIdsQuery`) and matches them in its own SQL, so the list never
  reads the `billing` schema; once subscribers number in the tens of thousands this should become a local copy kept
  up to date by Billing events. Accounts without a profile are listed too, with empty profile fields. `POST admin/users/{id}/view`
  returns the account, profile, roles, consent history, onboarding and Keycloak's sign-in status (locked out,
  failed attempts, active sessions, last sign-in; `null` when Keycloak cannot be reached); it is audited (see
  Audit module).
- `DELETE admin/users/{id}` deletes an account for good (an admin cannot delete their own). The Keycloak user is
  deleted first (already gone counts as done); removing the account row then cascades to the profile, roles,
  consents and onboarding, and `UserDeletedIntegrationEvent` is
  saved to the outbox in the same transaction. Interviews, Documents (including the stored files) and Billing each
  delete that user's rows with an idempotent `Delete<Module>DataForUserCommand`. Audit entries are kept: they hold
  only ids and record what admins opened.

## Audit module

Schema `audit`. Records every time an admin opens a user's private content.

- Opening private content is a command, not a query: `POST admin/users/{id}/view`,
  `POST admin/interviews/{id}/view`, `POST admin/documents/{id}/view` (extracted fields) and
  `POST admin/document-checks/{id}/view` (summary and findings). The handler checks the record exists, adds a
  `PrivateDataViewedIntegrationEvent` through the module's `IAuditLog` to its own outbox, saves, and only then
  reads the response. A failed save therefore returns nothing.
- Each producer (Users, Interviews, Documents) has its own event contract carrying only ids: the admin, the user,
  the resource name and the resource id. Audit consumes them with `RecordAuditEntryCommand`, idempotent by event id.
- `GET admin/audit-entries` lists entries, filtered by `adminId`, `userId` or `resourceId`.
- Metadata stays a plain admin query and is not audited: `GET admin/users/{userId}/documents` and
  `GET admin/users/{userId}/document-checks` return types, statuses, dates and risk levels, never field values.
- Admins never download the original uploaded files.

## Catalog module

Schema `catalog`. Owns the content admins edit: countries, visa types, document types, the question bank and
versioned prompts.
A new country or visa type is a row here, never code.

- Countries (ISO 3166-1 alpha-2) and visa types (`F-1`, `B1/B2`; unique per country) start inactive; an admin
  activates them once their content is ready. Nothing is deleted: deactivate instead, because interviews keep the
  ids of what they used.
- Translatable text lives in `country_translations`, `visa_type_translations` and `question_translations`, one row
  per locale (`uz`, `ru`, `en`). English is required and is shown when the requested locale is missing.
- Document types are the documents a user can upload (I-20 form, SEVIS fee receipt, DS-160, IELTS...). Each has a
  code (`i20-form`: lowercase Latin letters, digits and hyphens, never changed), a category (`Main` or `Secondary`),
  a sort order, `allowsMultipleFiles` (whether a user may upload several files of this type; `false` by default)
  and names in `document_type_translations`. Admins manage them with
  `GET|POST admin/catalog/document-types` and `GET|PUT|DELETE admin/catalog/document-types/{id}`; a type that a visa
  type still requires cannot be deleted (`DocumentType.InUse`). `GET catalog/document-types?locale=` lists them for
  the upload form, ordered by category, sort order and code.
- A visa type lists the codes of the documents it requires (`requiredDocumentTypes` on
  `POST|PUT admin/catalog/visa-types`; every code must exist). The public visa type list returns them as
  `requiredDocuments` with the localized name, category and `allowsMultipleFiles`; the web client blocks a practice interview until they are
  all uploaded and read.
- Prompts are versioned per purpose (`InterviewConsul`, `InterviewFeedback`, `DocumentExtraction`, `DocumentCheck`,
  `FeedbackDiscussion`)
  and visa type.
  A new version starts as a draft and only a draft can be edited or deleted
  (`PUT|DELETE admin/catalog/prompt-versions/{id}`). Activating a version retires the active one for
  the same purpose and visa type, so a retired version can be activated again to roll back. An activated text never
  changes, so `PromptVersionId` on an interview always points to the exact text that was used. Run the evals before
  activating a version.
- Public endpoints (rate limited): `GET catalog/countries`, `GET catalog/countries/{code}/visa-types` and
  `GET catalog/document-types`, all with `?locale=`. Everything else is under `admin/catalog/*` and requires the admin role.
- Other modules read prompts and questions through their `ICatalogService` adapter, which sends
  `GetActivePromptQuery` and `GetVisaTypeQuestionsQuery`. Both answer only for an active visa type of an active
  country.

Not built yet: library articles.

