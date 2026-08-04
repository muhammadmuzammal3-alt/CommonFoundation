
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The machine image Model.
    /// </summary>
    public class MachineImageModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Machine id.
        /// </summary>
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the file path.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the file url.
        /// </summary>
        [MaxLength(500)]
        public string? Url { get; set; }

        /// <summary>
        /// Gets or sets the machine model image id.
        /// </summary>
        public int MachineModelImageId { get; set; }
    }
}
