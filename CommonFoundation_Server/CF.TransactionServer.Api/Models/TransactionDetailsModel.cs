using CF.TransactionServer.Api.Helpers;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// The transaction details model.
    /// </summary>
    public class TransactionDetailsModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionDetailsModel"/> class.
        /// </summary>
        /// <param name="branch">The branch.</param>
        /// <param name="apsNumber">The aps number.</param>
        /// <param name="terminalName">The terminal name.</param>
        /// <param name="date">The date.</param>
        /// <param name="time">The time.</param>
        /// <param name="product">The product.</param>
        /// <param name="amount">The amount.</param>
        /// <param name="phoneNumber">The phone number.</param>
        /// <param name="accountNumber">The account number.</param>
        /// <param name="serialNumber">The serial number.</param>
        /// <param name="filler2">The filler2.</param>
        /// <param name="msgStatus">The msg status.</param>
        /// <param name="paymentMethod">The payment method 0 = Cash, 1 = Card.</param>
        public TransactionDetailsModel(string branch, 
                                        string apsNumber, 
                                        string terminalName, 
                                        string date, 
                                        string time,
                                        string product, 
                                        decimal? amount, 
                                        string phoneNumber, 
                                        string accountNumber, 
                                        decimal serialNumber, 
                                        int? filler2,
                                        byte? msgStatus,
                                        int? paymentMethod)
        {
            Branch = branch;
            ApsNumber = apsNumber;
            TerminalName = terminalName;
            DateAndTime = ModelHelper.ConvertToDateTimeString(date, time);
            Product = product;
            Amount = ModelHelper.ConvertToAmountFormat(amount);
            PhoneNumber = phoneNumber;
            AccountNumber = accountNumber;
            SerialNumber = serialNumber;
            Filler2 = filler2;
            MsgStatusId = msgStatus;
            Date = ModelHelper.ConvertToDateString(date);
            Time = ModelHelper.ConvertToTimeString(time);
            MsgStatus = ModelHelper.GetMsgStatusString(msgStatus);
            PaymentMethod = ModelHelper.GetPaymentMethod(paymentMethod);
        }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public decimal Id 
        {
            get 
            {
                return SerialNumber;
            }
        }

        /// <summary>
        /// Gets or sets the date.
        /// </summary>
        public string Date { get; }

        /// <summary>
        /// Gets or sets the time.
        /// </summary>
        public string Time { get; }

        /// <summary>
        /// Gets or sets the branch.
        /// </summary>
        public string Branch { get; } 

        /// <summary>
        /// Gets or sets the aps number.
        /// </summary>
        public string ApsNumber { get; }

        /// <summary>
        /// Gets or sets the account number.
        /// </summary>
        public string AccountNumber { get; }

        /// <summary>
        /// Gets or sets the phone number.
        /// </summary>
        public string PhoneNumber { get; }

        /// <summary>
        /// Gets or sets the amount.
        /// </summary>
        public string Amount { get; }

        /// <summary>
        /// Gets or sets the serial number.
        /// </summary>
        public decimal SerialNumber { get; }

        /// <summary>
        /// Gets or sets the filler2.
        /// </summary>
        public int? Filler2 { get; }

        /// <summary>
        /// Gets or sets the terminal name.
        /// </summary>
        public string TerminalName { get; }

        /// <summary>
        /// Gets or sets the product.
        /// </summary>
        public string Product { get; }

        /// <summary>
        /// Gets or sets the msg status.
        /// </summary>
        public string MsgStatus { get; }

        /// <summary>
        /// Gets or sets the date and time.
        /// </summary>
        public string DateAndTime { get; }

        /// <summary>
        /// Gets the msg status.
        /// </summary>
        internal byte? MsgStatusId { get; }

        /// <summary>
        /// Gets or sets the payment method
        /// </summary>
        public string PaymentMethod { get; }
    }
}
