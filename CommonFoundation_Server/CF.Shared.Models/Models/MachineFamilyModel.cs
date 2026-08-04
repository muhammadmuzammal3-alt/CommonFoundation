
using CF.Shared.Models.Models.Base;

namespace CF.Shared.Models
{
    /// <summary>
    /// The organization type model.
    /// </summary>
    public class MachineFamilyModel : IdCodeNameModelBase
    {
        /// <summary>
        /// Gets or sets the Vendor id.
        /// </summary>
        public int? VendorId { get; set; }

        /// <summary>
        /// Gets or sets the Vendor.
        /// </summary>
        public IdCodeIntNameModelBase Vendor { get; set; }

    }
}
