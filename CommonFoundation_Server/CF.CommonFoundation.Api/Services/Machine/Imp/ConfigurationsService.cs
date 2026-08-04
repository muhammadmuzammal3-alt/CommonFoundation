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
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services
{
    /// <summary>
    /// The configurations service.
    /// </summary>
    public class ConfigurationsService : BaseService, IConfigurationsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger _logger;
        private readonly IStorageManager _storageManager;
        private readonly IRepository<MachineConfigurationEntity> _repository;
        private readonly IRepository<MachineEntity> _machineRepository;
        private readonly IRepository<MachineModelImageEntity> _machineModelImageRepository;
        private readonly IRepository<MachineConfigurationImageEntity> _machineConfigurationImageRepository;
        private readonly IRepository<MachineImageEntity> _machineImageRepository;
        private readonly IRepository<MachineConfigurationPeripheralEntity> _machineConfigurationPeripheralRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="storageManager">The storage manager.</param>
        /// <param name="httpContext">The current Http context.</param>
        public ConfigurationsService(CFDbContext context,
            IMapper mapper,
            ILogger<ConfigurationsService> logger,
            IEventSender sender,
            IStorageManager storageManager,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<MachineConfigurationEntity>(context);
            _machineRepository = new GenericRepository<MachineEntity>(context);
            _machineModelImageRepository = new GenericRepository<MachineModelImageEntity>(context);
            _machineConfigurationImageRepository = new GenericRepository<MachineConfigurationImageEntity>(context);
            _machineImageRepository = new GenericRepository<MachineImageEntity>(context);
            _machineConfigurationPeripheralRepository = new GenericRepository<MachineConfigurationPeripheralEntity>(context);

            ((GenericRepository<MachineConfigurationEntity>)_repository).AfterSave =
            ((GenericRepository<MachineEntity>)_machineRepository).AfterSave =
            ((GenericRepository<MachineModelImageEntity>)_machineModelImageRepository).AfterSave =
            ((GenericRepository<MachineConfigurationImageEntity>)_machineConfigurationImageRepository).AfterSave =
            ((GenericRepository<MachineImageEntity>)_machineImageRepository).AfterSave =
            ((GenericRepository<MachineConfigurationPeripheralEntity>)_machineConfigurationPeripheralRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _storageManager = storageManager;
            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An PagedResult.</returns>
        public PagedResult<MachineConfigurationModel> GetAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Get all machine configurations Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<MachineConfigurationModel> result = null;
            try
            {
                QueryResult<MachineConfigurationEntity> queryResult = _repository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber,
                        x => x.MachineModel,
                        x => x.MachineConfigurationImages,
                        x => x.MachineModel.MachineFamily,
                        x => x.MachineModel.MachineFamily.Vendor);

                int total = queryResult.Count;
                IEnumerable<MachineConfigurationEntity> list = queryResult.List;

                result = new PagedResult<MachineConfigurationModel>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x => GetModel(x)).ToList(),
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
        /// Get all active.
        /// </summary>
        /// <returns>A list of MachineConfigurationModel.</returns>
        public async Task<IEnumerable<MachineConfigurationModel>> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name", x => x.MachineModel);
            return result.List.Select(x => _mapper.Map<MachineConfigurationModel>(x)).ToList();
        }

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>MachineConfigurationModel object.</returns>
        public async Task<MachineConfigurationModel> Get(int id)
        {
            var query = _repository.Query(x => x.Id == id)
                .Include(x => x.MachineConfigurationPeripherals)
                .ThenInclude(x => x.Peripheral)
                .ThenInclude(x => x.PeripheralType)
                .Include(x => x.MachineConfigurationImages);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null) return null;

            var model = GetModel(entity);

            model.Peripherals = entity.MachineConfigurationPeripherals.Select(
                x => _mapper.Map<PeripheralModel>(x.Peripheral)).ToList();

            model.Images = entity.MachineConfigurationImages.Select((x) =>
                {
                    var imageModel = _mapper.Map<MachineConfigurationImageModel>(x);
                    imageModel.Url = _storageManager.GetFileUrl(x.FilePath);
                    return imageModel;
                }).ToList();

            return model;
        }

        /// <summary>
        /// Converts MachineConfiguration to MachineConfigurationModel.
        /// </summary>
        /// <param name="entity">The MachineConfiguration entity.</param>
        /// <returns>A MachineConfigurationModel.</returns>
        private MachineConfigurationModel GetModel(MachineConfigurationEntity entity)
        {
            var model = _mapper.Map<MachineConfigurationModel>(entity);
            model.ImagePaths = entity.MachineConfigurationImages?.Select(x => x.FilePath).ToArray();
            return model;
        }

        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>MachineConfigurationModel object.</returns>
        public async Task<MachineConfigurationModel> Post(MachineConfigurationModel model)
        {
            var entity = _mapper.Map<MachineConfigurationEntity>(model);
            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    _repository.Insert(entity);
                    _repository.SaveChanges(UserName);

                    // Insert images
                    AddImages(model.ImagePaths, entity.Id);

                    // Insert peripherals
                    AddPeripherals(model.PeripheralIds, entity.Id);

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

            _logger.LogInformation("Machine Configuration inserted with id: {MachineConfigurationEntityId}", entity.Id);

            return GetModel(entity);
        }

        /// <summary>
        /// Adds the peripherals to machine configuration.
        /// </summary>
        /// <param name="peripheralIds">The peripheral ids.</param>
        /// <param name="machineConfigurationId">The machine configuration id.</param>
        private void AddPeripherals(int[] peripheralIds, int machineConfigurationId)
        {
            if (peripheralIds != null && peripheralIds.Count() > 0)
            {
                foreach (var item in peripheralIds)
                {
                    _machineConfigurationPeripheralRepository.Insert(new MachineConfigurationPeripheralEntity
                    {
                        PeripheralId = item,
                        MachineConfigurationId = machineConfigurationId
                    });
                }
                _machineConfigurationPeripheralRepository.SaveChanges(UserName);
            }
        }

        /// <summary>
        /// Adds the images to machine configuration.
        /// </summary>
        /// <param name="imagePaths">The image paths required to be added.</param>
        /// <param name="machineConfigurationId">The machine configuration id.</param>
        private void AddImages(string[] imagePaths, int machineConfigurationId)
        {
            if (imagePaths != null && imagePaths.Count() > 0)
            {
                foreach (var item in imagePaths)
                {
                    _machineConfigurationImageRepository.Insert(new MachineConfigurationImageEntity
                    {
                        MachineConfigurationId = machineConfigurationId,
                        FilePath = item,
                        MachineModelImageId = _storageManager.GetFileId(item)
                    });
                }
                _machineConfigurationImageRepository.SaveChanges(UserName);
            }
        }

        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>MachineConfigurationModel object.</returns>
        public async Task<MachineConfigurationModel> Put(int id, MachineConfigurationModel model)
        {
            var entity = _mapper.Map<MachineConfigurationEntity>(model);
            using (var trans = _repository.GetTransaction())
            {
                try
                {
                    _repository.Update(entity);
                    _repository.SaveChanges(UserName);

                    // Delete existing machine configuration images
                    _machineConfigurationImageRepository.Delete(x => x.MachineConfigurationId == id);
                    _machineConfigurationImageRepository.SaveChanges(UserName);

                    // Insert images
                    AddImages(model.ImagePaths, id);

                    // Update machine images w.r.t. configuration
                    await UpdateMachineImages(id);

                    // Delete existing machine configuration peripherals
                    _machineConfigurationPeripheralRepository.Delete(x => x.MachineConfigurationId == id);
                    _machineConfigurationPeripheralRepository.SaveChanges(UserName);

                    // Insert peripherals
                    AddPeripherals(model.PeripheralIds, id);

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
            _logger.LogInformation("Machine Configuration updated with id: {MachineConfigurationEntityId}", entity.Id);

            return GetModel(entity);
        }

        /// <summary>
        /// Updates the machine images w.r.t. machine configuration images.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        private async Task UpdateMachineImages(int id)
        {
            var query = _machineConfigurationImageRepository.Query(x => x.MachineConfigurationId == id)
                .Select(x => x.MachineModelImageId);

            var machineQuery = _machineRepository.Query(x => x.ConfigId == id)
                .Select(x => x.Id);

            var machineImagesQuery = _machineImageRepository.Query(
                x => machineQuery.Contains(x.MachineId) && !query.Contains(x.MachineModelImageId))
                .Select(x => x.Id);

            var ids = await machineImagesQuery.ToListAsync();

            _machineImageRepository.Delete(ids.ToArray(), false);
            _machineImageRepository.SaveChanges(UserName);
        }

        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A boolean indicating success or failure.</returns>
        public async Task<bool> Delete(int id)
        {
            var machineQuery = _machineRepository.Query(x => x.ConfigId == id);
            var machine = await machineQuery.FirstOrDefaultAsync();
            if (machine != null) return false;

            _repository.Delete(id);
            _repository.SaveChanges(UserName);

            return true;
        }

        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>A delete response object.</returns>
        public async Task<DeleteResponse> BulkDelete(BulkDeleteModel model)
        {
            var machineQuery = _machineRepository.Query().Select(x => x.ConfigId);

            var query = _repository.Query(x => model.Ids.Contains(x.Id)
                && !machineQuery.Contains(x.Id));

            var list = await query.ToListAsync();

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A delete response object.</returns>
        public DeleteResponse DeleteAll(QueryStringParams? queryStringParams)
        {
            _logger.LogInformation("Delete all machine configurations called with params: {QueryStringParams}", queryStringParams);

            var machineQuery = _machineRepository.Query().Select(x => x.ConfigId);

            var query = _repository.Query(x => !machineQuery.Contains(x.Id));

            var total = _repository.Get(queryStringParams.FilterExpression).Count;

            var result = _repository.Get(query,
                queryStringParams.FilterExpression);

            return MultiDelete(total, result.List);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>A delete response object.</returns>
        private DeleteResponse MultiDelete(int total, List<MachineConfigurationEntity> list)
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
        /// Gets the file url.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>A file url string.</returns>
        public string GetFileUrl(string path)
        {
            return _storageManager.GetFileUrl(path);
        }

        /// <summary>
        /// Gets the machine configuration peripherals.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        public async Task<IEnumerable<PeripheralModel>> GetPeripherals(int id)
        {
            var mcpQuery = _machineConfigurationPeripheralRepository
                .Query(x => x.MachineConfigurationId == id)
                .Include(x => x.Peripheral)
                .ThenInclude(x => x.PeripheralType);
            var mcpList = await mcpQuery.ToListAsync();
            return mcpList.Select(x => _mapper.Map<PeripheralModel>(x.Peripheral)).ToList();
        }

        /// <summary>
        /// Gets the machine configuration image paths.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        public async Task<IEnumerable<string>> GetImagePaths(int id)
        {
            var mciQuery = _machineConfigurationImageRepository.Query(x => x.MachineConfigurationId == id);
            var mciList = await mciQuery.ToListAsync();
            return mciList.Select(x => x.FilePath).ToList();
        }

        /// <summary>
        /// Gets all image urls.
        /// </summary>
        /// <param name="id">The machine configuration id.</param>
        /// <returns>A Task.</returns>
        public async Task<List<MachineConfigurationImageModel>> GetAllImages(int id)
        {
            var mciQuery = _machineConfigurationImageRepository.Query(x => x.MachineConfigurationId == id);
            var mciList = await mciQuery.ToListAsync();
            return mciList.Select((x) =>
            {
                var model = _mapper.Map<MachineConfigurationImageModel>(x);
                model.Url = _storageManager.GetFileUrl(x.FilePath);
                return model;
            }).ToList();
        }
    }
}
