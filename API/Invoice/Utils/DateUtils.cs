using System.Globalization;

namespace Invoice.Utils
{
    public static class DateUtils
    {
        public static bool ParseTransactionDateCsv(string transactionDate, out DateTime txnDate)
        {
            string format = "yyyy/MM/dd hh:mm:ss";

            return DateTime.TryParseExact(transactionDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out txnDate);
        }

        public static bool ParseTransactionDateXml(string transactionDate, out DateTime txnDate)
        {
            string format = "yyyy/MM/ddThh:mm:ss";

            return DateTime.TryParseExact(transactionDate, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out txnDate);
        }
    }
}
