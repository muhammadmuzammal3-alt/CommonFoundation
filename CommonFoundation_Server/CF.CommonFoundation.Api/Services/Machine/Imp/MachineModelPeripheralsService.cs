using AutoMapper;
using CF.CommonFoundation.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Machine
{
    /// <summary>
    /// The MachineModelPeripheralsService.
    /// </summary>
    public class MachineModelPeripheralsService : BaseService, IMachineModelPeripheralsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IRepository<MachineModelPeripheralEntity> _repository;
        private readonly IRepository<PeripheralEntity> _peripheralRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineModelPeripheralsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        public MachineModelPeripheralsService(CFDbContext context,
            IMapper mapper,
            ILogger<MachineModelPeripheralsService> logger,
            IEventSender sender,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<MachineModelPeripheralEntity>(context);
            _peripheralRepository = new GenericRepository<PeripheralEntity>(context);

            ((GenericRepository<PeripheralEntity>)_peripheralRepository).AfterSave =
            ((GenericRepository<MachineModelPeripheralEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }



        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        public async Task<List<MachineModelPeripheralModel>> GetAllActive()
        {
            var result = await _repository.GetAllActiveAsync("Id desc");
            var modelList = result.List.Select(x => _mapper.Map<MachineModelPeripheralModel>(x)).ToList();
            return modelList;
        }


        /// <summary>
        /// Gets the peripherals.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="queryStringParams"></param>
        /// <returns>A Task.</returns>
        public async Task<List<PeripheralModel>> GetPeripherals(int machineModelId, [FromQuery] QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get machine model peripherals Called with params: {QueryStringParams}", queryStringParams);

            var machineModelQuery = _repository.Query(x => x.MachineModelId == machineModelId && x.IsActive == true)
                .Select(x => x.PeripheralId);

            var peripheralQuery = _peripheralRepository.Query(x => machineModelQuery.Contains(x.Id));

            var queryResult = _peripheralRepository.Get(peripheralQuery,
                        queryStringParams.FilterExpression,
                        x => x.PeripheralType
                        );
            await Task.CompletedTask;
            return queryResult.List.Select(x => _mapper.Map<PeripheralModel>(x)).ToList();

        }


        /// <summary>
        /// Gets the peripheral excluding existing active machine model peripherals.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="queryStringParams"></param>
        /// <returns>A Task.</returns>
        public async Task<List<PeripheralModel>> GetExcluding(int machineModelId, [FromQuery] QueryStringParams? queryStringParams)
        {
            var query1 = _repository
                .Query(x => x.IsActive == true && x.MachineModelId == machineModelId)
                .Select(x => x.PeripheralId);

            var query2 = _peripheralRepository
                .Query(x => x.IsActive == true && query1.All(y => x.Id != y));

            var queryResult = _peripheralRepository.Get(query2,
                        queryStringParams.FilterExpression,
                        x => x.PeripheralType);
            await Task.CompletedTask;

            return queryResult.List.Select(x => _mapper.Map<PeripheralModel>(x)).ToList();

        }


        //Create
        /// <summary>
        /// Creates the machine model peripherals..
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<BulkInsertMachineModelPeripheralModel> Create(BulkInsertMachineModelPeripheralModel model)
        {
            var list = _repository.Query(x => x.MachineModelId == model.MachineModelId).ToList();

            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    foreach (var item in model.PeripheralIds)
                    {
                        var entity = list.Find(x => x.PeripheralId == item);
                        if (entity != null)
                        {
                            entity.IsActive = true;
                            _repository.Update(entity);
                        }
                        else
                        {
                            entity = new MachineModelPeripheralEntity
                            {
                                MachineModelId = model.MachineModelId,
                                PeripheralId = item
                            };
                            _repository.Insert(entity);
                        }
                    }
                    _repository.SaveChanges(UserName);

                    // Commit transaction
                    await trans.CommitAsync();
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

            return model;
        }


        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return false;

            entity.IsActive = false;
            _repository.SaveChanges(UserName);
            _logger.LogInformation("Machine model peripheral deleted with id: {MachineModelPeripheralsId}", id);

            return true;
        }

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        public async Task<bool> Delete(BulkDeleteModel model)
        {
            _repository.Delete(model.Ids);
            _repository.SaveChanges(UserName);
            await Task.CompletedTask;
            return true;
        }


        /// <summary>
        /// Deletes the entities by filter expression.
        /// </summary>
        /// <param name="filterExpression">The filter expression.</param>
        public async Task<bool> Delete(string filterExpression)
        {
            _repository.Delete(filterExpression);
            _repository.SaveChanges(UserName);
            await Task.CompletedTask;
            return true;
        }

    }
}