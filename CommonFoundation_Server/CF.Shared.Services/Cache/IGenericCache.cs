using System.Threading.Tasks;

namespace CF.Shared.Services.Cache
{
    /// <summary>
    /// The generic cache interface.
    /// </summary>
    public interface IGenericCache<T>
    {
        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>A value of type T.</returns>
        Task<T> GetValueAsync(int key);

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        Task SetValueAsync(int key, T value);
    }
}