using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Global Message Entity class is use to migrate its property to database
    /// </summary>
    public partial class GlobalMessageEntity : CustomBaseEntity
    {
        public GlobalMessageEntity()
        {
            TblTcmessageCatalogueMappings = new HashSet<MessageCatalogueMappingEntity>();
            TblTcoutOfOrderRulesDetails = new HashSet<OutOfOrderRulesDetailEntity>();
        }

        /// <summary>
        /// Gets or sets the Global Code.
        /// </summary>
        public string GlobalCode { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the Colour Id.
        /// </summary>
        public long? ColourId { get; set; }

        /// <summary>
        /// Gets or sets the Severity Id.
        /// </summary>
        public long? SeverityId { get; set; }

        /// <summary>
        /// Gets or sets the Source Id.
        /// </summary>
        public long? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the Global Category Id.
        /// </summary>
        public long GlobalCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the Severity.
        /// </summary>
        public virtual SeverityEntity Severity { get; set; }

        /// <summary>
        /// Gets or sets the Source.
        /// </summary>
        public virtual SourceEntity Source { get; set; }

        /// <summary>
        /// Gets or sets the Colour.
        /// </summary>
        public virtual ColourEntity Colour { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategory.
        /// </summary>
        public virtual GlobalCategoryEntity GlobalCategory { get; set; }

        /// <summary>
        /// Gets or sets the Downtime Category Setup Id.
        /// </summary>
        public long? DowntimeCategorySetupId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategory.
        /// </summary>
        public virtual DowntimeCategorySetupEntity DowntimeCategorySetup { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageCatalogueMappings.
        /// </summary>
        public virtual ICollection<MessageCatalogueMappingEntity> TblTcmessageCatalogueMappings { get; set; }

        /// <summary>
        /// Gets or sets the TblTcoutOfOrderRulesDetails.
        /// </summary>
        public virtual ICollection<OutOfOrderRulesDetailEntity> TblTcoutOfOrderRulesDetails { get; set; }

        public ICollection<ConsoleGlobalMessageMappingEntity> ConsoleGlobalMessageMapping { get; set; }

        public virtual ICollection<ServicesRulesMessagesEntity> tblTCServicesRulesMessages { get; set; }

        public virtual ICollection<ServiceDownEntity> ServiceDowns { get; set; }

        public virtual ICollection<AlertGlobalMessageEntity> AlertGlobalMessage { get; set; }

    }
}
