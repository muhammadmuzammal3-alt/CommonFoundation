using AutoMapper;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Shared.Services.CacheMemory;
using CF.Shared.Services.CacheMemory.Impl;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.BulidCacheMemory.Impl
{
    /// <summary>
    /// The cache memory builder.
    /// </summary>
    public  class CacheMemoryBuilder: ICacheMemoryBuilder
    {
        private static bool _running = false;
        private static object _lock = new object();

        private readonly ICacheMemory _memoryCacheFactoryDesign;
        private readonly TotalCareContext _context;
        private readonly ILogger<CacheMemoryBuilder> _logger;
        private readonly IServiceProvider _provider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CacheMemoryBuilder"/> class.
        /// </summary>
        /// <param name="provider">The IServiceProvider.</param>
        /// <param name="config">The Configuration.</param>
        /// <param name="_memoryCache">The IMemoryCache For ICacheMemory Object.</param>
        /// <param name="_cache">The IDistributedCache For Redis DB.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger"></param>
        public CacheMemoryBuilder(IServiceProvider provider,
                                    IConfiguration config,
                                    IMemoryCache _memoryCache,
                                    IDistributedCache _cache,
                                    IMapper mapper,
                                    ILogger<CacheMemoryBuilder> logger)
        {
            _provider = provider;
            _context = GetContext();
            _memoryCacheFactoryDesign = new MemoryCacheFactoryDesign(config, _memoryCache, _cache, mapper);
            _logger = logger;
        }

        /// <summary>
        /// Build Cache Memory .
        /// </summary>
        public void BulidCacheMemory()
        {
            lock(_lock)
            {
                if (_running) return;
                _running = true;
            }

            try
            {
                _logger.LogInformation("Started Building Cache ... ");

                // Total care service point repository
                SetTotalCareServicePointCache(null);

                // Set global category cache
                SetGlobalCategoryCache(null);

                // Set global messages cache
                SetGlobalMessagesCache(null);

                // Set message catalogue cache
                SetMessageCatalogueCache(null);

                // Set message catalogue mapping cache
                SetMessageCatalogueMappingCache(null);

                // Set colour cache
                SetColourCache(null);

                // Sets the OutOfOrderRulesGroup cache.
                SetOutOfOrderRulesGroupsCache(null);

                // Sets the OutOfOrderRulesHeader cache.
                SetOutOfOrderRulesHeaderCache(null);

                // Sets the OutOfOrderRulesDetail cache.
                SetOutOfOrderRulesDetailCache(null);

                _logger.LogInformation(" ... Cache Built Successfully!");
            }
            catch (Exception e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
            }
        }

        /// <summary>
        /// Sets the OutOfOrderRulesGroup cache.
        /// </summary>
        public void SetOutOfOrderRulesGroupsCache(OutOfOrderRulesGroupEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting OutOfOrderRulesGroup in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<OutOfOrderRulesGroupEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(new CustomEntityRepository<OutOfOrderRulesGroupEntity>(context).GetAll());
        }

        /// <summary>
        /// Sets the OutOfOrderRulesHeader cache.
        /// </summary>
        public void SetOutOfOrderRulesHeaderCache(OutOfOrderRulesHeaderEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting OutOfOrderRulesHeader in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<OutOfOrderRulesHeaderEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(new CustomEntityRepository<OutOfOrderRulesHeaderEntity>(context).GetAll());
        }

        /// <summary>
        /// Sets the OutOfOrderRulesDetail cache.
        /// </summary>
        public void SetOutOfOrderRulesDetailCache(OutOfOrderRulesDetailEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting OutOfOrderRulesDetail in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<OutOfOrderRulesDetailEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(new CustomEntityRepository<OutOfOrderRulesDetailEntity>(context).GetAll());
        }

        /// <summary>
        /// Sets the colour cache.
        /// </summary>
        public void SetColourCache(ColourEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting Colour in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<ColourEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(new CustomEntityRepository<ColourEntity>(context).GetAll());
        }

        public List<ColourEntity> GetColourList()
        {
            //Get TC context
            TotalCareContext context = GetContext();
            return new CustomEntityRepository<ColourEntity>(context).Query().ToList();
        }

        /// <summary>
        /// Sets the message catalogue cache.
        /// </summary>
        public void SetMessageCatalogueCache(MessageCatalogueEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting Message Catalogue in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<MessageCatalogueEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(new CustomEntityRepository<MessageCatalogueEntity>(context).GetAll());


        }

        public List<MessageCatalogueEntity> GetMessageCatalogueList()
        {
            //Get TC context
            TotalCareContext context = GetContext();
            return new CustomEntityRepository<MessageCatalogueEntity>(context).Query().ToList();
        }

        /// <summary>
        /// Sets the message catalogue mapping cache.
        /// </summary>
        public async void SetMessageCatalogueMappingCache(MessageCatalogueMappingEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting Message Catalogue Mapping in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<MessageCatalogueMappingEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(await new CustomEntityRepository<MessageCatalogueMappingEntity>(context).Query().AsSplitQuery()
                                                                                                                     .Include(x => x.MessageCatalogue)
                                                                                                                     .Include(x => x.GlobalMessage)
                                                                                                                     .Include(x => x.AllowDuplicateMsg).ToListAsync());
                                                                                   
        }

        public List<MessageCatalogueMappingEntity> GetMessageCatalogueMappingList()
        {
            //Get TC context
            TotalCareContext context = GetContext();
            return  new CustomEntityRepository<MessageCatalogueMappingEntity>(context).Query().AsSplitQuery()
                                                                                    .Include(x => x.MessageCatalogue)
                                                                                    .Include(x => x.GlobalMessage)
                                                                                    .Include(x => x.AllowDuplicateMsg).ToList();
        }

        /// <summary>
        /// Sets the global messages cache.
        /// </summary>
        public async void SetGlobalMessagesCache(GlobalMessageEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting Global Messagees in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<GlobalMessageEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue( await new CustomEntityRepository<GlobalMessageEntity>(context).Query().AsSplitQuery()
                                                                                                                .Include(x => x.Colour)
                                                                                                                .Include(x => x.Source)
                                                                                                                .Include(x => x.Severity)
                                                                                                                .Include(x => x.GlobalCategory)
                                                                                                                .Include(x => x.DowntimeCategorySetup)
                                                                                                                    .ThenInclude(x => x.DowntimeMessageCategory).ToListAsync());
        }

        public  List<GlobalMessageEntity> GetGlobalMessagesList()
        {
            //Get TC context
            TotalCareContext context = GetContext();
            return  new CustomEntityRepository<GlobalMessageEntity>(context).Query().AsSplitQuery()
                                                                            .Include(x => x.Colour)
                                                                            .Include(x => x.Source)
                                                                            .Include(x => x.Severity)
                                                                            .Include(x => x.GlobalCategory)
                                                                            .Include(x => x.DowntimeCategorySetup)
                                                                                .ThenInclude(x => x.DowntimeMessageCategory).ToList();
        }

        /// <summary>
        /// Sets the global category cache.
        /// </summary>
        public void SetGlobalCategoryCache(GlobalCategoryEntity model, bool delete = false)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting Global Categories in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<GlobalCategoryEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);

                    if (delete) list.RemoveAt(index);
                    else list[index] = model;

                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
                _memoryCacheFactoryDesign.SetValue(new CustomEntityRepository<GlobalCategoryEntity>(context).GetAll());
        }

        public List<GlobalCategoryEntity> GetGlobalCategoryList()
        {
            //Get TC context
            TotalCareContext context = GetContext();
            return new CustomEntityRepository<GlobalCategoryEntity>(context).Query().ToList();
        }

        /// <summary>
        /// Sets the total care service point cache.
        /// </summary>
        public async void SetTotalCareServicePointCache(TotalCareServicePointEntity model)
        {
            //Get TC context
            TotalCareContext context = GetContext();
            _logger.LogInformation("Setting Total care service points in cache");
            if (model != null)
            {
                var list = _memoryCacheFactoryDesign.GetValue<List<TotalCareServicePointEntity>>();

                if (list.Exists(x => x.Id == model.Id))
                {
                    //Update or delete
                    var index = list.FindIndex(x => x.Id == model.Id);
                    list[index] = model;
                    _memoryCacheFactoryDesign.SetValue(list);
                }
                else
                {
                    //Add
                    list.Add(model);
                    _memoryCacheFactoryDesign.SetValue(list);
                }
            }
            else
            {
                var temp = await new CustomEntityRepository<TotalCareServicePointEntity>(context).Query().AsSplitQuery()
                                                                                            .Include(x => x.MessageCatalogue)
                                                                                            .Include(x => x.DowntimeMessageCategory).ToListAsync();
                _memoryCacheFactoryDesign.SetValue(temp);

            }
        }

        public List<TotalCareServicePointEntity> GetTCServicePointsList()
        {
            //Get TC context
            TotalCareContext context = GetContext();
            return new CustomEntityRepository<TotalCareServicePointEntity>(context).Query().AsSplitQuery()
                                                                                            .Include(x => x.MessageCatalogue)
                                                                                            .Include(x => x.DowntimeMessageCategory).ToList();
        }

        /// <summary>
        /// Generate context.
        /// </summary>
        /// <returns>Total care context</returns>
        private TotalCareContext GetContext()
        {
            var scope = _provider.CreateScope();
            var context = scope.ServiceProvider.GetService<TotalCareContext>();
            return context;
        }


        /// <summary>
        /// Build Cache Memory .
        /// </summary>
        public T GetValue<T>()
        {
            JsonSerializerOptions options = new()
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };
            //Get TC context
            TotalCareContext context = GetContext();
            string key = typeof(T).FullName;
            _logger.LogInformation("Getting cashe data of key : {key}",key);
            var result = _memoryCacheFactoryDesign.GetValue<T>();
            if (result == null)
            {

                if (key.Equals(typeof(List<TotalCareServicePointEntity>).FullName))
                {
                    // Total care service point repository
                    SetTotalCareServicePointCache(null);

                }
                else if (key.Equals(typeof(List<GlobalCategoryEntity>).FullName))
                {
                    // Set global category cache
                    SetGlobalCategoryCache(null);
                }
                else if (key.Equals(typeof(List<GlobalMessageEntity>).FullName))
                {
                    // Set global messages cache
                    SetGlobalMessagesCache(null);
                }
                else if (key.Equals(typeof(List<MessageCatalogueMappingEntity>).FullName))
                {
                    // Set message catalogue cache
                    SetMessageCatalogueMappingCache(null);
                }
                else if (key.Equals(typeof(List<MessageCatalogueEntity>).FullName))
                {
                    // Set message catalogue cache
                    SetMessageCatalogueCache(null);
                }
                else if (key.Equals(typeof(List<ColourEntity>).FullName))
                {
                    // Set colour cache
                    SetColourCache(null);
                }
                return _memoryCacheFactoryDesign.GetValue<T>();
            }
            return result;

        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="value">The vlaue.</param>
        public void SetValue<T>(T value)
        {
            _memoryCacheFactoryDesign.SetValue(value);
        }
    }
}
