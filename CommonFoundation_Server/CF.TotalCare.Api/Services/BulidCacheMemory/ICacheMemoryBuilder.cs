using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.BulidCacheMemory
{
    public interface ICacheMemoryBuilder
    {

        /// <summary>
        /// Used For Build Cache Memory On Starting of the application
        /// </summary>
        public void BulidCacheMemory();

        /// <summary>
        /// Gets the value.
        /// </summary>
        T GetValue<T>();

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="value">The value.</param>
        public void SetValue<T>(T value);

        /// <summary>
        /// Sets the message catalogue cache.
        /// </summary>
        public void SetMessageCatalogueCache(MessageCatalogueEntity model);

        /// <summary>
        /// Sets the colour cache.
        /// </summary>
        public void SetColourCache(ColourEntity model);

        /// <summary>
        /// Sets the message catalogue mapping cache.
        /// </summary>
        public void SetMessageCatalogueMappingCache(MessageCatalogueMappingEntity model);

        /// <summary>
        /// Sets the global messages cache.
        /// </summary>
        public void SetGlobalMessagesCache(GlobalMessageEntity mode);

        /// <summary>
        /// Sets the global category cache.
        /// </summary>
        public void SetGlobalCategoryCache(GlobalCategoryEntity model, bool delete = false);

        /// <summary>
        /// Sets the total care service point cache.
        /// </summary>
        public void SetTotalCareServicePointCache(TotalCareServicePointEntity model);

        public List<TotalCareServicePointEntity> GetTCServicePointsList();

        public List<GlobalCategoryEntity> GetGlobalCategoryList();

        public List<GlobalMessageEntity> GetGlobalMessagesList();

        public List<MessageCatalogueMappingEntity> GetMessageCatalogueMappingList();

        public List<MessageCatalogueEntity> GetMessageCatalogueList();

        public List<ColourEntity> GetColourList();

    }
}
