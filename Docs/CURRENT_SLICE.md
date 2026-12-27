# Current Slice — HandMe

## Project Purpose
HandMe is a peer-to-peer marketplace built on ASP.NET Core, EF Core, PostgreSQL, Redis, RabbitMQ, and OpenTelemetry, with local-only repository documentation in `C:\Work\HandMe\Docs`.

## Active Slice: Slice 1 — Solution Skeleton & Local Infrastructure Baseline (Complete)
- **Goal:** Establish a buildable ASP.NET Core Web API solution, health check endpoint, local PostgreSQL/Redis/RabbitMQ stack, and baseline OpenTelemetry instrumentation.
- **Scope:**
  - Scaffold the API solution and core projects under `C:\Work\HandMe`.
  - Add `/health` endpoint and EF Core PostgreSQL connection wiring.
  - Bring up PostgreSQL, Redis, and RabbitMQ locally (e.g., Docker Compose).
  - Configure OpenTelemetry ASP.NET Core + HTTP/DB instrumentation to local console/collector output.
- **Out of Scope (Later Slices):** Listings CRUD, authentication, caching/outbox flows, and full marketplace workflows.
- **Done Criteria:**
  - [x] `dotnet build` passes with zero errors (0 warnings, 0 errors).
  - [x] `GET /health` returns `200 OK` (`Healthy`) and emits correlated OpenTelemetry trace/log entries (`SELECT 1` + `GET /health`).
  - [x] Initial EF Core migration (`20261226193200_InitialBaseline`) applies cleanly against local PostgreSQL.

## Workspace & Tooling Notes
- **Docs:** Plain local Markdown files only; no Google Drive sync references, no `CURENT_SLICE.md` typo file, and remove `Docs/.tmp.driveupload` if still present.
- **Agents:** Gemini Desktop is detached from Rider (Q&A and Learning Notes only). Gemini CLI (`0.74.1` via `gemini.cmd --acp`) is reserved for scoped local diffs when quota is available.

## Next Actions
- [x] Confirm `Docs/.tmp.driveupload` is removed and commit the docs baseline in Git.
- [x] Scaffold the ASP.NET Core Web API solution (`HandMe.slnx`, `src/HandMe.Api`, `src/HandMe.Infrastructure`), `compose.yaml`, EF Core PostgreSQL wiring, OpenTelemetry console exporters, and `/health` endpoint (`dotnet build` passes with 0 warnings / 0 errors).
- [x] Start Docker Desktop, run `docker compose up -d --wait`, generate/apply the initial EF Core migration (`20261226193200_InitialBaseline`), and verify `GET /health` returns `200 OK` (`Healthy`) with correlated OpenTelemetry trace/log output.