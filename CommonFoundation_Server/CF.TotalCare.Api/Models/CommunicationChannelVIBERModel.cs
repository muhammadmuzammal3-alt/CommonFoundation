using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class CommunicationChannelVIBERModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Body.
        /// </summary>
        [Required]
        public string Body { get; set; }

        /// <summary>
        /// Gets or sets the HtmlBody.
        /// </summary>
        [Required]
        public string HtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the Body.
        /// </summary>
        [StringLength(1000)]
        [Required]
        public string Text { get; set; }
    }
}
