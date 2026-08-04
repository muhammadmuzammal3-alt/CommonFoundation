using CF.Shared.Models.Models;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.UserDetail
{
    /// <summary>
    /// 
    /// </summary>
    public interface IUserDetailService
    {
        /// <summary>
        /// GetUserDetailAsync
        /// </summary>
        /// <returns></returns>
        public Task<UserDetailModel> GetUserDetailAsync();

        /// <summary>
        /// GetTranslationsAsync
        /// </summary>
        /// <returns></returns>
        public Task<TranslationModelBase> GetTranslationsAsync();

        /// <summary>
        /// GetTranslationsViewAsync
        /// </summary>
        /// <returns></returns>
        Task<TranslationViewModel> GetTranslationsViewAsync();
    }
}
