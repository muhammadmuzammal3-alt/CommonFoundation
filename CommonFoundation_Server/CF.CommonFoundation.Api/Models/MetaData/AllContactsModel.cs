using CF.Shared.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models.MetaData
{
    public class AllContactsModel : ContactUpdateModel
    {
        public List<ContactTypesModel> ContactTypes { get; set; }

        public List<IdNameModelBase> Organizations { get; set; }

        public List<string> Domains { get; set; } = null;
    }
}
