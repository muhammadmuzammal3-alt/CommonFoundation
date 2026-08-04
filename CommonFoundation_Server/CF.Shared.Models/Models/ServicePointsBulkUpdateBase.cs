using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class ServicePointsBulkUpdateBase
    {
        public long? MessageCatalogeId { get; set; }

        /// <summary>
        /// Gets or sets DowntimeMessageCategoryId
        /// </summary>
        public long? DowntimeMessageCategoryId { get; set; }

        [Required]
        public bool? ApplyChanges { get; set; }

        public List<ServicePointModel> AssociatedCatalogueServicePoints { get; set; }
    }
}
