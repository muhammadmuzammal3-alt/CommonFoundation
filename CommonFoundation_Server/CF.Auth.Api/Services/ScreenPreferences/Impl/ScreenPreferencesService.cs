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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.impl
{
    /// <summary>
    /// The Screen Preferences service implementation
    /// </summary>
    public class ScreenPreferencesService : BaseService, IScreenPreferencesService
    {
        private readonly IRepository<UserScreenPreferenceEntity> _repository;
        private readonly IRepository<UserScreenPageSizePreferenceEntity> _userScreenPageSizePreferenceRepository;

        private readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScreenPreferencesService"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="httpContext"></param>
        /// <param name="sender">The Event Sender.</param>
        /// <param name="mapper">The auto mapper.</param>
        public ScreenPreferencesService(CFDbContext context, IHttpContextAccessor httpContext, IEventSender sender, IMapper mapper)
            : base(httpContext)
        {
            _repository = new GenericRepository<UserScreenPreferenceEntity>(context);
            _userScreenPageSizePreferenceRepository = new GenericRepository<UserScreenPageSizePreferenceEntity>(context);

            ((GenericRepository<UserScreenPreferenceEntity>)_repository).AfterSave = (logs) =>
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));

            _mapper = mapper;
        }

        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A Task.</returns>
        public async Task<UserScreenPreferenceModel> AddScreenPreferences(int userId, int screenId)
        {
            // check if screen is already added
            var query = _repository.Query(x => x.UserId == userId && x.ScreenId == screenId);
            var entity = await query.FirstOrDefaultAsync();

            // Add screen in user screen preferences
            if (entity == null || entity.IsActive is null or false)
            {
                if (entity == null)
                {
                    entity = new UserScreenPreferenceEntity
                    {
                        UserId = userId,
                        ScreenId = screenId,
                    };
                    _repository.Insert(entity);
                }
                else
                    entity.IsActive = true;

                _repository.SaveChanges(UserName);
            }

            // Map entity to model
            var model = _mapper.Map<UserScreenPreferenceModel>(entity);

            // Return model
            return model;
        }
        /// <summary>
        /// Gets all the preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A Task of action result.</returns>
        public async Task<IEnumerable<int>> GetAllPreferences(int userId)
        {
            var query = _repository.Query(x => x.UserId == userId && x.IsActive == true);
            var preferences = await query.ToListAsync();

            var preferencesList = preferences.Select(x => x.ScreenId).ToList();

            return preferencesList;
        }

        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <returns>A Task.</returns>
        public async Task<String> RemoveScreenPreferences(int userId, int screenId)
        {
            // check if screen is already added
            var query = _repository.Query(x => x.UserId == userId && x.ScreenId == screenId);
            var entity = await query.FirstOrDefaultAsync();

            // Add screen in user screen preferences
            if (entity != null)
            {
                entity.IsActive = false;
                _repository.SaveChanges(UserName);
            }

            // Return model
            return MsgKeys.DeletedSuccessfully;
        }

        /// <summary>
        /// Adds the screen preferences.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="screenId">The screen id.</param>
        /// <param name="pageSize"></param>
        /// <returns>A Task.</returns>
        public async Task<PageSizePreferenceModel> AddScreenPageSizePreferences(int userId, int screenId, int pageSize)
        {
            // check if screen is already added
            var query = _userScreenPageSizePreferenceRepository.Query(x => x.UserId == userId && x.ScreenId == screenId);
            var entity = await query.FirstOrDefaultAsync();

            // Add screen in user screen preferences
            if (entity == null)
            {
                entity = new UserScreenPageSizePreferenceEntity
                {
                    UserId = userId,
                    ScreenId = screenId,
                    PageSize = pageSize
                };
                _userScreenPageSizePreferenceRepository.Insert(entity);
            }
            else
                entity.PageSize = pageSize;

            _userScreenPageSizePreferenceRepository.SaveChanges(UserName);

            // Map entity to model
            var model = _mapper.Map<PageSizePreferenceModel>(entity);

            // Return model
            return model;
        }
    }
}
