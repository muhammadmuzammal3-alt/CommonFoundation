
using CF.Shared.Models.Models.Base;

namespace CF.Shared.Models
{
    /// <summary>
    /// The peripheral type model.
    /// </summary>
    public class PeripheralsTypeModel : IdCodeIntNameModelBase
    {
        public string CodeAndName { get; set; }
    }
}
