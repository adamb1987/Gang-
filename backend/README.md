# Backend scaffold

This folder contains a minimal .NET 8 scaffold for the server-authoritative game backend.

It includes:
- `Game.Domain` domain models and services
- `GameApi` minimal Web API that delegates to domain services
- `Game.Domain.Tests` unit tests (xUnit)

Notes:
- This is a scaffold for the MVP; integrate PostgreSQL, Redis, EF Core, and Azure deployment in next steps.
