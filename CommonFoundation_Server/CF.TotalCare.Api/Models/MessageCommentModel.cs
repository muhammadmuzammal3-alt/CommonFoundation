using System;

namespace CF.TotalCare.Api.Models
{
    public class MessageCommentModel: MessageCommentBaseModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }


        /// <summary>
        /// Gets or sets the User Name.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets the User Id.
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// Gets or sets the TimeStamp.
        /// </summary>
        public DateTime TimeStamp { get; set; }

    }
}
