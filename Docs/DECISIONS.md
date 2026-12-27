# Architectural & Workflow Decisions

## ADR-001: Gemini Desktop Decoupled from Rider
- **Status:** Accepted
- **Decision:** Keep Gemini Desktop completely detached from JetBrains Rider and reserve it solely for Q&A and a separate Learning Notes document.
- **Rationale:** Avoids duplicated agent state and keeps IDE edits scoped to local workspace tooling.

## ADR-002: Local Repository Documentation
- **Status:** Accepted
- **Decision:** Keep `Docs/` as plain Markdown files in the local repository.
- **Rationale:** Keeps project documentation alongside the codebase and available within the workspace.

## ADR-003: Gemini CLI via ACP in Rider
- **Status:** Accepted
- **Decision:** Configure Gemini CLI (`0.74.1`) in Rider's Air/ACP flow via `gemini.cmd --acp`, with `GEMINI_API_KEY` supplied through the environment.
- **Rationale:** Allows direct, reviewable edits to `Docs/*.md` inside Rider without copy-pasting from external chats.

## ADR-004: React + TypeScript (Vite) Frontend
- **Status:** Accepted
- **Decision:** Build the frontend as a Vite + React + TypeScript single-page application calling the ASP.NET Core Web API directly.
- **Rationale:** Keeps backend logic strictly inside ASP.NET Core (clear API, auth, CORS, and OpenTelemetry boundaries) while covering widely used frontend tooling without adding a second server layer like Next.js.