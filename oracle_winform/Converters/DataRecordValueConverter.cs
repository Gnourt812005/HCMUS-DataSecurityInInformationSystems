using System.Data;

namespace oracle_winform.Converters
{
    public static class DataRecordValueConverter
    {
        public static int GetOrdinalIgnoreCase(this IDataRecord record, string columnName)
        {
            for (int i = 0; i < record.FieldCount; i++)
            {
                if (string.Equals(record.GetName(i), columnName, StringComparison.OrdinalIgnoreCase))
                    return i;
            }

            throw new IndexOutOfRangeException($"Column '{columnName}' not found.");
        }

        public static int GetInt32Value(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? 0 : Convert.ToInt32(record.GetValue(idx));
        }

        public static int? GetNullableInt32Value(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? null : Convert.ToInt32(record.GetValue(idx));
        }

        public static DateTime GetDateTimeValue(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? DateTime.MinValue : Convert.ToDateTime(record.GetValue(idx));
        }

        public static string GetStringValue(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? string.Empty : record.GetValue(idx).ToString() ?? string.Empty;
        }

        public static string? GetNullableStringValue(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? null : record.GetValue(idx).ToString();
        }

        public static long? GetNullableInt64Value(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? null : Convert.ToInt64(record.GetValue(idx));
        }

        public static DateTime? GetNullableDateTimeValue(this IDataRecord record, string columnName)
        {
            var idx = record.GetOrdinalIgnoreCase(columnName);
            return record.IsDBNull(idx) ? null : Convert.ToDateTime(record.GetValue(idx));
        }
    }
}
