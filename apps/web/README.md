# HealthPlatform Web Dashboards

Next.js app for role-based web dashboards.

- **38.1** Doctor Dashboard
- **38.2** Pharmacy Dashboard

## Features

### Doctor (`/doctor`)

- Overview: upcoming appointments, recent consultations, pending prescriptions
- Patient list: name, last consultation, active prescriptions
- Analytics: revenue and patient metrics with CSV export

### Pharmacy (`/pharmacy`)

- Overview: incoming orders, status counts, inventory snapshot, today’s summary
- Orders: confirm / reject / dispatch / complete fulfillment (status workflow)
- Inventory: add stock, update quantity, mark out of stock
- Daily summary report by date
- Near–real-time refresh (polling; demo mode can inject new orders)

## Getting started

```bash
cd apps/web
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000). Sign in at `/login` and choose **Doctor** or **Pharmacy**.

## Configuration

| Variable | Default | Description |
|----------|---------|-------------|
| `NEXT_PUBLIC_USE_DEMO_DATA` | `true` (when unset) | Use in-memory demo data; set to `false` to call HealthPlatform.API |
| `NEXT_PUBLIC_API_BASE_URL` | `http://localhost:5080` | API base URL when demo mode is off |

## Live API endpoints (pharmacy)

- `GET /api/v1/pharmacy/dashboard`
- `GET /api/v1/pharmacy/dashboard/daily-summary`
- `POST /api/v1/pharmacy/orders/{id}/confirm|reject|mark-dispatched|complete-fulfillment`
- `POST /api/v1/pharmacy/inventory`
- `PUT /api/v1/pharmacy/inventory/{id}/quantity`
- `POST /api/v1/pharmacy/inventory/{id}/mark-out-of-stock`

SignalR hub for live order push: `/hubs/pharmacy` (`orderReceived`). The UI currently polls; hub wiring can be added when pharmacy id is available from auth claims.
