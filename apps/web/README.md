# HealthPlatform Web Dashboards

Next.js app for role-based web dashboards.

- **38.1** Doctor Dashboard
- **38.3** Admin Panel

## Features

### Doctor (`/doctor`)

- Overview, patients, revenue/patient analytics, CSV export

### Admin (`/admin`)

- Platform metrics, user management, license verification, configuration, analytics export

## Getting started

```bash
cd apps/web
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). Sign in at `/login` and choose a role (**Doctor** or **Admin**).

## Configuration

| Variable | Default | Description |
|----------|---------|-------------|
| `NEXT_PUBLIC_USE_DEMO_DATA` | `true` (when unset) | In-memory demo data; set `false` for live API |
| `NEXT_PUBLIC_API_BASE_URL` | `http://localhost:5080` | API base URL when demo mode is off |
