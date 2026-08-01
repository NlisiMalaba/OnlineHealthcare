using System.Globalization;
using System.Text;

namespace HealthPlatform.Application.Admin.Analytics;

public static class AdminAnalyticsCsvSerializer
{
    public static byte[] SerializeConsultationVolumes(IEnumerable<ConsultationVolumeRow> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("period_date,status,consultation_type,appointment_type,appointment_count");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.PeriodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            builder.Append(',');
            builder.Append(Escape(row.Status));
            builder.Append(',');
            builder.Append(Escape(row.ConsultationType));
            builder.Append(',');
            builder.Append(Escape(row.AppointmentType));
            builder.Append(',');
            builder.Append(row.AppointmentCount.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] SerializeRevenue(IEnumerable<RevenueRow> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("period_date,currency,completed_transaction_count,total_amount_minor_units");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.PeriodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            builder.Append(',');
            builder.Append(Escape(row.Currency));
            builder.Append(',');
            builder.Append(row.CompletedTransactionCount.ToString(CultureInfo.InvariantCulture));
            builder.Append(',');
            builder.Append(row.TotalAmountMinorUnits.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] SerializeUserGrowth(IEnumerable<UserGrowthRow> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine("period_date,entity_type,registrations_count");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.PeriodDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
            builder.Append(',');
            builder.Append(Escape(row.EntityType));
            builder.Append(',');
            builder.Append(row.RegistrationsCount.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    public static byte[] SerializeGeographicDistribution(IEnumerable<GeographicDistributionRow> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine(
            "entity_type,entity_id,name,address,latitude,longitude,completed_consultations_in_range");
        foreach (var row in rows)
        {
            builder.Append(Escape(row.EntityType));
            builder.Append(',');
            builder.Append(Escape(row.EntityId.ToString()));
            builder.Append(',');
            builder.Append(Escape(row.Name));
            builder.Append(',');
            builder.Append(Escape(row.Address));
            builder.Append(',');
            builder.Append(row.Latitude?.ToString("F6", CultureInfo.InvariantCulture) ?? string.Empty);
            builder.Append(',');
            builder.Append(row.Longitude?.ToString("F6", CultureInfo.InvariantCulture) ?? string.Empty);
            builder.Append(',');
            builder.Append(row.CompletedConsultationsInRange.ToString(CultureInfo.InvariantCulture));
            builder.AppendLine();
        }

        return ToUtf8Bytes(builder);
    }

    private static byte[] ToUtf8Bytes(StringBuilder builder)
    {
        // UTF-8 BOM helps Excel recognize encoding.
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
