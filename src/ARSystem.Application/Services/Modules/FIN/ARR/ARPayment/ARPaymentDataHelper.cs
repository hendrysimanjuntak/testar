using System;
using System.Globalization;

namespace ARSystem.Application.Services.Modules.FIN.ARR.ARPayment
{
    public static class ARPaymentStringHelper
    {
        public static string CleanString(string input)
        {
            return input?.Trim().Replace("\u00A0", "") ?? "";
        }
    }

    public static class ARPaymentDataParser
    {
        public static decimal ParseDecimal(object value)
        {
            if (value == null) return 0;

            var str = value.ToString()?.Replace("\u00A0", "").Trim();
            if (string.IsNullOrEmpty(str)) return 0;

            if (str.Contains(",") && str.Contains("."))
            {
                str = str.Replace(",", "");
            }
            else if (str.Contains(","))
            {
                str = str.Replace(",", ".");
            }

            return decimal.TryParse(
                str,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out var result) ? result : 0;
        }

        public static int ParseInt(object value)
        {
            return int.TryParse(value?.ToString(), out var result) ? result : 0;
        }

        public static DateTime ParseDate(object value)
        {
            if (value == null) return DateTime.MinValue;

            var str = value.ToString()?.Trim();
            if (string.IsNullOrEmpty(str)) return DateTime.MinValue;

            return DateTime.TryParseExact(
                str,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var result) ? result : DateTime.MinValue;
        }

        public static string FormatPaidDate(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            if (value is DateTime dt)
                return dt.ToString("yyyy-MM-dd");

            var str = value.ToString()?.Trim();
            if (string.IsNullOrEmpty(str))
                return "";

            // sudah yyyy-MM-dd
            if (DateTime.TryParseExact(
                    str,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
            {
                return date.ToString("yyyy-MM-dd");
            }

            // fallback Excel format
            if (DateTime.TryParse(str, out var fallback))
            {
                return fallback.ToString("yyyy-MM-dd");
            }

            return "";
        }
    }
}
