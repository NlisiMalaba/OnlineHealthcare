/** Runtime configuration for Next.js dashboards. */
export const AppConfig = {
  /** When true, screens use in-memory demo data (no live API required). */
  useDemoData: process.env.NEXT_PUBLIC_USE_DEMO_DATA !== "false",

  apiBaseUrl:
    process.env.NEXT_PUBLIC_API_BASE_URL?.replace(/\/$/, "") ??
    "http://localhost:5080",

  deviceFingerprint: "nextjs-web-dashboard",

  /** Poll interval for pharmacy incoming-order refresh (ms). */
  pharmacyPollIntervalMs: 12_000,

  /** Default lab partner code used for demo and webhook uploads. */
  defaultLabPartnerCode:
    process.env.NEXT_PUBLIC_LAB_PARTNER_CODE?.trim() || "HARARE-LAB",
} as const;
