# HealthPlatform Web Dashboards

Next.js app for role-based web dashboards.

- **38.1** Doctor Dashboard
- **38.2** Pharmacy Dashboard
- **38.3** Admin Panel
- **38.4** Lab Partner Dashboard

## Features

### Doctor (`/doctor`)

- Overview, patients, revenue/patient analytics, CSV export

### Pharmacy (`/pharmacy`)

- Incoming orders (polled), order workflow, inventory, daily summary

### Admin (`/admin`)

- Platform metrics, user management, license verification, disputes, configuration, analytics export

### Lab Partner (`/lab`)

- Order queue (demo-backed; live API has no partner queue list yet)
- Lab result upload → `POST /api/v1/labs/webhooks/results/{labPartnerCode}`
- Radiology report + imaging upload → `POST /api/v1/labs/webhooks/radiology/{labPartnerCode}`

## Getting started

```bash
cd apps/web
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). Sign in at `/login` and choose a role (**Lab**, Admin, Pharmacy, or Doctor).

## Configuration

| Variable | Default | Description |
|----------|---------|-------------|
| `NEXT_PUBLIC_USE_DEMO_DATA` | `true` (when unset) | In-memory demo data; set `false` for live API |
| `NEXT_PUBLIC_API_BASE_URL` | `http://localhost:5080` | API base URL when demo mode is off |
| `NEXT_PUBLIC_LAB_PARTNER_CODE` | `HARARE-LAB` | Default lab partner code for webhook uploads |
