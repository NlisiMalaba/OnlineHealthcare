using System.Globalization;
using System.Text;

namespace HealthPlatform.Application.DoctorDashboard;

public static class DoctorAnalyticsCsvSerializer
{
    public static byte[] SerializeRevenueByPeriod(IEnumerable<DoctorPeriodEarningsDto> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("period_date,currency,completed_payment_count,total_amount_minor_units");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.PeriodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            builder.Append(',');
            builder.Append(Escape(row.Currency));
            builder.Append(',');
            builder.Append(row.CompletedPaymentCount.ToString(CultureInfo.InvariantCulture));
            builder.Append(',');
            builder.Append(row.TotalAmountMinorUnits.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] SerializeRevenueByConsultationType(
        IEnumerable<DoctorConsultationTypeEarningsDto> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("consultation_type,currency,completed_payment_count,total_amount_minor_units");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.ConsultationType));
            builder.Append(',');
            builder.Append(Escape(row.Currency));
            builder.Append(',');
            builder.Append(row.CompletedPaymentCount.ToString(CultureInfo.InvariantCulture));
            builder.Append(',');
            builder.Append(row.TotalAmountMinorUnits.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] SerializeNewPatients(IEnumerable<DoctorNewPatientsByPeriodDto> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("period_date,new_patient_count");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.PeriodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            builder.Append(',');
            builder.Append(row.NewPatientCount.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] SerializeConsultationFrequency(IEnumerable<DoctorConsultationFrequencyDto> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("period_date,consultation_count");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.PeriodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            builder.Append(',');
            builder.Append(row.ConsultationCount.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    private static byte[] ToUtf8Bytes(StringBuilder builder)
    {
        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(builder.ToString());
        var result = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, result, preamble.Length, body.Length);
        return result;
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";
        }

        return value;
    }
}
