using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class CommunicationChannelEmailEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the Subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the Body.
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Gets or sets the HtmlBody.
        /// </summary>
        public string HtmlBody { get; set; }

        /// <summary>
        /// Gets or sets the AlertTemplate.
        /// </summary>
        public virtual ICollection<AlertTemplateEntity> AlertTemplates { get; set; }
    }
}
