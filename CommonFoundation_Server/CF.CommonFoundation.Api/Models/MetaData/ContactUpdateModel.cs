namespace CF.CommonFoundation.Api.Models.MetaData
{
    public class ContactUpdateModel: ContactAddModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
