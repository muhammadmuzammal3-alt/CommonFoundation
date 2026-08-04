
namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The machine image entity.
    /// </summary>
    public class MachineImageEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the machine model image id.
        /// </summary>
        public int MachineModelImageId { get; set; }

        /// <summary>
        /// Gets or sets the Machine id.
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the Machine.
        /// </summary>
        public MachineEntity Machine { get; set; }

        /// <summary>
        /// Gets or sets the machine model image.
        /// </summary>
        public MachineModelImageEntity MachineModelImage { get; set; }
    }
}
