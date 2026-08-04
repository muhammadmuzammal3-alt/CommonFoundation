using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// Response για λήψη πληροφοριών παραγγελίας (από Store Manager σε Business App)
    /// </summary>
    public class OrderStatusResponseModel
    {
        /// <summary>
        /// DB Order Id
        /// </summary>
        /// 
        [Required]
        public Guid Id { get; set; }

        /// <summary>
        /// Availability [Unknown = 0,NotAvailable = 1,Available = 2,  Delivered = 3]
        /// </summary>
        /// 
        [Required]
        public int Availability { get; set; }

        /// <summary>
        /// Original Order Id (κωδικός παραγγελίας SRS)
        /// </summary>
        /// 
        [Required]
        public string OrderId { get; set; }

        /// <summary>
        /// Προς Είσπραξη Ποσό
        /// </summary>
        /// 
        [Required]
        public decimal CollectableAmount { get; set; }

        /// <summary>
        /// Συνολικό Καθαρό Ποσό Παραγγελίας
        /// </summary>
        /// 
        [Required]
        public decimal NetAmount { get; set; }

        /// <summary>
        /// Ποσό ΦΠΑ
        /// </summary>
        /// 
        [Required]
        public decimal VatAmount { get; set; }

        /// <summary>
        /// Ονομα Πελάτη
        /// </summary>
        /// 
        [Required]
        public string CustomerName { get; set; }

        /// <summary>
        /// Κινητό Τηλέφωνο
        /// </summary>
        /// 
        [Required]
        public string Mobile { get; set; }

        /// <summary>
        /// Τύπος Παραγγελίας (Λιανική=1, Χονδρική=2)
        /// retail=1 , wholesale=2
        /// </summary>
        /// 
        [Required]
        public int OrderType { get; set; }

        /// <summary>
        /// Pin επιβεβαίωσης μέσω κινητού.
        /// </summary>
        /// 
        [Required]
        public string Pin { get; set; }

    }


}
