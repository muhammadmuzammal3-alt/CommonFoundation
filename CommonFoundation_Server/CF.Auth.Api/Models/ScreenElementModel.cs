using System.ComponentModel.DataAnnotations;

namespace CF.Auth.Api.Models
{
    /// <summary>
    /// The screen element Model.
    /// </summary>
    public class ScreenElementModel
    {
        /// <summary>
        /// Gets or sets the screen element Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the Screen Element Name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string ScreenElementName { get; set; }
    }
}
