using System;
using System.Globalization;

namespace CF.TransactionServer.Api.Helpers
{
    /// <summary>
    /// The date time helper.
    /// </summary>
    public static class ModelHelper
    {
        /// <summary>
        /// Converts the date to string.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>A string.</returns>
        public static string ConvertToDateString(string date)
        {
            if (DateTime.TryParseExact(date, "yyyyMMdd", null, DateTimeStyles.None, out DateTime dateRslt))
                return dateRslt.ToString("dd/MM/yyyy");

            return string.Empty;
        }

        /// <summary>
        /// Converts the time to string.
        /// </summary>
        /// <param name="time">The time.</param>
        /// <returns>A string.</returns>
        public static string ConvertToTimeString(string time)
        {
            if (DateTime.TryParseExact(time, "HHmmss", null, DateTimeStyles.None, out DateTime timeRslt))
                return timeRslt.ToString("HH:mm:ss");

            return string.Empty;
        }

        /// <summary>
        /// Converts the date and time to date time string.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <param name="time">The time.</param>
        /// <returns>A string.</returns>
        public static string ConvertToDateTimeString(string date, string time)
        {
            var dateTimeString = ConvertToDateString(date);

            if (string.IsNullOrWhiteSpace(dateTimeString))
                dateTimeString = ConvertToTimeString(time);
            else
                dateTimeString += string.Format(" {0}", ConvertToTimeString(time));

            return dateTimeString;
        }

        /// <summary>
        /// Converts the to amount format.
        /// </summary>
        /// <param name="amount">The amount.</param>
        /// <returns>A string.</returns>
        public static string ConvertToAmountFormat(decimal? amount)
        {
            return amount != null ? amount.Value.ToString("N", CultureInfo.InvariantCulture) : "-";
        }

        /// <summary>
        /// Gets the msg status string.
        /// </summary>
        /// <param name="msgStatus">The msg status.</param>
        /// <returns>A string.</returns>
        public static string GetMsgStatusString(byte? msgStatus)
        {
            return msgStatus switch
            {
                1 => "OPEN",
                6 => "Suspect",
                7 => "Manually Closed",
                9 => "Close OK",
                _ => string.Empty,
            };
        }

        /// <summary>
        /// Converts an amount to currency format
        /// </summary>
        /// <param name="amount">The amount</param>
        /// <returns>String converted in currency format</returns>
        public static string ToCurrencyFormat(decimal amount)
        {
            return amount.ToString("C", CultureInfo.CreateSpecificCulture("es-ES"));
        }

        /// <summary>
        /// Gets the payment method string.
        /// </summary>
        /// <param name="paymentMethod">The payment method 0 = Cash, 1 = Card.</param>
        /// <returns>A string.</returns>
        public static string GetPaymentMethod(int? paymentMethod)
        {
            return paymentMethod switch
            {
                0 => "Cash",
                1 => "Card",
                _ => "Unknown",
            };
        }
    }
}
