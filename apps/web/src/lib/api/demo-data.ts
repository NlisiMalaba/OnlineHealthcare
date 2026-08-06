import type {
  DoctorDashboard,
  DoctorPatientAnalytics,
  DoctorRevenueAnalytics,
} from "@/lib/types/doctor-dashboard";
import { toDateInputValue } from "@/lib/format";

function daysAgo(n: number): Date {
  const d = new Date();
  d.setDate(d.getDate() - n);
  return d;
}

function hoursFromNow(h: number): Date {
  return new Date(Date.now() + h * 60 * 60 * 1000);
}

export function createDemoDashboard(): DoctorDashboard {
  const now = new Date();
  return {
    upcomingAppointments: [
      {
        appointmentId: "a-1001",
        patientId: "p-1",
        patientName: "Tendai Moyo",
        scheduledAtUtc: hoursFromNow(2).toISOString(),
        consultationType: "Video",
        status: "Confirmed",
      },
      {
        appointmentId: "a-1002",
        patientId: "p-2",
        patientName: "Chipo Ncube",
        scheduledAtUtc: hoursFromNow(5).toISOString(),
        consultationType: "InPerson",
        status: "Confirmed",
      },
      {
        appointmentId: "a-1003",
        patientId: "p-3",
        patientName: "Farai Dube",
        scheduledAtUtc: hoursFromNow(26).toISOString(),
        consultationType: "Audio",
        status: "Pending",
      },
    ],
    recentConsultations: [
      {
        appointmentId: "a-0901",
        patientId: "p-4",
        patientName: "Rudo Sibanda",
        completedAtUtc: daysAgo(1).toISOString(),
        consultationType: "Video",
      },
      {
        appointmentId: "a-0902",
        patientId: "p-1",
        patientName: "Tendai Moyo",
        completedAtUtc: daysAgo(3).toISOString(),
        consultationType: "InPerson",
      },
      {
        appointmentId: "a-0903",
        patientId: "p-5",
        patientName: "Tatenda Chirwa",
        completedAtUtc: daysAgo(5).toISOString(),
        consultationType: "Video",
      },
    ],
    pendingPrescriptions: [
      {
        prescriptionId: "rx-501",
        patientId: "p-4",
        patientName: "Rudo Sibanda",
        medicationName: "Amoxicillin",
        dosage: "500 mg",
        frequency: "3 times daily",
        issuedAtUtc: daysAgo(0).toISOString(),
        expiresAtUtc: daysAgo(-30).toISOString(),
      },
      {
        prescriptionId: "rx-502",
        patientId: "p-2",
        patientName: "Chipo Ncube",
        medicationName: "Metformin",
        dosage: "850 mg",
        frequency: "Twice daily",
        issuedAtUtc: daysAgo(1).toISOString(),
        expiresAtUtc: daysAgo(-29).toISOString(),
      },
    ],
    patients: [
      {
        patientId: "p-1",
        patientName: "Tendai Moyo",
        lastConsultationAtUtc: daysAgo(3).toISOString(),
        activePrescriptions: [
          {
            prescriptionId: "rx-401",
            medicationName: "Lisinopril",
            expiresAtUtc: daysAgo(-20).toISOString(),
          },
        ],
      },
      {
        patientId: "p-2",
        patientName: "Chipo Ncube",
        lastConsultationAtUtc: daysAgo(8).toISOString(),
        activePrescriptions: [
          {
            prescriptionId: "rx-502",
            medicationName: "Metformin",
            expiresAtUtc: daysAgo(-29).toISOString(),
          },
          {
            prescriptionId: "rx-403",
            medicationName: "Atorvastatin",
            expiresAtUtc: daysAgo(-15).toISOString(),
          },
        ],
      },
      {
        patientId: "p-3",
        patientName: "Farai Dube",
        lastConsultationAtUtc: null,
        activePrescriptions: [],
      },
      {
        patientId: "p-4",
        patientName: "Rudo Sibanda",
        lastConsultationAtUtc: daysAgo(1).toISOString(),
        activePrescriptions: [
          {
            prescriptionId: "rx-501",
            medicationName: "Amoxicillin",
            expiresAtUtc: daysAgo(-30).toISOString(),
          },
        ],
      },
      {
        patientId: "p-5",
        patientName: "Tatenda Chirwa",
        lastConsultationAtUtc: daysAgo(5).toISOString(),
        activePrescriptions: [],
      },
    ],
    generatedAtUtc: now.toISOString(),
    freshUntilUtc: new Date(now.getTime() + 5 * 60 * 1000).toISOString(),
  };
}

export function createDemoRevenueAnalytics(
  from: string,
  to: string,
): DoctorRevenueAnalytics {
  const periods: DoctorRevenueAnalytics["earningsByPeriod"] = [];
  const start = new Date(from);
  for (let i = 0; i < 7; i++) {
    const d = new Date(start);
    d.setDate(start.getDate() + i * 4);
    if (d > new Date(to)) break;
    periods.push({
      periodDate: toDateInputValue(d),
      currency: "USD",
      totalAmountMinorUnits: 4500 + i * 1200,
      completedPaymentCount: 2 + (i % 3),
    });
  }

  return {
    from,
    to,
    totalEarnings: [
      {
        currency: "USD",
        totalAmountMinorUnits: periods.reduce(
          (sum, p) => sum + p.totalAmountMinorUnits,
          0,
        ),
        completedPaymentCount: periods.reduce(
          (sum, p) => sum + p.completedPaymentCount,
          0,
        ),
      },
    ],
    earningsByPeriod: periods,
    earningsByConsultationType: [
      {
        consultationType: "Video",
        currency: "USD",
        totalAmountMinorUnits: 18200,
        completedPaymentCount: 14,
      },
      {
        consultationType: "InPerson",
        currency: "USD",
        totalAmountMinorUnits: 9800,
        completedPaymentCount: 7,
      },
      {
        consultationType: "Audio",
        currency: "USD",
        totalAmountMinorUnits: 3600,
        completedPaymentCount: 4,
      },
    ],
  };
}

export function createDemoPatientAnalytics(
  from: string,
  to: string,
): DoctorPatientAnalytics {
  const newPatients: DoctorPatientAnalytics["newPatientsByPeriod"] = [];
  const frequency: DoctorPatientAnalytics["consultationFrequency"] = [];
  const start = new Date(from);
  for (let i = 0; i < 6; i++) {
    const d = new Date(start);
    d.setDate(start.getDate() + i * 5);
    if (d > new Date(to)) break;
    const date = toDateInputValue(d);
    newPatients.push({ periodDate: date, newPatientCount: 1 + (i % 3) });
    frequency.push({ periodDate: date, consultationCount: 3 + i });
  }

  return {
    from,
    to,
    totalActivePatients: 48,
    newPatientsByPeriod: newPatients,
    consultationFrequency: frequency,
  };
}

export function createDemoCsv(
  reportType: string,
  from: string,
  to: string,
): Blob {
  const header = "periodDate,value,reportType,from,to\n";
  const rows = [
    `2026-07-01,1200,${reportType},${from},${to}`,
    `2026-07-08,1500,${reportType},${from},${to}`,
    `2026-07-15,980,${reportType},${from},${to}`,
  ].join("\n");
  return new Blob([header + rows + "\n"], { type: "text/csv" });
}
