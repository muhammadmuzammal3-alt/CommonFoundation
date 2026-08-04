using AutoMapper;
using CF.Audit.Api.Controllers;
using CF.Audit.Api.Database;
using CF.Audit.Api.Helpers;
using CF.Audit.Api.Models;
using CF.Core.Entities;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Shared.Models;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CF.Audit.Api.Services
{
    /// <summary>
    /// The AuditService.
    /// </summary>
    public class AuditService : BaseService, IAuditService
    {
        private readonly ILogger _logger;
        private readonly IRepository<AuditEntity> _auditRepository;
        private readonly IRepository<AuditTableEntity> _auditTableRepository;
        private readonly IRepository<AuditUserEntity> _auditUserRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditService"/> class.
        /// </summary>
        /// <param name="context">The audit database context.</param>
        /// <param name="logger">The audit controller logger.</param>
        /// <param name="httpContext"></param>
        public AuditService(AuditDbContext context, ILogger<AuditController> logger,
                            IHttpContextAccessor httpContext)
                            : base(httpContext)
        {
            _auditRepository = new GenericRepository<AuditEntity>(context);
            _auditTableRepository = new GenericRepository<AuditTableEntity>(context);
            _auditUserRepository = new GenericRepository<AuditUserEntity>(context);
            _logger = logger;
        }

        //Read
        /// <summary>
        /// Gets the paged result.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>A PagedResult.</returns>
        public PagedResult<AuditEntity> GetPagedResult(QueryStringParams queryStringParams)
        {
            _logger.LogInformation("Get Audit Called with params: {QueryStringParams}", queryStringParams);
            PagedResult<AuditEntity> result;

            try
            {
                var queryResult = _auditRepository.Get(
                   queryStringParams.FilterExpression,
                   queryStringParams.OrderBy,
                   queryStringParams.PageSize,
                   queryStringParams.PageNumber);

                int total = queryResult.Count;
                var auditList = queryResult.List;

                result = new PagedResult<AuditEntity>(
                        total,
                        queryStringParams.PageNumber,
                        auditList,
                        queryStringParams.PageSize
                    );
            }
            catch (ArgumentException e)
            {
                // Log error message
                _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                // Rethrow exception
                throw;
            }
            return result;
        }


        //Create
        /// <summary>
        /// Creates the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <returns>An ExportLogModel object.</returns>
        public ExportLogModel Create(ExportLogModel model)
        {
            var entity = AuditEntryConverter.ToAudit(UserName, model);

            _auditRepository.Insert(entity);
            _auditRepository.SaveChanges(UserName);

            AddTableAndUser(entity);

            return model;
        }

        /// <summary>
        /// AddTableAndUser
        /// </summary>
        /// <param name="entity"></param>
        public void AddTableAndUser(AuditEntity entity)
        {
            if (!_auditTableRepository.Query(x => x.TableName.Equals(entity.TableName)).Any())
            {
                _auditTableRepository.Insert(new AuditTableEntity
                {
                    TableName = entity.TableName
                });
                _auditTableRepository.SaveChanges("System");
            }
            if (!_auditUserRepository.Query(x => x.AuditUser.Equals(entity.AuditUser)).Any())
            {
                _auditUserRepository.Insert(new AuditUserEntity
                {
                    AuditUser = entity.AuditUser
                });
                _auditUserRepository.SaveChanges("System");
            }
        }


        /// <summary>
        /// Get all tables.
        /// </summary>
        /// <returns>List of tables Model</returns>
        public List<AuditTableEntity> GetTables() => _auditTableRepository.Query().ToList();

        /// <summary>
        /// Get all users.
        /// </summary>
        /// <returns>List of users Model</returns>
        public List<AuditUserEntity> GetUsers() => _auditUserRepository.Query().ToList();

    }
}
