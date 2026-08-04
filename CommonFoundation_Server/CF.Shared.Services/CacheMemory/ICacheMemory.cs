namespace CF.Shared.Services.CacheMemory
{
    public interface ICacheMemory
    {
        /// <summary>
        /// Gets the value.
        /// </summary>
        T GetValue<T>();

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="value">The value.</param>
        public void SetValue<T>(T vlaue);
    }
}
