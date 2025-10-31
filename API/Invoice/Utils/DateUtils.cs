using System.Globalization;

namespace Invoice.Utils
{
    public static class DateUtils
    {
        public static bool ParseTransactionDateCsv(string transactionDate, out DateTime txnDate)
        {
            string format = "dd/MM/yyyy HH:mm:ss";

            return DateTime.TryParseExact(transactionDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out txnDate);
        }

        public static bool ParseTransactionDateXml(string transactionDate, out DateTime txnDate)
        {
            string format = "yyyy-MM-ddTHH:mm:ss";

            return DateTime.TryParseExact(transactionDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out txnDate);
        }
    }
}
