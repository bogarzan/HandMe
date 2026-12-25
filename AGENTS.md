# HandMe — Agent Guidelines

## Project Context
HandMe is a learning-oriented, full-stack peer-to-peer marketplace inspired by Vinted, built with ASP.NET Core, PostgreSQL, EF Core, Redis, RabbitMQ (or Azure Service Bus), and OpenTelemetry. The architecture prioritizes production-grade backend reliability: Stripe payments, escrow state transitions, and strict concurrency control.

## Rules for AI Agents
- Read `Docs/ARCHITECTURE.md`, `Docs/DECISIONS.md`, and `Docs/CURRENT_SLICE.md` before making multi-file changes.
- Keep changes tightly scoped to the active vertical slice in `CURRENT_SLICE.md`.
- Prefer explicit PostgreSQL transactions, idempotency keys, and EF Core optimistic/pessimistic concurrency checks for any financial or escrow state change.
- Never hardcode secrets or Stripe API keys; use configuration/user-secrets.
- Keep `Docs/` as local repository Markdown.
- Keep Gemini Desktop completely detached from Rider and reserve it for Q&A and a standalone Learning Notes document.
- Use Gemini CLI `0.74.1` in Rider Air/ACP via `gemini.cmd --acp`; provide `GEMINI_API_KEY` through the environment, never by committing it.
- Treat `Docs/CURRENT_SLICE.md` as the single rolling record of the active slice; update it as work progresses and when a milestone is completed.
- Do not modify files outside the current task scope without asking.

## Conventions
- Language: C# / .NET (latest LTS/installed SDK)
- Style: Clear domain naming, async/await throughout, CancellationToken passed to I/O calls.
- Testing: Write targeted unit/integration tests for state transitions and concurrency edge cases.