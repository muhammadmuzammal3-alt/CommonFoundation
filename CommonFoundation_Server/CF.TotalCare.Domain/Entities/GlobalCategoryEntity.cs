using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Global Category entity class is use to migrate its property to database
    /// </summary>
    public partial class GlobalCategoryEntity : CustomBaseEntity
    {
        public GlobalCategoryEntity()
        {
            InverseParent = new HashSet<GlobalCategoryEntity>();
            GlobalMessages = new HashSet<GlobalMessageEntity>();
        }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Parent Id.
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Sequence Id.
        /// </summary>
        public long SequenceId { get; set; }

        /// <summary>
        /// Gets or sets the Parent.
        /// </summary>
        public virtual GlobalCategoryEntity Parent { get; set; }

        /// <summary>
        /// Gets or sets the InverseParent.
        /// </summary>
        public virtual ICollection<GlobalCategoryEntity> InverseParent { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessages.
        /// </summary>
        public virtual ICollection<GlobalMessageEntity> GlobalMessages { get; set; }

        public ICollection<ConsoleGlobalCategoryMappingEntity> ConsoleGlobalCategoryMapping { get; set; }

        public virtual ICollection<ServicesRulesMessageCategoriesEntity> tblTCServicesRulesMessageCategories { get; set; }

        public virtual ICollection<AlertGlobalCategoryEntity> AlertGlobalCategory { get; set; }

    }
}
