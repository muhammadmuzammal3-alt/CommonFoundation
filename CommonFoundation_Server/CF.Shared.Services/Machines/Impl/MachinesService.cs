
using AutoMapper;
using CF.AssetsManager;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;


namespace CF.Shared.Services.Machines.Impl
{
    /// <summary>
    /// The machines service.
    /// </summary>
    public class MachinesService : BaseService, IMachinesService
    {
        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IRepository<MachineEntity> _machineRepository;
        private readonly IRepository<MachineImageEntity> _machineImageRepository;
        private readonly IRepository<MachineConfigurationHistoryEntity> _machineConfigurationHistoryRepository;
        private readonly IStorageManager _storageManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachinesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext">The current Http context.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="storageManager">The storage manager.</param>
        public MachinesService(CFDbContext context,
            IMapper mapper,
            IEventSender sender,
            IHttpContextAccessor httpContext,
            ILogger<MachinesService> logger,
            IStorageManager storageManager
           ) : base(httpContext)
        {
            _machineRepository = new GenericRepository<MachineEntity>(context);
            _machineImageRepository = new GenericRepository<MachineImageEntity>(context);
            _machineConfigurationHistoryRepository = new GenericRepository<MachineConfigurationHistoryEntity>(context);

            ((GenericRepository<MachineImageEntity>)_machineImageRepository).AfterSave =
            ((GenericRepository<MachineConfigurationHistoryEntity>)_machineConfigurationHistoryRepository).AfterSave =
            ((GenericRepository<MachineEntity>)_machineRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _mapper = mapper;
            _logger = logger;
            _storageManager = storageManager;
        }

        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModel> Create(MachineModel model)
        {
            var entity = _mapper.Map<MachineEntity>(model);

            //Duplicates on S/N must not be allowed.
            var serialNumberExist = _machineRepository.GetFirstOrDefault(x => x.SerialNumber.Equals(model.SerialNumber));

            if (serialNumberExist != null) return null;

            using (var trans = _machineRepository.GetTransaction())
            {
                try
                {
                    _machineRepository.Insert(entity);
                    _machineRepository.SaveChanges(UserName);
                    model.Id = entity.Id;

                    // Insert log in machine configuration history
                    if (model.ConfigId != null)
                    {
                        _machineConfigurationHistoryRepository.Insert(new MachineConfigurationHistoryEntity
                        {
                            MachineId = entity.Id,
                            MachineConfigurationId = entity.ConfigId.Value
                        });
                        _machineConfigurationHistoryRepository.SaveChanges(UserName);
                    }

                    // Add machine images
                    AddMachineImages(model);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Log error message
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    // Rethrow exception
                    throw;
                }
            }

            return ToModel(entity);
        }

        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineAddBulkSNModel> CreateBulk(MachineAddBulkSNModel model)
        {
            using (var trans = _machineRepository.GetTransaction())
            {
                try
                {
                    //Get the duplicate serial numbers if exist
                    var serialNumbersExist = _machineRepository.Query(x => model.SerialNumberList.Contains(x.SerialNumber))
                                                               .Select(x => x.SerialNumber).ToList();

                    //Duplicates on S/N must not be allowed.
                    if (serialNumbersExist.Count > 0) return null;

                    foreach (var serialNumber in model.SerialNumberList)
                    { 
                        var machineModel = _mapper.Map<MachineModel>(model);

                        //Assign serial number
                        machineModel.SerialNumber = serialNumber;
                        var entity = _mapper.Map<MachineEntity>(machineModel);

                        //this avoide exception 
                        entity.Id = 0;
                       
                        _machineRepository.Insert(entity);
                        _machineRepository.SaveChanges(UserName);
                        model.Id = entity.Id;

                        // Insert log in machine configuration history
                        if (model.ConfigId != null)
                        {
                            _machineConfigurationHistoryRepository.Insert(new MachineConfigurationHistoryEntity
                            {
                                MachineId = entity.Id,
                                MachineConfigurationId = entity.ConfigId.Value
                            });
                            _machineConfigurationHistoryRepository.SaveChanges(UserName);
                        }

                        // Add machine images
                        AddMachineImages(model);
                    }
                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Log error message
                    _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    // Rethrow exception
                    throw;
                }
            }

            return model;
        }

        /// <summary>
        /// Adds the machine images.
        /// </summary>
        /// <param name="model">The machine model.</param>
        private void AddMachineImages(MachineModel model)
        {
            // Delete existing machine images
            _machineImageRepository.Delete(x => x.MachineId == model.Id);

            // Add images
            if (model.ImagePaths != null && model.ImagePaths.Count() > 0)
            {
                foreach (var item in model.ImagePaths)
                {
                    _machineImageRepository.Insert(new MachineImageEntity
                    {
                        MachineId = model.Id,
                        FilePath = item,
                        MachineModelImageId = _storageManager.GetFileId(item)
                    });
                }
            }

            // Save changes
            _machineImageRepository.SaveChanges(UserName);
        }

        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public Shared.Models.PagedResult<MachineModel> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all machines Called with params: {QueryStringParams}", queryStringParams);
            Shared.Models.PagedResult<MachineModel> result;

            QueryResult<MachineEntity> queryResult = _machineRepository.Get(
                queryStringParams.FilterExpression,
                queryStringParams.OrderBy,
                queryStringParams.PageSize,
                queryStringParams.PageNumber,
                x => x.Config,
                x => x.Config.MachineModel.MachineFamily.Vendor,
                x => x.MachineImages);

            int total = queryResult.Count;
            IEnumerable<MachineEntity> list = queryResult.List;

            result = new Shared.Models.PagedResult<MachineModel>(
                        total,
                        queryStringParams.PageNumber,
                        list.Select(x => ToModel(x)).ToList(),
                        queryStringParams.PageSize);

            return result;
        }

        /// <summary>
        /// Gets all active.
        /// </summary>
        /// <returns>A list of entities.</returns>
        public async Task<List<MachineModel>> GetAllActive()
        {
            var model = new MachineModel();
            var result = await _machineRepository.GetAllActiveAsync(nameof(model.SerialNumber),x => x.ServicePoints);

            //Need Only those machines that are not associated with any service point.
            var modelList = result.List.Select(x =>
            {
                if (x.ServicePoints.Count is 0)
                    return _mapper.Map<MachineModel>(x);

                return null;
            }).ToList();

            modelList.RemoveAll(x => x == null);

            return modelList;
        }

        /// <summary>
        /// Converts entity to its Model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        /// <returns>The Model.</returns>
        public MachineModel ToModel(MachineEntity entity)
        {
            var model = _mapper.Map<MachineModel>(entity);
            model.ImagePaths = entity.MachineImages?.Select(x => x.FilePath).ToArray();
            return model;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModel> GetById(int id)
        {
            var query = _machineRepository.Query(x => x.Id == id)
                .Include(x => x.MachineImages)
                .Include(x => x.Config)
                .ThenInclude(x => x.MachineConfigurationPeripherals)
                .ThenInclude(x => x.Peripheral)
                .ThenInclude(x => x.PeripheralType);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return null;

            var model = ToModel(entity);

            model.Images = entity.MachineImages?.Select((x) =>
            {
                var imgModel = _mapper.Map<MachineImageModel>(x);
                imgModel.Url = _storageManager.GetFileUrl(x.FilePath);
                return imgModel;
            }).ToList();

            model.Peripherals = entity.Config?.MachineConfigurationPeripherals?
                .Select(x => _mapper.Map<PeripheralModel>(x.Peripheral))
                .ToList();

            //HubService.HubContext.Clients.All.SendCoreAsync("MachineUpdated", new object[] { model }).Wait();

            return model;
        }

        //Update
        /// <summary>
        /// Updates machine with all its related data.
        /// </summary>
        /// <param name="model">The machine model.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModel> Update(MachineModel model)
        {
            var machineEntity = _mapper.Map<MachineEntity>(model);

            //Duplicates on S/N must not be allowed.
            var serialNumberExist = _machineRepository.GetFirstOrDefault(x => x.SerialNumber.Equals(model.SerialNumber) && x.Id != model.Id);

            if (serialNumberExist != null) return null;

            using (var trans = _machineRepository.GetTransaction())
            {
                try
                {
                    // Insert machine configuration history (if configuration changed)
                    if (model.ConfigId != null)
                    {
                        var entity = _machineRepository.Query(x => x.Id == model.Id).AsNoTracking().FirstOrDefault();
                        if (entity?.ConfigId != null)
                        {
                            var machineConfigurationId = entity.ConfigId.Value;
                            if (machineConfigurationId != model.ConfigId.Value)
                            {
                                _machineConfigurationHistoryRepository.Insert(new MachineConfigurationHistoryEntity
                                {
                                    MachineId = model.Id,
                                    MachineConfigurationId = machineConfigurationId
                                });
                                _machineConfigurationHistoryRepository.SaveChanges(UserName);
                            }
                        }
                    }

                    _machineRepository.Update(machineEntity);
                    _machineRepository.SaveChanges(UserName);

                    // Updates machine images
                    AddMachineImages(model);

                    // Commit transaction
                    await trans.CommitAsync();
                }
                catch
                {
                    // Rollback transaction
                    await trans.RollbackAsync();

                    // Rethrow exception
                    throw;
                }
            }
            return ToModel(machineEntity);
        }

        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var query = _machineRepository.Query(x => x.Id == id).Include(x => x.ServicePoints);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null || entity.ServicePoints.Count > 0) return false;

            entity.IsActive = false;
            _machineRepository.SaveChanges(UserName);

            return true;
        }

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        public async Task<DeleteResponse> Delete(BulkDeleteModel model)
        {
            var query = _machineRepository.Query(x => model.Ids.Contains(x.Id)).Include(x => x.ServicePoints);

            var list = (await query.ToListAsync()).FindAll(x => x.ServicePoints.Count == 0);

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<MachineEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);
                _machineRepository.SaveChanges(UserName);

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
            var result = _machineRepository.Get(_machineRepository.Query(), filterExpression, x => x.ServicePoints);
            return MultiDelete(result.Count, result.List.FindAll(x => x.ServicePoints.Count == 0));
        }

        /// <summary>
        /// Update multiple machines.
        /// </summary>
        /// <param name="model">The bulk update model.</param>
        /// <returns>A Task.</returns>
        public async Task BulkUpdate(MachineBulkUpdateModel model)
        {
            using var trans = _machineRepository.GetTransaction();
            try
            {
                // Check if machine configuration needs to be updated
                if (model.ConfigId != null)
                {
                    var query = _machineRepository.Query(x => model.MachineIds.Contains(x.Id));
                    var list = await query.ToListAsync();

                    list.ForEach(x => x.ConfigId = model.ConfigId);

                    _machineRepository.SaveChanges(UserName);
                }

                // Commit transaction
                await trans.CommitAsync();
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // Rethrow exception
                throw;
            }
        }

        /// <summary>
        /// Update multiple machines.
        /// </summary>
        /// <param name="model">The bulk update model.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A Task.</returns>
        public async Task BulkUpdate(MachineBulkUpdateBaseModel model, string filterExpression)
        {
            _logger.LogInformation("Bulk update machines called with filter expression: {FilterExpression}", filterExpression);
            using var trans = _machineRepository.GetTransaction();
            try
            {
                // Check if machine configuration needs to be updated
                if (model.ConfigId != null)
                {
                    var query = _machineRepository.Query().Where(filterExpression);
                    var list = await query.ToListAsync();

                    list.ForEach(x => x.ConfigId = model.ConfigId);

                    _machineRepository.SaveChanges(UserName);
                }

                // Commit transaction
                await trans.CommitAsync();
            }
            catch (Exception e)
            {
                // Rollback transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // Rethrow exception
                throw;
            }
        }

        /// <summary>
        /// Gets the machine image paths.
        /// </summary>
        /// <param name="id">The machine id.</param>
        /// <returns>Machine image paths.</returns>
        public async Task<IEnumerable<string>> GetImagePaths(int id)
        {
            var miQuery = _machineImageRepository.Query(x => x.MachineId == id);
            var miList = await miQuery.ToListAsync();
            return miList.Select(x => x.FilePath).ToList();
        }

        /// <summary>
        /// Gets all the image urls.
        /// </summary>
        /// <param name="id">The machine id.</param>
        /// <returns>A Task.</returns>
        public async Task<List<MachineImageModel>> GetAllImages(int id)
        {
            var miQuery = _machineImageRepository.Query(x => x.MachineId == id);
            var miList = await miQuery.ToListAsync();
            return miList.Select((x) =>
            {
                var model = _mapper.Map<MachineImageModel>(x);
                model.Url = _storageManager.GetFileUrl(x.FilePath);
                return model;
            }).ToList();
        }
    }
}
