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
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Machine
{
    /// <summary>
    /// The machine model image service.
    /// </summary>
    public class MachineModelImagesService : BaseService, IMachineModelImagesService
    {
        /// <summary>
        /// The path where files for the repository will be stored.
        /// </summary>
        const string PATH_NAME = "MachineModels";

        private readonly ILogger _logger;
        private readonly IMapper _mapper;
        private readonly IStorageManager _storageManager;
        private readonly IRepository<MachineModelImageEntity> _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="MachineModelImagesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="storageManager">The storage manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="httpContext"></param>
        public MachineModelImagesService(CFDbContext context,
            IMapper mapper,
            IEventSender sender,
            IStorageManager storageManager,
            ILogger<MachineModelImagesService> logger,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _repository = new GenericRepository<MachineModelImageEntity>(context);

            ((GenericRepository<MachineModelImageEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _storageManager = storageManager;
            _mapper = mapper;
            _logger = logger;
        }


        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModelImageModel> GetById(int id)
        {
            var entity = await _repository.GetById(id);
            if (entity != null)
            {
                var model = _mapper.Map<MachineModelImageModel>(entity);

                // build image url
                model.Url = _storageManager.GetFileUrl(entity.FilePath);
                return model;
            }
            return null;
        }


        /// <summary>
        /// Gets all the machine model images of machine model id.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <returns>A Task.</returns>
        public async Task<List<MachineModelImageModel>> GetAll(int machineModelId)
        {
            var q = _repository.Query(x => x.MachineModelId == machineModelId && x.IsActive == true);
            var list = await q.ToListAsync();
            var modelList = new List<MachineModelImageModel>();

            if (list != null && list.Count > 0)
            {
                modelList = list.Select(x =>
                {
                    var model = _mapper.Map<MachineModelImageModel>(x);
                    model.Url = _storageManager.GetFileUrl(x.FilePath);
                    return model;
                }).ToList();
            }

            return modelList;
        }


        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="machineModelId"></param>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModelImageModel> Create(int machineModelId, [FromForm] FileModel model)
        {

            await using (var trans = _repository.GetTransaction())
            {
                // File storage result
                bool fileSaved = false;

                // file path
                string path = string.Empty;

                try
                {
                    var entity = new MachineModelImageEntity() { MachineModelId = machineModelId };
                    _repository.Insert(entity);
                    _repository.SaveChanges(UserName);

                    // Build file path
                    path = $"{PATH_NAME}/{entity.Id}{Path.GetExtension(model.File.FileName)}";

                    // Save image in database
                    await using (var stream = new MemoryStream())
                    {
                        await model.File.CopyToAsync(stream);
                        fileSaved = await _storageManager.StoreFile(path, stream);
                    }

                    if (fileSaved)
                    {
                        // update image file name and path
                        entity.FilePath = path;

                        // update entity
                        _repository.Update(entity);
                        _repository.SaveChanges(UserName);

                        // Commit Transaction
                        await trans.CommitAsync();

                        var imageModel = _mapper.Map<MachineModelImageModel>(entity);
                        imageModel.Url = _storageManager.GetFileUrl(entity.FilePath);

                        return imageModel;
                    }
                }
                catch (Exception e)
                {
                    // If transaction is not successfull remove file from storage.
                    if (fileSaved)
                    {
                        await _storageManager.RemoveFile(path);
                    }

                    // Rollback Transaction
                    await trans.RollbackAsync();

                    // Log error message
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    throw;
                }
            }

            return null;
        }

        //Update
        /// <summary>
        /// Updates the machine model image entity.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="model">The File model.</param>
        /// <returns>A Task.</returns>
        public async Task<MachineModelImageModel> Update(int id, [FromForm] FileModel model)
        {

            await using (var trans = _repository.GetTransaction())
            {
                try
                {
                    var entity = await _repository.GetById(id);

                    // Build file path
                    string path = $"{PATH_NAME}/{entity.Id}{Path.GetExtension(model.File.FileName)}";

                    // File storage result
                    bool fileSaved = false;

                    // Save image in database
                    await using (var stream = new MemoryStream())
                    {
                        await model.File.CopyToAsync(stream);

                        // Save new file
                        fileSaved = await _storageManager.StoreFile(path, stream);
                    }

                    if (fileSaved)
                    {
                        // remove previous file if paths are different
                        if (string.Compare(path, entity.FilePath, true) != 0)
                        {
                            await _storageManager.RemoveFile(entity.FilePath);
                        }

                        // update image file name and path
                        entity.FilePath = path;

                        // update entity
                        _repository.Update(entity);
                        _repository.SaveChanges(UserName);

                        // Commit Transaction
                        await trans.CommitAsync();

                        var imageModel = _mapper.Map<MachineModelImageModel>(entity);
                        imageModel.Url = _storageManager.GetFileUrl(entity.FilePath);

                        return imageModel;
                    }
                    else
                    {
                        // Rollback Transaction
                        await trans.RollbackAsync();
                    }
                }
                catch (Exception e)
                {
                    // Rollback Transaction
                    await trans.RollbackAsync();

                    // Log error message
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
                    throw;
                }
            }

            return null;
        }

        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {

            var query = _repository.Query(x => x.Id == id).Include(x => x.MachineConfigurationImages);

            var entity = await query.AsNoTracking().FirstOrDefaultAsync();
            if (entity == null || entity.MachineConfigurationImages.Count > 0) return false;

            await using var trans = _repository.GetTransaction();
            try
            {
                _repository.Delete(id, false);
                _repository.SaveChanges(UserName);

                await _storageManager.RemoveFile(entity.FilePath);

                // Commit Transaction
                await trans.CommitAsync();
            }
            catch (Exception e)
            {
                // Rollback Transaction
                await trans.RollbackAsync();

                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());
            }
            return true;
        }

    }
}