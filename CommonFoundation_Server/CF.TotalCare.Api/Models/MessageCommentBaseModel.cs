using System;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class MessageCommentBaseModel
    {
        /// <summary>
        /// Gets or sets the IncommingMessage Id.
        /// </summary>
        [Required]
        public long IncommingMessageId { get; set; }

        /// <summary>
        /// Gets or sets the Comments.
        /// </summary>
        [Required]
        public string Comment { get; set; }
    }
}
