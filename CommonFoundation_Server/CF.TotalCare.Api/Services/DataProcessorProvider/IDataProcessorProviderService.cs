using CF.TotalCare.Api.Services.DataProcessor;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessorProvider
{
    /// <summary>
    /// The data processor provider service.
    /// </summary>
    public interface IDataProcessorProviderService
    {
        /// <summary>
        /// Gets the data processor.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>An IProcessData.</returns>
        Task<IDataProcessor> GetDataProcessorAsync(string key);
    }
}
