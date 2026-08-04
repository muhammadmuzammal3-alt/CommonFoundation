using System;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class TreeModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the ParentId.
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Sequence Id.
        /// </summary>
        public long SequenceId { get; set; }

        /// <summary>
        /// Gets or sets the InverseParent.
        /// </summary>
        public List<TreeModel> InverseParent { get; set; }

        /// <summary>
        /// Gets or sets the IsOpen.
        /// </summary>
        public bool IsOpen { get; set; }

        /// <summary>
        /// Gets or sets the IsSelected.
        /// </summary>
        public bool IsSelected { get; set; }

        /// <summary>
        /// Gets or sets the Path.
        /// </summary>
        public string Path { get; set; }

        public List<MessageAndCodeModel> GlobalMessages { get; set; } = new();

        /// <summary>
        /// Gets or sets the IsGlobalMessages.
        /// </summary>
        public bool IsGlobalMessages { get; set; }
    }
}
