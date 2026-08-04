using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class CommunicationChannelDynamicFieldModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Label.
        /// </summary>
        [StringLength(100)]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        [StringLength(100)]
        public string Value { get; set; }
    }
}
