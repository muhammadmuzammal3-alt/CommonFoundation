using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class CommunicationChannelModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [StringLength(50)]
        public string Name { get; set; }
    }
}
