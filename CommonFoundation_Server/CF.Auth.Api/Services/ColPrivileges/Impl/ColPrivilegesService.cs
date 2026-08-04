using CF.Auth.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.ColPrivileges.Impl
{
    /// <summary>
    /// The Column Privieges Service implementation
    /// </summary>
    public class ColPrivilegesService : BaseService, IColPrivilegesService
    {
        private readonly IRepository<RoleScreenColumnEntity> _roleScreenColumnRepository;
        private readonly IRepository<ScreenColumnEntity> _screenColumnRepository;
        private readonly ILogger<ColPrivilegesService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColPrivilegesService"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The event sender.</param>
        /// <param name="logger"></param>
        public ColPrivilegesService(CFDbContext context, IHttpContextAccessor httpContext,
            IEventSender sender, ILogger<ColPrivilegesService> logger) : base(httpContext)
        {
            _roleScreenColumnRepository = new GenericRepository<RoleScreenColumnEntity>(context);
            _screenColumnRepository = new GenericRepository<ScreenColumnEntity>(context);

            ((GenericRepository<RoleScreenColumnEntity>)_roleScreenColumnRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
        }

        /// <summary>
        /// Updates the column privileges.
        /// </summary>
        /// <returns>An String of action result.</returns>
        public string Post(WriteColPrivilegesModel model)
        {
            try
            {
                // Delete existing screen column privileges
                _roleScreenColumnRepository.Delete(x => x.RoleId == model.RoleId && x.ScreenColumn.ScreenId == model.ScreenId.Value);

                // Save screen column privileges
                if (model.ColumnIds != null)
                    foreach (var item in model.ColumnIds)
                        _roleScreenColumnRepository.Insert(new RoleScreenColumnEntity
                        {
                            RoleId = model.RoleId.Value,
                            ScreenColumnId = item
                        });

                // Save changes
                _roleScreenColumnRepository.SaveChanges(UserName);

                return MsgKeys.UpdatedSuccessfully;
            }
            catch (ArgumentException e)
            {
                // Log error message
               _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                throw;
            }
        }

        /// <summary>
        /// Gets the column privileges by role id and screen id.
        /// </summary>
        /// <param name="roleId">The role id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A list of column privileges.</returns>
        public async Task<IEnumerable<object>> GetByRoleAndScreenId(int roleId, int screenId)
        {
            var query = _screenColumnRepository.Query(x => x.ScreenId == screenId)
                .Include(x => x.RoleScreenColumns);

            List<ScreenColumnEntity> list = await query.ToListAsync();
            var data = list.Select((x) =>
                {
                    return new
                    {
                        ColumnId = x.Id,
                        x.ColumnName,
                        Allowed = x.RoleScreenColumns != null
                                  && x.RoleScreenColumns.FirstOrDefault(x => x.RoleId == roleId) != null
                    };
                }).ToList();

            return data;
        }
    }
}
