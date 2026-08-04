using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models
{
    public class MachineAddBulkSNModel: MachineModel
    {
        /// <summary>
        /// get and set list of serial numbers
        /// </summary>
        [Required]
        [MaxLength(50)]
        public List<string> SerialNumberList { get; set; }

        /// <summary>
        /// Ignoring the required serial number
        /// </summary>
        public new string SerialNumber { get; set; }

    }
}
