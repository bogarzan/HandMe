# Current Slice — HandMe

## Project Purpose
HandMe is a peer-to-peer marketplace built on ASP.NET Core, EF Core, PostgreSQL, Redis, RabbitMQ, and OpenTelemetry, with local-only repository documentation in `C:\Work\HandMe\Docs`.

## Active Slice: Slice 2 — Frontend Shell & End-to-End Listings Vertical Slice (Complete)
- **Goal:** Establish the Vite + React + TypeScript frontend (`web/`) and deliver an end-to-end Listings feature backed by PostgreSQL through ASP.NET Core.
- **Scope:**
  - Add `Listing` entity, `ListingStatus` enum, EF Core Fluent API configuration, and `AddListings` migration.
  - Add `/api/listings` CRUD minimal API endpoints with validation and DTOs.
  - Scaffold `web/` with Vite + React + TypeScript, dev proxy to the API, and a UI to list, create, and remove listings.
  - Add targeted unit tests for listing validation/state rules.
- **Out of Scope (Later Slices):** Authentication/users, image uploads, Stripe payments/escrow, Redis caching, RabbitMQ outbox events.
- **Done Criteria:**
  - [x] `AddListings` EF Core migration (`20261227114345_AddListings`) applies cleanly to local PostgreSQL.
  - [x] `dotnet build` (0 warnings, 0 errors) and `dotnet test` (12/12 passed) pass with zero errors.
  - [x] `npm.cmd --prefix web run build` (`tsc -b && vite build`) passes with zero TypeScript/Vite errors.
  - [x] Creating, listing, updating, and soft-deleting a listing verified live against PostgreSQL (`POST 201` → `GET` → `PUT 200` → `DELETE 204`).

## Completed Slices
- **Slice 1 — Solution Skeleton & Local Infrastructure Baseline:** Complete (`d69e6f5`). `HandMe.slnx`, `src/HandMe.Api`, `src/HandMe.Infrastructure`, `compose.yaml` (PostgreSQL 17, Redis 7, RabbitMQ 4), `20261226193200_InitialBaseline` migration, `/health` (`200 OK` / `Healthy`), and correlated OpenTelemetry console traces/logs verified.

## Workspace & Tooling Notes
- **Docs:** Plain local Markdown files only; no Google Drive sync references, no `CURENT_SLICE.md` typo file, and remove `Docs/.tmp.driveupload` if still present.
- **Agents:** Gemini Desktop is detached from Rider (Q&A and Learning Notes only). Gemini CLI (`0.74.1` via `gemini.cmd --acp`) is reserved for scoped local diffs when quota is available.

## Next Actions
- [x] Add `Listing` entity, EF Core configuration, and `AddListings` migration.
- [x] Add `/api/listings` CRUD endpoints in `HandMe.Api`.
- [x] Scaffold `web/` (Vite + React + TypeScript) and connect it to `/api/listings`.
- [x] Add unit tests (`tests/HandMe.Tests`) and verify backend + frontend builds and live API flow.