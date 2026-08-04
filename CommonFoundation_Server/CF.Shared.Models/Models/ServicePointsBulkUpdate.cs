using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class ServicePointsBulkUpdate : ServicePointsBulkUpdateBase
    {
        [Required]
        public long[] ServicePointsIds { get; set; }
    }
}
