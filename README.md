# Gangsters Organized Crime - MVP Scaffold

This workspace includes a requirements spec and an initial scaffold for the server-authoritative backend.

Next steps:
- Integrate PostgreSQL via EF Core migrations
- Add Redis-backed job queue and background worker
- Add JWT authentication and rate limiting
- Build a mobile-first frontend (PWA or React Native)

Notes:

The frontend uses VITE_API_BASE (defaults to http://localhost:5000/api). If your API runs on another port, set VITE_API_BASE in .env before npm run dev.
The API currently allows permissive CORS for dev. Remember to tighten this for staging/production.

Harden CORS and add env-based config for production?
AuthController uses the JWT_SECRET env var (falling back to config/env). Ensure POSTGRES_CONN and JWT_SECRET are set for production/dev as appropriate.
This is a simple MVP login by name (no password). We can add proper credentials, refresh tokens, and secured registration next.