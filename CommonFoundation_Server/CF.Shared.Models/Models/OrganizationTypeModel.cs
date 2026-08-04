
using System;
using System.Threading.Tasks;

namespace CF.Shared.Models
{
    /// <summary>
    /// The organization type model.
    /// </summary>
    public class OrganizationTypeModel : IdCodeNameModelBase
    {
        public static implicit operator Task<object>(OrganizationTypeModel v)
        {
            throw new NotImplementedException();
        }
    }
}
