using AutoMapper;
using CF.Auth.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Models.Privileges;
using CF.Shared.Mvc.Resources;
using CF.Shared.Services.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.ColPreference.Impl
{
    /// <summary>
    /// The Column Preference service implementation
    /// </summary>
    public class ColPreferenceService : BaseService, IColPreferenceService
    {
        private readonly IRepository<ColumnPreferenceEntity> _columnRepository;
        private readonly IRepository<FilterPreferenceEntity> _filterPreferenceRepository;
        private readonly ILogger<ColPreferenceService> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColPreferenceService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="sender">The Event Sender.</param>
        /// <param name="logger"></param>
        /// <param name="httpContext">Current HTTP Context</param>
        public ColPreferenceService(CFDbContext context, IEventSender sender,
                                        ILogger<ColPreferenceService> logger,
                                        IHttpContextAccessor httpContext) : base(httpContext)
        {
            _columnRepository = new GenericRepository<ColumnPreferenceEntity>(context);
            _filterPreferenceRepository = new GenericRepository<FilterPreferenceEntity>(context);

            ((GenericRepository<ColumnPreferenceEntity>)_columnRepository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _logger = logger;
        }

        /// <summary>
        /// Post Visibility.
        /// </summary>
        /// <param name="userId">The id of the user for which column visibility is being set.</param>
        /// <param name="model">The screen column model.</param>
        /// <returns>A success or failure message.</returns>
        public string PostVisibility(int userId, ColumnsModel model)
        {
            // Get existing columns data against screen.
            var query = _columnRepository.Query(x => x.UserId == model.UserId && x.ScreenId == model.ScreenId,
                x => x.OrderBy(x => x.Id));
            var result = _columnRepository.Get(query);

            using (var trans = _columnRepository.GetTransaction())
            {
                try
                {
                    foreach (var item in model.ColumnNames)
                    {
                        var pref = result.List.Find(x => x.ColumnName.ToUpper() == item.ToUpper());
                        if (pref != null)
                        {
                            result.List.Remove(pref);
                        }
                        else
                        {
                            pref = new ColumnPreferenceEntity
                            {
                                UserId = userId,
                                ScreenId = model.ScreenId,
                                ColumnName = item,
                            };
                            _columnRepository.Insert(pref);
                        }
                    }

                    // Remove remaining columns
                    foreach (var col in result.List)
                        _columnRepository.Delete(col.Id, false);

                    // Save changes
                    _columnRepository.SaveChanges(UserName);

                    var entity = _filterPreferenceRepository.Query(x => x.UserId == model.UserId && x.ScreenId == model.ScreenId).FirstOrDefault();

                    // Add screen in user screen preferences
                    if (entity == null)
                    {
                        entity = new FilterPreferenceEntity
                        {
                            UserId = model.UserId,
                            ScreenId = model.ScreenId,
                            FilterType = model.FilterType
                        };
                        _filterPreferenceRepository.Insert(entity);
                    }
                    else
                        entity.FilterType = model.FilterType;

                    _filterPreferenceRepository.SaveChanges(UserName);

                    // Commit transaction
                    trans.CommitAsync();

                    return MsgKeys.CreatedSuccessfully;
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    trans.RollbackAsync();

                    // Show Error message
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    throw;
                }
            }
        }

        /// <summary>
        /// Updates ordering of screen columns.
        /// This call will remove all the columns, except columns in the list by setting their order w.r.t. order in list.
        /// </summary>
        /// <param name="model">The screen column model.</param>
        /// <returns>A success or failure message.</returns>
        public string PostOrdering(ColumnsModel model)
        {
            var query = _columnRepository.Query(x => x.UserId == model.UserId && x.ScreenId == model.ScreenId,
                x => x.OrderBy(x => x.Id));

            var result = _columnRepository.Get(query);
            using (var trans = _columnRepository.GetTransaction())
            {
                try
                {
                    var index = 0;
                    foreach (var pref in result.List)
                    {
                        if (index == model.ColumnNames.Count) break;

                        pref.ColumnName = model.ColumnNames[index];
                        _columnRepository.Update(pref);

                        index++;
                    }

                    // Remove remaining columns
                    for (int i = index; i < result.Count; i++)
                        _columnRepository.Delete(result.List[i].Id, false);

                    // Save changes
                    _columnRepository.SaveChanges(UserName);

                    // Commit transaction
                    trans.CommitAsync();

                    return MsgKeys.CreatedSuccessfully;
                }
                catch (Exception e)
                {
                    // Rollback transaction
                    trans.RollbackAsync();

                    // Log error
                   _logger.LogError(e, "{Message}: {Exception}", e.Message, e.ToString());

                    // Throws the exception
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets all screen columns of the specified user, in the order, in which they were set by the user.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>List of columns in user defined order.</returns>
        public List<ColumnsModel> GetVisible(int userId)
        {
            var query = _columnRepository.Query(x => x.UserId == userId, x => x.OrderBy(x => x.ScreenId).ThenBy(x => x.Id));
            var result = _columnRepository.Get(query);

            var list = new List<ColumnsModel>();
            ColumnsModel model = null;
            foreach (var item in result.List)
            {
                if (model == null || model.ScreenId != item.ScreenId)
                {
                    model = new ColumnsModel()
                    {
                        UserId = userId,
                        ScreenId = item.ScreenId,
                    };
                    list.Add(model);
                }
                model.AddColumnName(item.ColumnName);
            }
            return list;
        }

        /// <summary>
        /// Gets all screen columns of the specified user of the specified screen, in the order, in which they were set by the user.
        /// </summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="screenId">The id of the screen.</param>
        /// <returns>List of columns in user defined order.</returns>
        public ColumnsModel GetVisible(int userId, int screenId)
        {
            var query = _columnRepository.Query(x => x.UserId == userId && x.ScreenId == screenId, x => x.OrderBy(x => x.Id));
            var result = _columnRepository.Get(query);

            var columns = new ColumnsModel
            {
                UserId = userId,
                ScreenId = screenId,
                ColumnNames = result.List.Select(x => x.ColumnName).ToList()
            };

            return columns;
        }
    }
}
