

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when retriving Colour.
    /// </summary>
    public class ColourModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the ColourB.
        /// </summary>
        public string ColourB { get; set; }

        /// <summary>
        /// Gets or sets the ColourF.
        /// </summary>
        public string ColourF { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

    }
}
