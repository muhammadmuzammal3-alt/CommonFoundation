
using AutoMapper;
using CF.AssetsManager;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The MachineModels service.
    /// </summary>
    public class MachineModelsService : BaseService, IMachineModelsService
    {
        /// <summary>
        /// The path where files for the repository will be stored.
        /// </summary>
        public static readonly string PATH_NAME = "MachineModels";

        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IStorageManager _storageManager;
        private readonly IRepository<MachineModelEntity> _repository;
        private readonly IRepository<MachineModelImageEntity> _machineModelImagesRepository;
        private readonly IRepository<MachineModelPeripheralEntity> _machineModelPeripheralsRepository;
        private readonly IRepository<MachineConfigurationEntity> _machineConfigurationsRepository;
        private readonly IRepository<MachineConfigurationPeripheralEntity> _machineConfigurationPeripheralsRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineModelsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="storageManager">The storage Manager.</param>
        /// <param name="httpContext"></param>
        public MachineModelsService(CFDbContext context,
            IMapper mapper,
            ILogger<MachineModelsService> logger,
            IEventSender sender,
            IStorageManager storageManager,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<MachineModelEntity>(context);
            _machineModelPeripheralsRepository = new GenericRepository<MachineModelPeripheralEntity>(context);
            _machineModelImagesRepository = new GenericRepository<MachineModelImageEntity>(context);
            _machineConfigurationsRepository = new GenericRepository<MachineConfigurationEntity>(context);
            _machineConfigurationPeripheralsRepository = new GenericRepository<MachineConfigurationPeripheralEntity>(context);

            ((GenericRepository<MachineConfigurationPeripheralEntity>)_machineConfigurationPeripheralsRepository).AfterSave =
            ((GenericRepository<MachineModelImageEntity>)_machineModelImagesRepository).AfterSave =
            ((GenericRepository<MachineModelPeripheralEntity>)_machineModelPeripheralsRepository).AfterSave =
            ((GenericRepository<MachineModelEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _storageManager = storageManager;
            _mapper = mapper;
        }

        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>

        public Shared.Models.PagedResult<MachineModelModel> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all machine models Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<MachineModelModel> result;

            QueryResult<MachineModelEntity> queryResult = _repository.Get(
               queryStringParams.FilterExpression,
               queryStringParams.OrderBy,
               queryStringParams.PageSize,
               queryStringParams.PageNumber,
               x => x.MachineFamily,
               x => x.MachineFamily.Vendor);

            int total = queryResult.Count;
            IEnumerable<MachineModelEntity> list = queryResult.List;

            result = new Shared.Models.PagedResult<MachineModelModel>(
                     total,
                     queryStringParams.PageNumber,
                     list.Select(x => _mapper.Map<MachineModelModel>(x)).ToList(),
                     queryStringParams.PageSize
                 );
            return result;
        }

        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        public async Task<List<MachineModelModel>> GetAllActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            var modelList = result.List.Select(x => _mapper.Map<MachineModelModel>(x)).ToList();
            return modelList;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModelModel> GetById(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity == null) return null;

            var query = _machineModelPeripheralsRepository.Query(x => x.MachineModelId == id && x.IsActive == true);
            var queryResult = _machineModelPeripheralsRepository.Get(query,
                        null,
                        x => x.Peripheral,
                        x => x.Peripheral.PeripheralType
                        );

            var model = _mapper.Map<MachineModelModel>(entity);
            model.MachineModelPeripherals = queryResult.List.Select(x => _mapper.Map<PeripheralModel>(x.Peripheral)).ToList();

            return model;
        }

        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <param name="context"></param>
        /// <returns>A Task.</returns>
        public async Task<MachineModelModel> Create(MachineModelModel model, HttpContext context)
        {
            await using var trans = _repository.GetTransaction();
            var entity = _mapper.Map<MachineModelEntity>(model);

            //Check machine family code is duplicate or Not
            var duplicateCodeExist = _repository.GetFirstOrDefault(x => x.Code.Equals(model.Code) || x.Name.Equals(model.Name));

            //If duplicate code exist then return
            if (duplicateCodeExist != null) return null;

            try
            {
                _repository.Insert(entity);
                _repository.SaveChanges(UserName);

                // Save machine model peripherals
                AddMachineModelPeripherals(entity.Id, model.MachineModelPeripheralIds);

                var files = context.Request.Form.Files;
                if (files != null)
                {
                    await SaveMachineModelImages(entity.Id, files);
                }

                // Commit Transaction
                await trans.CommitAsync();

                _logger.LogInformation("Machine model inserted with id: {MachineModelModelId}", entity.Id);

            }
            catch (Exception e)
            {
                // Rollback Transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }

            return _mapper.Map<MachineModelModel>(entity);
        }

        /// <summary>
        /// Creates the peripherals.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="peripheralIds"></param>      
        /// <returns>A Task.</returns>
        public async Task<List<int>> CreatePeripherals(int id, List<int> peripheralIds)
        {

            using (var trans = _machineModelPeripheralsRepository.GetTransaction())
            {
                try
                {
                    _machineModelPeripheralsRepository.Delete(x => x.MachineModelId == id);
                    foreach (int pId in peripheralIds)
                    {
                        _machineModelPeripheralsRepository.Insert(new MachineModelPeripheralEntity { MachineModelId = id, PeripheralId = pId });
                    }
                    _machineModelPeripheralsRepository.SaveChanges(UserName);

                    // Commit transaction
                    await trans.CommitAsync();

                    _logger.LogInformation("Machine peripherals updated with id: {MachinePeripheralId}", id);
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
            return peripheralIds;

        }

        //Update
        /// <summary>
        /// Updates machine with all its related data.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model">The machine model.</param>
        /// <param name="context"></param>
        /// <returns>A Task.</returns>
        public async Task<MachineModelModel> Update(int id, MachineModelModel model, HttpContext context)
        {

            await using var trans = _repository.GetTransaction();
            try
            {
                var entity = _mapper.Map<MachineModelEntity>(model);

                //Check machine family code is duplicate or Not
                var duplicateCodeExist = _repository.GetFirstOrDefault(x => (x.Code.Equals(model.Code) || x.Name.Equals(model.Name)) && x.Id != model.Id);

                //If duplicate code exist then return
                if (duplicateCodeExist != null) return null;

                _repository.Update(entity);
                _repository.SaveChanges(UserName);

                // Update machine model peripherals
                AddMachineModelPeripherals(entity.Id, model.MachineModelPeripheralIds);

                // Update machine configuration peripherals w.r.t. machine model.
                await UpdateMachineConfigurationPeripherals(id);

                var files = context.Request.Form.Files;
                if (files != null)
                {
                    await SaveMachineModelImages(entity.Id, files);
                }

                // Commit Transaction
                await trans.CommitAsync();

                _logger.LogInformation("Machine model updated with id: {MachineModelEntityId}", entity.Id);


            }
            catch (Exception e)
            {
                // Rollback Transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                throw;
            }

            return _mapper.Map<MachineModelModel>(await _repository.GetById(id));
        }

        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var query = _repository.Query(x => x.Id == id).Include(x => x.MachineConfigurations);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null || entity.MachineConfigurations.Count > 0) return false;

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
            var query = _repository.Query(x => model.Ids.Contains(x.Id)).Include(x => x.MachineConfigurations);

            var list = (await query.ToListAsync()).FindAll(x => x.MachineConfigurations.Count == 0);

            return MultiDelete(model.Ids.Length, list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<MachineModelEntity> list)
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
            var result = _repository.Get(_repository.Query(), filterExpression, x => x.MachineConfigurations);
            return MultiDelete(result.Count, result.List.FindAll(x => x.MachineConfigurations.Count == 0));
        }

        /// <summary>
        /// Update machine configuration peripherals w.r.t. machine model.
        /// </summary>
        /// <param name="id">The machine model id.</param>
        /// <returns>A Task.</returns>
        private async Task UpdateMachineConfigurationPeripherals(int id)
        {
            var query = _machineModelPeripheralsRepository.Query(x => x.MachineModelId == id)
                .Select(x => x.PeripheralId);

            var configurationsQuery = _machineConfigurationsRepository.Query(x => x.MachineModelId == id)
                .Select(x => x.Id);

            var configurationPeripheralsQuery = _machineConfigurationPeripheralsRepository.Query(
                x => configurationsQuery.Contains(x.MachineConfigurationId) && !query.Contains(x.PeripheralId))
                .Select(x => x.Id);

            var ids = await configurationPeripheralsQuery.ToListAsync();

            _machineConfigurationPeripheralsRepository.Delete(ids.ToArray(), false);
            _machineConfigurationPeripheralsRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Adds the machine model peripherals.
        /// </summary>
        /// <param name="machineModelId">The machine model id.</param>
        /// <param name="machineModelPeripheralIds">The machine model peripheral ids.</param>
        private void AddMachineModelPeripherals(int machineModelId, List<int> machineModelPeripheralIds)
        {
            if (machineModelId != 0)
            {
                _machineModelPeripheralsRepository.Delete(x => x.MachineModelId == machineModelId);

                if (machineModelPeripheralIds != null && machineModelPeripheralIds.Count > 0)
                {
                    foreach (int pripheralId in machineModelPeripheralIds)
                        _machineModelPeripheralsRepository.Insert(new MachineModelPeripheralEntity
                        {
                            MachineModelId = machineModelId,
                            PeripheralId = pripheralId
                        });
                }

                _machineModelPeripheralsRepository.SaveChanges(UserName);
            }
        }

        /// <summary>
        /// Saves the machine model images.
        /// </summary>
        /// <param name="machineModelId">The machine model id.</param>
        /// <param name="files">The files collection.</param>
        private async Task<IEnumerable<MachineModelImageModel>> SaveMachineModelImages(int machineModelId,
            Microsoft.AspNetCore.Http.IFormFileCollection files)
        {
            var list = new List<MachineModelImageModel>();

            try
            {
                foreach (var file in files)
                {
                    var model = await SaveMachineModelImages(machineModelId, file);
                    if (model != null)
                        list.Add(model);
                    else
                        throw new NullReferenceException();
                }
            }
            catch (Exception e)
            {
                // If transaction is not successfull remove files from storage.
                if (list.Count > 0)
                {
                    foreach (var model in list)
                    {
                        await _storageManager.RemoveFile(model.FilePath);
                    }
                }

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

            return list;
        }

        /// <summary>
        /// Saves the machine model images.
        /// </summary>
        /// <param name="machineModelId">The machine model id.</param>
        /// <param name="file">The file.</param>
        private async Task<MachineModelImageModel> SaveMachineModelImages(int machineModelId,
            Microsoft.AspNetCore.Http.IFormFile file)
        {
            try
            {
                var entity = new MachineModelImageEntity() { MachineModelId = machineModelId };
                _machineModelImagesRepository.Insert(entity);
                _machineModelImagesRepository.SaveChanges(UserName);

                // Build file path
                string path = $"{PATH_NAME}/{entity.Id}{Path.GetExtension(file.FileName)}";

                // File storage result
                bool fileSaved = false;

                // Save image in database
                await using (var stream = new MemoryStream())
                {
                    await file.CopyToAsync(stream);
                    fileSaved = await _storageManager.StoreFile(path, stream);
                }

                if (fileSaved)
                {
                    // update image file name and path
                    entity.FilePath = path;

                    // update entity
                    _machineModelImagesRepository.Update(entity);
                    _machineModelImagesRepository.SaveChanges(UserName);

                    var model = _mapper.Map<MachineModelImageModel>(entity);
                    model.Url = _storageManager.GetFileUrl(entity.FilePath);

                    return model;
                }
            }
            catch (Exception e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }

            return null;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<List<PeripheralModel>> GetMachinePeripherals(int id)
        {

            var query = _machineModelPeripheralsRepository.Query(x => x.MachineModelId == id && x.IsActive == true);

            var queryResult = _machineModelPeripheralsRepository.Get(query,
                        null,
                        x => x.Peripheral,
                        x => x.Peripheral.PeripheralType
                        );

            await Task.CompletedTask;

            return queryResult.List.Select(x => _mapper.Map<PeripheralModel>(x.Peripheral)).ToList();
        }
    }
}
