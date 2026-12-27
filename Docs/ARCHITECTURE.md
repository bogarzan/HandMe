# HandMe Architecture

## Overview
HandMe is a learning-oriented, full-stack peer-to-peer marketplace inspired by Vinted, intended to exercise production-relevant technologies used across modern web applications.

## Stack
- **Backend:** ASP.NET Core, EF Core
- **Frontend:** React + TypeScript (Vite)
- **Database & Messaging:** PostgreSQL, Redis, RabbitMQ
- **Observability:** OpenTelemetry
- **IDE & Agents:** JetBrains Rider with Air / ACP integration for Gemini CLI 0.74.1 via `gemini.cmd --acp`, using `GEMINI_API_KEY` from the environment; Antigravity and Junie Lite as needed

## Documentation Boundary
- Project docs live under `Docs/` in the repository (`C:\Work\HandMe\Docs`).
- Gemini Desktop is completely separate from Rider and reserved for Q&A and a standalone **Learning Notes** document.