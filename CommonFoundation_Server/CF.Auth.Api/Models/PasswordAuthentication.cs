namespace CF.Auth.Api.Models
{
    /// <summary>
    /// Password AuthenticationModel
    /// </summary>
    public class PasswordAuthentication
    {
        /// <summary>
        /// Is View
        /// </summary>
        public bool IsView { get; set; }

        /// <summary>
        /// Wrong Attempt
        /// </summary>
        public int WrongAttempt { get; set; }
    }
}
