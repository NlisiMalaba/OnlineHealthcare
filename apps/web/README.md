# HealthPlatform Web Dashboards

Next.js app for role-based web dashboards. Task **38.1** delivers the **Doctor Dashboard**.

## Features (Doctor)

- Overview: upcoming appointments, recent consultations, pending prescriptions
- Patient list: name, last consultation, active prescriptions
- Analytics: revenue (total / by period / by consultation type) and patient metrics
- CSV export of analytics reports
- Doctor login with MFA challenge support

## Getting started

```bash
cd apps/web
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). Unauthenticated users are sent to `/login`; after sign-in, `/doctor` is the overview.

## Configuration

| Variable | Default | Description |
|----------|---------|-------------|
| `NEXT_PUBLIC_USE_DEMO_DATA` | `true` (when unset) | Use in-memory demo data; set to `false` to call HealthPlatform.API |
| `NEXT_PUBLIC_API_BASE_URL` | `http://localhost:5080` | API base URL when demo mode is off |

Copy `.env.example` to `.env.local` to customize.

## Live API

1. Run HealthPlatform.API (typically `http://localhost:5080`).
2. Set `NEXT_PUBLIC_USE_DEMO_DATA=false`.
3. Sign in with a doctor account (MFA required for doctor role in production flows).

Endpoints used:

- `POST /api/v1/auth/login`
- `POST /api/v1/auth/login/mfa`
- `GET /api/v1/doctor/dashboard`
- `GET /api/v1/doctor/dashboard/revenue`
- `GET /api/v1/doctor/dashboard/patients`
- `GET /api/v1/doctor/dashboard/analytics/export`
