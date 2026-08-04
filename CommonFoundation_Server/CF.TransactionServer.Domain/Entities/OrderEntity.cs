using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TransactionServer.Domain.Entities
{
    /// <summary>
    /// The Order Entity
    /// </summary>
    public class OrderEntity
    {
        /// <summary>
        /// The Guid Id
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// CRM's order Id
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// Short order code
        /// </summary>
        public string PickupCode { get; set; }

        /// <summary>
        /// CRM's Order availability [Unknown = 0,NotReady= 1, Ready = 2, Delivered = 3 ]
        /// </summary>
        public int Availability { get; set; }

        /// <summary>
        /// Order Identification Type [QrCodeScan = 1 , ManualΕntry = 2]
        /// </summary>
        public int OrderIdentification { get; set; }

        /// <summary>
        /// Amount (returned by CRM) must be paid to kiosk (cash or card)
        /// </summary>
        public decimal OriginalCollectableAmount { get; set; }

        /// <summary>
        /// Amount must be paid to kiosk (cash or card).
        /// CollectableAmount = OriginalCollectableAmount (of the same record) - CashBalance (of previous record with the same OrderId)
        /// </summary>
        public decimal CollectableAmount { get; set; }

        /// <summary>
        /// Order's Total Net Amount  (given by CRM)
        /// </summary>
        public decimal NetAmount { get; set; }

        /// <summary>
        /// Order's Total VAT Amount (given by CRM)
        /// </summary>
        public decimal VatAmount { get; set; }

        /// <summary>
        /// Customer Name
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// Customer mobile
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// Order Type (Retail=1, Wholesale=2)
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        /// true if pin is requested
        /// </summary>
        public bool PinRequested { get; set; }

        /// <summary>
        /// Order Status [InProcess=1,CanceledByUser=2, CanceledByTimeout=3, WaitforDelivery=4, Completed =5, Refused=6 ]
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// true if the help button has pressed at least once
        /// </summary>
        public bool HlpButPressed { get; set; }

        /// <summary>
        /// Total Cashed-in Amount. Sum of (SMCashins.Denomination * SMCashins.Items)
        /// </summary>
        public decimal CashInAmount { get; set; }

        /// <summary>
        /// Total Amount payed by card. 
        /// </summary>
        public decimal CardInAmount { get; set; }

        /// <summary>
        /// Total Amount Cashed-out (Actual). Sum of (SMCashouts.Denomination * SMCashouts.Items)
        /// </summary>
        public decimal CashOutAmount { get; set; }

        /// <summary>
        /// Total Amount not returned to customer (analysed by Imbalances)
        /// </summary>
        public decimal CashBalance { get; set; }

        /// <summary>
        /// true if customer finally payed the CashBalance by cashier
        /// </summary>
        public bool CashBalanceIsPayed { get; set; }

        /// <summary>
        /// ServicePoint Code (see CF.ServicePoint)
        /// </summary>
        public string ServicePointCode { get; set; }

        /// <summary>
        /// LocationCode (see CF.ServicePoint)
        /// </summary>
        public string LocationCode { get; set; }

        /// <summary>
        /// Uploaded Time
        /// </summary>
        public DateTime? UploadTime { get; set; }

        /// <summary>
        /// user (first and last name) who closed the order
        /// </summary>
        public string DeliveredByUser { get; set; }

        /// <summary>
        /// Create Time
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        [MaxLength(100)]
        public string CreateUser { get; set; }

        /// <summary>
        /// Update Time
        /// </summary>
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// Update User
        /// </summary>
        [MaxLength(100)]
        public string UpdateUser { get; set; }

        /// <summary>
        /// Concurrency index
        /// </summary>
        public long Concurrent { get; set; }

        /// <summary>
        /// Uploaded Status
        /// </summary>
        public int? UploadStatus { get; set; }

        /// <summary>
        /// OrderPaymentType
        /// </summary>
        public virtual ICollection<OrderPaymentTypeEntity> OrderPaymentType { get; set; }

        /// <summary>
        /// CashOut
        /// </summary>
        public virtual ICollection<CashOutEntity> CashOut { get; set; }


    }
}
