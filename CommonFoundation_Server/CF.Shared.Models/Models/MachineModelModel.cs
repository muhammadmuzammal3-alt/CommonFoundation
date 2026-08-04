
using CF.Shared.Models.Models.Base;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{

    /// <summary>
    /// The organization type model.
    /// </summary>
    public class MachineModelModel : IdCodeNameModelBase
    {
        /// <summary>
        /// Gets or sets the machine family id.
        /// </summary>
        [Required]
        public int? MachineFamilyId { get; set; }

        /// <summary>
        /// Gets or sets the machine family.
        /// </summary>
        public MachineFamilyModel MachineFamily { get; set; }

        /// <summary>
        /// Gets or sets the machine model peripheral ids.
        /// </summary>
        public List<int> MachineModelPeripheralIds { get; set; }

        /// <summary>
        /// Gets or sets the machine model peripherals model.
        /// </summary>
        public ICollection<PeripheralModel> MachineModelPeripherals { get; set; }
    }
}
