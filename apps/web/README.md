# HealthPlatform Web Dashboards

Next.js app for role-based web dashboards.

- **38.1** Doctor Dashboard
- **38.2** Pharmacy Dashboard
- **38.3** Admin Panel

## Features

### Doctor (`/doctor`)

- Overview, patients, revenue/patient analytics, CSV export

### Pharmacy (`/pharmacy`)

- Incoming orders (polled), order workflow, inventory, daily summary

### Admin (`/admin`)

- Platform metrics (patients, doctors, pharmacies, lab partners, DAU, transaction volumes)
- User management: approve / suspend / deactivate doctor, pharmacy, lab-partner accounts
- License verification queue: approve or reject with reason
- Dispute management: notes + close
- Platform configuration: credit, instalments, cancellation, prohibited terms
- Exportable analytics CSV (consultation volumes, revenue, user growth, geography)

## Getting started

```bash
cd apps/web
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). Sign in at `/login` and choose **Admin**, **Pharmacy**, or **Doctor**.

## Configuration

| Variable | Default | Description |
|----------|---------|-------------|
| `NEXT_PUBLIC_USE_DEMO_DATA` | `true` (when unset) | In-memory demo data; set `false` for live API |
| `NEXT_PUBLIC_API_BASE_URL` | `http://localhost:5080` | API base URL when demo mode is off |

## Admin API endpoints

- `GET /api/v1/admin/dashboard`
- `GET|POST /api/v1/admin/accounts/...`
- `GET|POST /api/v1/admin/license-verifications/...`
- `GET|POST /api/v1/admin/disputes/...`
- `GET|PUT /api/v1/admin/platform-configuration`
- `GET /api/v1/admin/analytics/export`
