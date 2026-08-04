using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestPlugin.PickUP
{
    /// <summary>
    /// Request για λήψη πληροφοριών παραγγελίας (από  Business App σε Store Manager)
    /// </summary>
    public class OrderStatusRequestModel
    {
        /// <summary>
        /// Original Order Id.(κωδικός παραγγελίας)
        /// Πρέπει να υπάρχει αν δεν υπάρχει ο Εναλλακτικός Κωδικός Pickup
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// Εναλλακτικός Κωδικός Pickup (scanned).
        /// Πρέπει να υπάρχει αν δεν υπάρχει ο κωδικός παραγγελίας
        /// </summary>
        public string PickupCode { get; set; }

        /// <summary>
        /// QrCodeScan = 1, ManualΕntry = 2
        /// </summary>
        public int OrderIdentification { get; set; }
    }



    
}
