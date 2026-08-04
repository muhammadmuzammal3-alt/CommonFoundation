
using System.Collections.Generic;

namespace CF.Shared.Models
{
    /// <summary>
    /// The machine Model.
    /// </summary>
    public class MachineModel : MachineModelBase
    {
        /// <summary>
        /// Gets or sets the machine configuration id.
        /// </summary>
        public int? ConfigId { get; set; }

        /// <summary>
        /// Gets or sets the list of image paths.
        /// </summary>
        public string[] ImagePaths { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration.
        /// </summary>
        public MachineConfigurationModel Config { get; set; }

        /// <summary>
        /// Gets or sets the peripherals.
        /// </summary>
        public ICollection<PeripheralModel> Peripherals { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration images.
        /// </summary>
        public ICollection<MachineImageModel> Images { get; set; }
    }
}
