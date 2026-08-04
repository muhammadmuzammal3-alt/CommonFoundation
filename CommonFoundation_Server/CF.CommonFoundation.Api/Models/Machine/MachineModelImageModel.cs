
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The machine model image Model.
    /// </summary>
    public class MachineModelImageModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Machine model id.
        /// </summary>
        public int MachineModelId { get; set; }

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
    }
}
