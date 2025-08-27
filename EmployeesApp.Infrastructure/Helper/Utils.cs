using System.Globalization;

namespace EmployeesApp.Infrastructure.Helper
{
    public static class Utils
    {
        private static readonly string[] SupportedDateFormats =
        {
        "yyyy-MM-dd", "MM/dd/yyyy", "dd.MM.yyyy", "yyyy/MM/dd",
        "dd/MM/yyyy", "dd-MM-yyyy", "M/d/yyyy", "d-M-yyyy",
        "d/M/yyyy", "yyyy.MM.dd", "yyyyMMdd", "ddMMyyyy",
        "MMM dd yyyy", "MMMM dd yyyy"
    };

        public static DateTime ParseDate(string dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr))
                throw new ArgumentException("Date string cannot be null or empty.", nameof(dateStr));

            if (DateTime.TryParseExact(
                    dateStr.Trim(),
                    SupportedDateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var result))
            {
                return result;
            }

            if (DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
            {
                return result;
            }

            throw new FormatException($"Unable to parse date: {dateStr}");
        }
    }
}
