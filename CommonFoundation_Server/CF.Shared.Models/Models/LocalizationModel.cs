using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models.Models
{
    public class LocalizationModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Get or set IsConfigurationalData.
        /// </summary>
        public bool IsConfigurationalData { get; set; }

        /// <summary>
        /// Get or set English.
        /// </summary>
        [StringLength(1000)]
        public string? English { get; set; }

        /// <summary>
        /// Get or set Greek.
        /// </summary>
        [StringLength(1000)]
        public string? Greek { get; set; }

        /// <summary>
        /// Get or set Spanish.
        /// </summary>
        [StringLength(1000)]
        public string? Spanish { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active or not.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets screen id
        /// </summary>
        public int? ScreenId { get; set; }

        /// <summary>
        /// Gets or sets screen model
        /// </summary>
        public ScreensModel Screen { get; set; }

        /// <summary>
        /// Get or set key.
        /// </summary>
        [Required]
        [StringLength(1000)]
        public string Key { get; set; }
    }
}
