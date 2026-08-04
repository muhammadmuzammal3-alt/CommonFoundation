using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Machine
{
    /// <summary>
    /// The machine family service.
    /// </summary>
    public class PeripheralTypeService : BaseService, IPeripheralTypeService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<PeripheralsTypeEntity> _repository;
        private readonly ILocalizationsService _localizationsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PeripheralTypeService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="localizationsService"></param>
        /// <param name="httpContext"></param>
        public PeripheralTypeService(CFDbContext context,
            IMapper mapper,
            ILogger<PeripheralTypeService> logger,
            IEventSender sender,
            ILocalizationsService localizationsService,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<PeripheralsTypeEntity>(context);

            ((GenericRepository<PeripheralsTypeEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _localizationsService = localizationsService;
            _logger = logger;
            _mapper = mapper;
        }

        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public Shared.Models.PagedResult<PeripheralsTypeModel> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all peripheral types Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<PeripheralsTypeModel> result = null;
            try
            {
                QueryResult<PeripheralsTypeEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<PeripheralsTypeEntity> list = queryResult.List;

                result = new PagedResult<PeripheralsTypeModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<PeripheralsTypeModel>(x);

                             model.Name = ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.PeripheralTypesScreenId);

                             return model;
                         }).ToList(),
                         queryStringParams.PageSize
                     );
            }
            catch (ArgumentException e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }
            return result;
        }

        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        public async Task<List<PeripheralsTypeModel>> GetAllActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            var modelList = result.List.Select(x => _mapper.Map<PeripheralsTypeModel>(x)).ToList();

            //Concatenate name and code of peripheralType
            modelList.ForEach(x =>
            {
                x.CodeAndName = x.Code + ", " + ILocalizationsService.CreateUniqueKey(x.Id.ToString(), ScreenIds.PeripheralTypesScreenId); 
            });

            return modelList;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<PeripheralsTypeModel> GetById(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return null;

            var model = _mapper.Map<PeripheralsTypeModel>(entity);

            model.Name = ILocalizationsService.CreateUniqueKey(model.Id.ToString(), ScreenIds.PeripheralTypesScreenId);

            return model;
        }

        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<PeripheralsTypeModel> Create(PeripheralsTypeModel model)
        {
            var entity = _mapper.Map<PeripheralsTypeEntity>(model);

            //Check peripheral type code is duplicate or Not
            var duplicateCodeExist = _repository.GetFirstOrDefault(x => x.Code.Equals(model.Code) || x.Name.Equals(model.Name));

            //If duplicate code exist then return
            if (duplicateCodeExist != null) return null;

            _repository.Insert(entity);
            _repository.SaveChanges(UserName);

            //Add key to Translation table if it not exist already
            _localizationsService.UpsertKey(entity.Id.ToString(), model.Name, ScreenIds.PeripheralTypesScreenId);

            _logger.LogInformation("Peripheral Type inserted with id: {PeripheralsTypeEntityId}", entity.Id);
            await Task.CompletedTask;
            return _mapper.Map<PeripheralsTypeModel>(entity);
        }

        //Update
        /// <summary>
        /// Updates peripheral type.
        /// </summary>
        /// <param name="model">The PeripheralsTypeModel.</param>
        /// <returns>A Task.</returns>
        public async Task<PeripheralsTypeModel> Update(PeripheralsTypeModel model)
        {
            var entity = _mapper.Map<PeripheralsTypeEntity>(model);

            //Check peripheral type code is duplicate or Not
            var duplicateCodeExist = _repository.GetFirstOrDefault(x => (x.Code.Equals(model.Code) || x.Name.Equals(model.Name)) && x.Id != model.Id);

            //If duplicate code exist then return
            if (duplicateCodeExist != null) return null;

            _repository.Update(entity);
            _repository.SaveChanges(UserName);

            //Add key to Translation table if it not exist already
            _localizationsService.UpsertKey(entity.Id.ToString(), model.Name, ScreenIds.PeripheralTypesScreenId);

            _logger.LogInformation("Peripheral Type updated with id: {PeripheralsTypeEntityId}", entity.Id);

            return _mapper.Map<PeripheralsTypeModel>(await _repository.GetById(model.Id));
        }

        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id).Include(x => x.Peripherals);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null || entity.Peripherals.Count > 0) return false;

            entity.IsActive = false;
            _repository.SaveChanges(UserName);

            return true;
        }

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        public async Task<DeleteResponse> Delete(BulkDeleteModel model)
        {
            var query = _repository.Query(x => model.Ids.Contains(x.Id)).Include(x => x.Peripherals);

            var list = (await query.ToListAsync()).FindAll(x => x.Peripherals.Count == 0);

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<PeripheralsTypeEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);
                _repository.SaveChanges(UserName);

                return new DeleteResponse
                {
                    Deleted = list.Count,
                    Total = total,
                    Ids = list.Select(x => x.Id).ToArray()
                };
            }
            return null;
        }

        /// <summary>
        /// Deletes the entities by filter expression.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        public DeleteResponse Delete(string filterExpression)
        {
            var result = _repository.Get(_repository.Query(), filterExpression, x => x.Peripherals);
            return MultiDelete(result.Count, result.List.FindAll(x => x.Peripherals.Count == 0));
        }
    }
}