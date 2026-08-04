using CF.Shared.Mvc.Extensions;
using Microsoft.AspNetCore.Http;

namespace CF.Shared.Services.Helpers
{
    /// <summary>
    /// The base service.
    /// </summary>
    public class BaseService
    {
        private readonly IHttpContextAccessor _accessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseService"/> class.
        /// </summary>
        /// <param name="accessor">The accessor.</param>
        public BaseService(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// Gets the user name.
        /// </summary>
        public string UserName => _accessor.HttpContext.GetUserName();

        /// <summary>
        /// Gets the user Id.
        /// </summary>
        public int UserId => _accessor.HttpContext.GetUserId();

        /// <summary>
        /// Gets the corelation id.
        /// </summary>
        public string CorelationId => _accessor.HttpContext.GetCorelationId();
    }
}
