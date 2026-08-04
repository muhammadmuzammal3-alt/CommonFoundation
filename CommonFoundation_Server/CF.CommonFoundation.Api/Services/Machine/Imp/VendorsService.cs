using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models;
using CF.Shared.Models.Models.Base;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Machine.Imp
{
    /// <summary>
    /// Vendors Service
    /// </summary>
    public class VendorsService : BaseService, IVendorsService
    {
        private readonly IMapper _mapper;
        private readonly ILogger<VendorsService> _logger;
        private readonly IRepository<VendorEntity> _vendorRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="VendorsService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sender">The sender.</param>
        /// <param name="httpContext"></param>
        public VendorsService(CFDbContext context,
            IMapper mapper,
            ILogger<VendorsService> logger,
            IEventSender sender,
            IHttpContextAccessor httpContext) : base(httpContext)
        {
            _vendorRepository = new GenericRepository<VendorEntity>(context);

            ((GenericRepository<VendorEntity>)_vendorRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
            _mapper = mapper;
        }


        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public Shared.Models.PagedResult<IdCodeIntNameModelBase> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get all peripheral types Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<IdCodeIntNameModelBase> result = null;
            try
            {
                QueryResult<VendorEntity> queryResult = _vendorRepository.Get(
                        queryStringParams.FilterExpression,
                        queryStringParams.OrderBy,
                        queryStringParams.PageSize,
                        queryStringParams.PageNumber);

                int total = queryResult.Count;
                IEnumerable<VendorEntity> list = queryResult.List;

                result = new PagedResult<IdCodeIntNameModelBase>(
                         total,
                         queryStringParams.PageNumber,
                         list.Select(x =>
                         {
                             var model = _mapper.Map<IdCodeIntNameModelBase>(x);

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
        public async Task<List<IdCodeIntNameModelBase>> GetAllActive()
        {
            var result = await _vendorRepository.GetAllActiveAsync("Name");
            var modelList = result.List.Select(x => _mapper.Map<IdCodeIntNameModelBase>(x)).ToList();

            return modelList;
        }

        /// <summary>
        /// Gets the entity by its id.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<IdCodeIntNameModelBase> GetById(int id)
        {
            var entity = await _vendorRepository.GetById(id);
            if (entity == null) return null;

            var model = _mapper.Map<IdCodeIntNameModelBase>(entity);

            return model;
        }

        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>A Task.</returns>
        public async Task<IdCodeIntNameModelBase> Create(IdCodeIntNameModelBase model)
        {
            var entity = _mapper.Map<VendorEntity>(model);

            //Check peripheral code is duplicate or Not
            var duplicateCodeExist = _vendorRepository.GetFirstOrDefault(x => x.Code.Equals(model.Code));

            //If duplicate code exist then return
            if (duplicateCodeExist != null) return null;

            _vendorRepository.Insert(entity);
            _vendorRepository.SaveChanges(UserName);

            _logger.LogInformation("Vendor inserted with id: {VendorEntityId}", entity.Id);
            await Task.CompletedTask;
            return _mapper.Map<IdCodeIntNameModelBase>(entity);
        }

        //Update
        /// <summary>
        /// Updates peripheral type.
        /// </summary>
        /// <param name="model">The PeripheralsTypeModel.</param>
        /// <returns>A Task.</returns>
        public async Task<IdCodeIntNameModelBase> Update(IdCodeIntNameModelBase model)
        {

            var checkDefault = _vendorRepository.Query(x => x.Id == model.Id).AsNoTracking().FirstOrDefault();
            if (checkDefault.Code.Equals("0001")) return null;

            var entity = _mapper.Map<VendorEntity>(model);

            //Check peripheral code is duplicate or Not
            var duplicateCodeExist = _vendorRepository.GetFirstOrDefault(x => x.Code.Equals(model.Code) && x.Id != model.Id);

            //If duplicate code exist then return
            if (duplicateCodeExist != null || model.Code.Equals("0001")) return null;

            _vendorRepository.Update(entity);
            _vendorRepository.SaveChanges(UserName);

            _logger.LogInformation("Vendor updated with id: {VendorEntityId}", entity.Id);

            return _mapper.Map<IdCodeIntNameModelBase>(await _vendorRepository.GetById(model.Id));
        }

        //Delete
        /// <summary>
        /// Deletes the entity by its id.
        /// </summary>
        /// <param name="id">The id.</param>
        public async Task<bool> Delete(int id)
        {
            var query = _vendorRepository.Query(x => x.Id == id);

            var entity = await query.FirstOrDefaultAsync();
            if (entity == null || entity.Code.Equals("0001") || entity.MachineFamilies.Count == 0) return false;

            entity.IsActive = false;
            _vendorRepository.SaveChanges(UserName);

            return true;
        }

        /// <summary>
        /// Deletes multiple entities by its ids.
        /// </summary>
        /// <param name="model">The model.</param>
        public async Task<DeleteResponse> Delete(BulkDeleteModel model)
        {
            var query = _vendorRepository.Query(x => model.Ids.Contains(x.Id)).Include(x => x.MachineFamilies);

            var list = (await query.ToListAsync()).FindAll(x => !x.Code.Equals("0001") && x.MachineFamilies.Count == 0);

            return MultiDelete(model.Ids.Count(), list);
        }

        /// <summary>
        /// Gets the delete response.
        /// </summary>
        /// <param name="total">The total items required to be deleted.</param>
        /// <param name="list">The list of items to be deleted.</param>
        /// <returns>An IActionResult.</returns>
        private DeleteResponse MultiDelete(int total, List<VendorEntity> list)
        {
            if (list.Count > 0)
            {
                list.ForEach(x => x.IsActive = false);
                _vendorRepository.SaveChanges(UserName);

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
            var result = _vendorRepository.Get(_vendorRepository.Query(), filterExpression, x => x.MachineFamilies);
            return MultiDelete(result.Count, result.List.FindAll(x => !x.Code.Equals("0001") && x.MachineFamilies.Count == 0));
        }
    }
}
