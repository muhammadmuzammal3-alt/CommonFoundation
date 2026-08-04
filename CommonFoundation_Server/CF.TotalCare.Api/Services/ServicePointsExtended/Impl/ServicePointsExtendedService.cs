using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Constants;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Impl;
using CF.Shared.Services.Location;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.ServicePointsExtended.Impl
{
    /// <summary>
    /// The service points extended service.
    /// </summary>
    public class ServicePointsExtendedService : ServicePointsService, IServicePointsExtendedService
    {
        private readonly ILogger<ServicePointsExtendedService> _logger;
        private readonly ICustomEntityRepository<TotalCareServicePointEntity> _tcServicePointsRepository;
        private readonly ICustomEntityRepository<MessageCatalogueEntity> _tcMessageCatalogueRepository;
        private readonly ICustomEntityRepository<DowntimeMessageCategoryEntity> _repositoryMessageCategory;
        private readonly ICustomEntityRepository<ServicesServicePointsEntity> _servicesServicePointsRepository;
        private readonly ICacheMemoryBuilder _cache;


        /// <summary>
        /// Initializes a new instance of the <see cref="ServicePointsExtendedService"/> class.
        /// </summary>
        /// <param name="mapper">The mapper.</param>
        /// <param name="cfContext">The cf context.</param>
        /// <param name="tcContext">The tc context.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="locationsService">The locations service.</param>
        /// <param name="httpContext">The http context.</param>
        public ServicePointsExtendedService(IMapper mapper, 
                                            CFDbContext cfContext, 
                                            TotalCareContext tcContext,
                                            IEventSender sender,
                                            ILogger<ServicePointsExtendedService> logger,
                                            ISharedLocationsService locationsService,
                                            IHttpContextAccessor httpContext,
                                            ICacheMemoryBuilder cache)
            : base(mapper, cfContext, sender, logger, locationsService, httpContext)
        {
            _cache = cache;
            _logger = logger;
            _repositoryMessageCategory = new CustomEntityRepository<DowntimeMessageCategoryEntity>(tcContext);
            _tcMessageCatalogueRepository = new CustomEntityRepository<MessageCatalogueEntity>(tcContext);
            _servicesServicePointsRepository = new CustomEntityRepository<ServicesServicePointsEntity>(tcContext);
            _tcServicePointsRepository = new CustomEntityRepository<TotalCareServicePointEntity>(tcContext);
            ((CustomEntityRepository<TotalCareServicePointEntity>)_tcServicePointsRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
        }

        /// <summary>
        /// Bulks the update with expression.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A Task.</returns>
        public async Task<GenericResponse<List<Shared.Models.ServicePointModel>>> BulkUpdate(ServicePointsBulkUpdateBase model, string filterExpression)
        {
            using var trans = _tcServicePointsRepository.GetTransaction();
            try
            {
                var query = _repository.Query();
                var result = _repository.Get(query, filterExpression);

                if (result.List.Count > 0)
                {
                    // Bulk update function
                    BulkUpdate(model, result.List);

                    // Commit transaction
                    await trans.CommitAsync();
                }

                return new GenericResponse<List<Shared.Models.ServicePointModel>>
                {
                    Items = model.AssociatedCatalogueServicePoints,
                    Type = model.AssociatedCatalogueServicePoints != null && model.AssociatedCatalogueServicePoints.Any() ? MessageConstants.Warning : MessageConstants.Info,
                    Key = model.AssociatedCatalogueServicePoints != null && model.AssociatedCatalogueServicePoints.Any() ? MsgKeys.PleaseConfirm : MsgKeys.UpdatedSuccessfully
                };
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Bulks the update shared.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="list">The list.</param>
        private void BulkUpdate(ServicePointsBulkUpdateBase model, List<ServicePointEntity> list)
        {
            var listOfSPs = list.Select(x => (long)x.Id).ToList();
            
            if (!model.ApplyChanges.Value)
            {
                var query = _tcServicePointsRepository.Query(x => listOfSPs.Contains(x.ServicePointId))
                                                      .Include(x => x.MessageCatalogue)
                                                      .Include(x => x.DowntimeMessageCategory);

                var existsList = query.Select(x => (int)x.ServicePointId).ToList();

                if (existsList.Any())
                {
                    var spQuery = _repository.Query(x => existsList.Contains(x.Id));
                    var result = _repository.Get(spQuery, null, x => x.Location,
                                                                    x => x.Location.Address,
                                                                    x => x.Location.Address.City,
                                                                    x => x.Location.Address.City.Country,
                                                                    x => x.Location.HolidayProfile,
                                                                    x => x.Location.WorkingSchedule,
                                                                    x => x.HolidayProfile,
                                                                    x => x.WorkingSchedule,
                                                                    x => x.InactivationReason,
                                                                    x => x.Machine);
                    
                    model.AssociatedCatalogueServicePoints = result.List.Select(x =>
                    {
                        var model = _mapper.Map<ServicePointModel>(x);

                        model.Location = _locations.ToAllModel(x.Location);

                        return model;
                    }).ToList();

                    return;
                }
            }

            var list1 = _tcServicePointsRepository.Query(x => listOfSPs.Contains(x.ServicePointId))
                                                  .Include(x => x.MessageCatalogue)
                                                  .Include(x => x.DowntimeMessageCategory).ToList();

            list1.ForEach(x =>
            {
                x.Status = 1;
                if (model.MessageCatalogeId != null) x.MessageCatalogueId = model.MessageCatalogeId.Value; 
                if(model.DowntimeMessageCategoryId != null) x.DowntimeMessageCategoryId = model.DowntimeMessageCategoryId.Value;
                x.TimeStatusChanged = DateTime.Now;
            });

            // Save changes
            _tcServicePointsRepository.SaveChanges(UserName);

            //Refresh global messages cache.
            //list1.ForEach(x =>
            //{
            //    _cache.SetTotalCareServicePointCache(x);
            //});

        }

        /// <summary>
        /// Bulks the update from model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>A Task.</returns>
        public async Task<GenericResponse<List<Shared.Models.ServicePointModel>>> BulkUpdate(ServicePointsBulkUpdate model)
        {
            using var trans = _tcServicePointsRepository.GetTransaction();
            try
            {
                var query = _repository.Query(x => model.ServicePointsIds.Contains(x.Id));
                var list = await query.ToListAsync();

                // Bulk update function
                BulkUpdate(model, list);

                // Commit transaction
                await trans.CommitAsync();

                return new GenericResponse<List<Shared.Models.ServicePointModel>>
                {
                    Items = model.AssociatedCatalogueServicePoints,
                    Type = model.AssociatedCatalogueServicePoints != null && model.AssociatedCatalogueServicePoints.Any() ? MessageConstants.Warning : MessageConstants.Info,
                    Key = model.AssociatedCatalogueServicePoints != null && model.AssociatedCatalogueServicePoints.Any() ? MsgKeys.PleaseConfirm : MsgKeys.UpdatedSuccessfully
                };
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        public override Shared.Models.ServicePointModel Update(ServicePointUpdateModel model)
        {
            //SP Should be unique
            var duplicateCodeExist = _tcServicePointsRepository.GetFirstOrDefault(x => x.Code.Equals(model.Code) && x.ServicePointId != model.Id);

            if (duplicateCodeExist != null) return null;

            var exist = _tcServicePointsRepository.Query(x => x.ServicePointId == model.Id)
                                                  .Include(x => x.MessageCatalogue)
                                                  .Include(x => x.DowntimeMessageCategory)
                                                  .FirstOrDefault();

            if (exist == null)
            {
                exist = new TotalCareServicePointEntity
                {
                    ServicePointId = model.Id,
                    Code = model.Code,
                    Status = 1,
                    TimeStatusChanged = DateTime.Now,
                };
                if (model.MessageCatalogeId != null) exist.MessageCatalogueId = model.MessageCatalogeId.Value;
                if (model.DowntimeMessageCategoryId != null) exist.DowntimeMessageCategoryId = model.DowntimeMessageCategoryId.Value;

                _tcServicePointsRepository.Insert(exist);

            }
            else
            {
                if (model.MessageCatalogeId != null) exist.MessageCatalogueId = model.MessageCatalogeId.Value;
                if (model.DowntimeMessageCategoryId != null) exist.DowntimeMessageCategoryId = model.DowntimeMessageCategoryId.Value;
                exist.Code = model.Code;
                exist.TimeStatusChanged = DateTime.Now;
                _tcServicePointsRepository.Update(exist);

            }

            _tcServicePointsRepository.SaveChanges(UserName);

            //Refresh tc service point cache
            //_cache.SetTotalCareServicePointCache(exist);

            //Adding servicesServicePoints
            AddServicePointServices(model.Id, model.ServiceIds);

            return base.Update(model);
        }

        public override Shared.Models.PagedResult<Shared.Models.ServicePointModel> GetPagedResult(QueryStringParams queryStringParams)
        {

            //message catalogue in filter expression exist?
            List<string> messageCatalogueFilterResult = new();

            //var messageCatalogueList = _cache.GetValue<List<MessageCatalogueEntity>>();

            var messageCatalogueList = _cache.GetMessageCatalogueList();

            List<string> messageCatalogueNames = new();

            string messageCatalogue = "messageCatalogue.name";

            string messageCatalogeOrderBy = "";

            string messageCatalogueFilterString = "notNull";

            while (!string.IsNullOrEmpty(messageCatalogueFilterString) && !string.IsNullOrWhiteSpace(queryStringParams.FilterExpression))
            {
                messageCatalogueFilterString = FilterHelper.FindSubStringFromString(queryStringParams.FilterExpression, messageCatalogue, ")", true);

                if (messageCatalogueFilterString != null)
                {
                    messageCatalogueFilterResult.Add(messageCatalogueFilterString);

                    //Remove message catalogue filter from filter expression as it needs to filter in-memory.
                    var updatedFilterExpression = FilterHelper.RemoveSubStringFromString(queryStringParams.FilterExpression, messageCatalogueFilterString);
                    
                    queryStringParams.SetFilterExpression(updatedFilterExpression);
                }
            }

            //Remove order by message catalogue if exist
            if ((bool)(queryStringParams.OrderBy?.Contains(messageCatalogue)))
            {
                messageCatalogeOrderBy = queryStringParams.OrderBy;
                queryStringParams.OrderBy = "Id desc";
            }

           
            var result = base.GetPagedResult(queryStringParams);

            //Getting service points data from In memory.
            //var servicePoints = _cache.GetValue<List<TotalCareServicePointEntity>>();

            var servicePoints = _cache.GetTCServicePointsList();


            if (messageCatalogueFilterResult.Count > 0)
            {
                var filter = messageCatalogueFilterResult[0].Replace("&&", "");
                //filter message catalogue
                servicePoints = servicePoints.AsQueryable().Where(filter).ToList();

                result.Items = result.Items.ToList().Select(x =>
                {
                    //filtering on the bases of message catalogue
                    var spEntity = servicePoints.FirstOrDefault(k => k.ServicePointId == x.Id);
                   

                    x.MessageCatalogeId = spEntity?.MessageCatalogue?.Id;
                    x.MessageCatalogue = _mapper.Map<CatalogueModel>(messageCatalogueList.FirstOrDefault(x => x.Id == spEntity?.MessageCatalogueId));

                    if (x.MessageCatalogue == null)
                    {
                        x.MessageCatalogue = new();
                    }

                    if (spEntity?.DowntimeMessageCategoryId != null)
                    {

                        x.DowntimeMessageCategory = _mapper.Map<DowntimeCategoryListModel>(_repositoryMessageCategory
                                                    .Query(x => x.Id == spEntity.DowntimeMessageCategoryId).FirstOrDefault());

                        x.DowntimeMessageCategoryId = spEntity?.DowntimeMessageCategory?.Id;
                    }
                    else
                    {
                        x.DowntimeMessageCategory = new();
                    }
                    return x;
                }
                );

                //only return with message catalogue in it
                result.Items = result.Items.Where(x => x.MessageCatalogue != null).ToList();

                
            }
            else
            {
                result.Items = result.Items.ToList().Select(x =>
                {
                    var spEntity = servicePoints.FirstOrDefault(k => k.ServicePointId == x.Id);
                    x.MessageCatalogeId = spEntity?.MessageCatalogue?.Id;
                    x.MessageCatalogue = _mapper.Map<CatalogueModel>(messageCatalogueList.FirstOrDefault(x => x.Id == spEntity?.MessageCatalogueId));

                    if (x.MessageCatalogue == null)
                    {
                        x.MessageCatalogue = new();
                    }

                    if (spEntity?.DowntimeMessageCategoryId != null)
                    {

                        x.DowntimeMessageCategory = _mapper.Map<DowntimeCategoryListModel>(_repositoryMessageCategory
                                                    .Query(x => x.Id == spEntity.DowntimeMessageCategoryId).FirstOrDefault());

                        x.DowntimeMessageCategoryId = spEntity?.DowntimeMessageCategory?.Id;
                    }
                    else
                    {
                        x.DowntimeMessageCategory = new();
                    }
                    return x;
                }
             );
            }

            //sort message catalogue
            if ((bool)(messageCatalogeOrderBy.Contains(messageCatalogue)))
                result.Items = result.Items.AsQueryable().OrderBy(queryStringParams.OrderBy);

            return result;
        }

        /// <summary>
        /// Add Service Point Services
        /// </summary>
        /// <param name="servicePointId"></param>
        /// <param name="serviceIds"></param>
        public void AddServicePointServices(long servicePointId, List<long> serviceIds)
        {
            //Getting isCritical from SP
            var isCritical = _servicesServicePointsRepository.Query(x => x.ServicePointId == servicePointId)
                                                             .Select(x => x.IsCritical).FirstOrDefault();

            //Delete all services by service point Id
            _servicesServicePointsRepository.Delete(x => x.ServicePointId == servicePointId);

            if (serviceIds != null)
            {
                foreach (var serviceId in serviceIds.Distinct().OrderBy(x => x))
                {
                    //Insert
                    _servicesServicePointsRepository.Insert(new ServicesServicePointsEntity
                    {
                        ServicePointId = servicePointId,
                        ServicesId = serviceId,
                        IsCritical = isCritical
                    });
                }
            }

            _servicesServicePointsRepository.SaveChanges(UserName);
        }
    }
}
