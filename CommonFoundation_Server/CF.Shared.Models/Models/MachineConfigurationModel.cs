
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{

    /// <summary>
    /// The machine configuration model.
    /// </summary>
    public class MachineConfigurationModel : IdCodeNameModelBase
    {
        /// <summary>
        /// Gets or sets the machine model id.
        /// </summary>
        [Required]
        public int MachineModelId { get; set; }

        /// <summary>
        /// Gets or sets the list of image paths.
        /// </summary>
        public string[] ImagePaths { get; set; }

        /// <summary>
        /// Gets or sets the peripheral ids.
        /// </summary>
        public int[] PeripheralIds { get; set; }

        /// <summary>
        /// Gets or sets the machine model.
        /// </summary>
        public MachineModelModel MachineModel { get; set; }

        /// <summary>
        /// Gets or sets the peripherals.
        /// </summary>
        public ICollection<PeripheralModel> Peripherals { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration images.
        /// </summary>
        public ICollection<MachineConfigurationImageModel> Images { get; set; }
    }
}
