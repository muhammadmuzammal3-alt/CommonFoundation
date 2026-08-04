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
    public class PeripheralsService : BaseService, IPeripheralsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<PeripheralEntity> _repository;
        private readonly IRepository<MachineModelPeripheralEntity> _machineModelPeripheralRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="PeripheralsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        public PeripheralsService(CFDbContext context,
            IMapper mapper,
            ILogger<PeripheralsService> logger,
            IEventSender sender,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<PeripheralEntity>(context);
            _machineModelPeripheralRepository = new GenericRepository<MachineModelPeripheralEntity>(context);

            ((GenericRepository<PeripheralEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }

        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public Shared.Models.PagedResult<PeripheralModel> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all peripherals Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<PeripheralModel> result = null;
            try
            {
                QueryResult<PeripheralEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.PeripheralType);

                int total = queryResult.Count;
                IEnumerable<PeripheralEntity> list = queryResult.List;

                result = new PagedResult<PeripheralModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => 
                         {
                             var model = _mapper.Map<PeripheralModel>(x);

                            if (model.PeripheralType != null)
                            {
                                 model.PeripheralType.Name = ILocalizationsService.CreateUniqueKey(model.PeripheralType.Id.ToString(), ScreenIds.PeripheralTypesScreenId);
                                 model.PeripheralType.CodeAndName = model.PeripheralType.Code + ", " + ILocalizationsService.CreateUniqueKey(model.PeripheralType.Id.ToString(), ScreenIds.PeripheralTypesScreenId);
                            }

                            return model;

                         } ).ToList(),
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
        public async Task<List<PeripheralModel>> GetAllActive()
        {
            var result = await _repository.GetAllActiveAsync("Name", x => x.PeripheralType);
            var modelList = result.List.Select(x => _mapper.Map<PeripheralModel>(x)).ToList();
            return modelList;
        }


        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<PeripheralModel> GetById(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return null;

            var model = _mapper.Map<PeripheralModel>(entity);
            return model;
        }


        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<PeripheralModel> Create(PeripheralModel model)
        {
            var entity = _mapper.Map<PeripheralEntity>(model);

            //Check peripheral code is duplicate or Not
            var duplicateCodeExist = _repository.GetFirstOrDefault(x => x.Code.Equals(model.Code) || x.Name.Equals(model.Name));

            //If duplicate code exist then return
            if (duplicateCodeExist != null) return null;

            _repository.Insert(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("Peripheral inserted with id: {PeripheralModelId}", entity.Id);
            await Task.CompletedTask;
            return _mapper.Map<PeripheralModel>(entity);
        }


        //Update
        /// <summary>
        /// Updates machine peripheral.
        /// </summary>
        /// <param name="model">The peripheral model.</param>
        /// <returns>A Task.</returns>
        public async Task<PeripheralModel> Update(PeripheralModel model)
        {
            var entity = _mapper.Map<PeripheralEntity>(model);

            //Check peripheral code is duplicate or Not
            var duplicateCodeExist = _repository.GetFirstOrDefault(x => (x.Code.Equals(model.Code) || x.Name.Equals(model.Name)) && x.Id != model.Id);

            //If duplicate code exist then return
            if (duplicateCodeExist != null) return null;

            _repository.Update(entity);
            _repository.SaveChanges(UserName);

            _logger.LogInformation("Peripheral updated with id: {PeripheralModelId}", entity.Id);

            return _mapper.Map<PeripheralModel>(await _repository.GetById(model.Id));
        }


        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var modelPeripheralQuery = _machineModelPeripheralRepository.Query(x => x.PeripheralId == id);
            var modelPeripheral = await modelPeripheralQuery.FirstOrDefaultAsync();
            if (modelPeripheral != null) return false;

            _repository.Delete(id);
            _repository.SaveChanges(UserName);

            return true;
        }


        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        public async Task<DeleteResponse> Delete(BulkDeleteModel model)
        {
            var modelPeripheralQuery = _machineModelPeripheralRepository.Query().Select(x => x.PeripheralId);

            var query = _repository.Query(x => model.Ids.Contains(x.Id)
                && !modelPeripheralQuery.Contains(x.Id));
            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Count(), list);
        }



        /// <summary>
        /// Deletes the entities by filter expression.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        public DeleteResponse Delete(string filterExpression)
        {
            var modelPeripheralQuery = _machineModelPeripheralRepository.Query().Select(x => x.PeripheralId);

            var query = _repository.Query(x => !modelPeripheralQuery.Contains(x.Id));

            var total = _repository.Get(filterExpression).Count;

            var result = _repository.Get(query,
               filterExpression);

            return MultiDelete(total, result.List);
        }


        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<PeripheralEntity> list)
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



    }
}