using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models.MetaData
{
    public class ContactAddModel
    {

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Surname { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Telephone { get; set; }

        [StringLength(50)]
        public string Mobile { get; set; }

        public bool Status { get; set; }

        [Required]
        public List<int> ContactTypeIds { get; set; }

        [Required]
        public List<int> OrganizationIds { get; set; }

        public List<int> ServicePointIds { get; set; }

        public List<int> LocationIds { get; set; }

        public List<int> ServicePointGroupIds { get; set; }
    }
}
