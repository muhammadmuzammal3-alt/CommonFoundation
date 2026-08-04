using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ConsoleEntity: CustomBaseEntity
    {
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(150)]
        public string Description { get; set; }

        public bool AddToDashboard { get; set; }

        public long? ViewTypeId { get; set; }

        public long NoOfServicePointsApplied { get; set; }

        /// <summary>
        /// Gets or sets the Colour Id.
        /// </summary>
        public long? ColourId { get; set; }

        /// <summary>
        /// Gets or sets the Colour.
        /// </summary>
        public virtual ColourEntity Colour { get; set; }

        public virtual ViewTypeEntity ViewType { get; set; }

        public ICollection<ConsoleOperationalStatusMappingEntity> ConsoleOpeartionalMapping { get; set; }

        public ICollection<ConsoleGlobalMessageMappingEntity> ConsoleGlobalMessageMapping { get; set; }

        public ICollection<ConsoleGlobalCategoryMappingEntity> ConsoleGlobalCategoryMapping { get; set; }

        public ICollection<TotalCareConsoleServicePointEntity> ConsoleServicePoints { get; set; }

        public ICollection<TotalCareConsoleServicePointGroupEntity> ConsoleServicePointsGroup { get; set; }

        public ICollection<TotalCareConsoleLocationEntity> ConsoleLocation { get; set; }

    }

}
