using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class SPsBulkUpdate: SPsBulkUpdateBase
    {
        [Required]
        public List<int> ServicePointsIds { get; set; }
    }
}
