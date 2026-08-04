using AutoMapper;
using CF.Auth.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Shared.Models.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Services.Constants;
using CF.Shared.Services.Helpers;
using CF.Shared.Services.Localizations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.UserDetail.Impl
{
    /// <summary>
    /// UserDetail Service
    /// </summary>
    public class UserDetailService : BaseService, IUserDetailService
    {
        private readonly CFDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserDetailService> _logger;
        private readonly IConfiguration _config;

        /// <summary>
        /// UserDetailService constructor
        /// </summary>
        /// <param name="context"></param>
        /// <param name="mapper"></param>
        /// <param name="provider"></param>
        /// <param name="httpContext"></param>
        /// <param name="logger"></param>
        public UserDetailService(CFDbContext context, IMapper mapper, IServiceProvider provider, 
            IHttpContextAccessor httpContext, ILogger<UserDetailService> logger) : base(httpContext)
        {
            var scope = provider.CreateScope();
            _config = scope.ServiceProvider.GetService<IConfiguration>();
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<UserDetailModel> GetUserDetailAsync()
        {
            //Declaration
            UserDetailModel userDetail = new()
            {
                Translation = new()
                {
                    En = new(),
                    El = new(),
                    Es = new()
                }
            };

            //Getting data
            var user = await _context.Users.AsSplitQuery().Where(u => u.Id == UserId)
                                           .Include(x => x.Organization)
                                                .ThenInclude(x => x.DateFormat)
                                           .Include(x => x.Organization)
                                                .ThenInclude(x => x.ThousandSeparator)
                                           .Include(x => x.Organization)
                                                .ThenInclude(x => x.DecimalSeparator)
                                           .Include(x => x.Preferences)
                                           .Include(a => a.UserRoles)
                                           .ThenInclude(ar => ar.Role)
                                           .ThenInclude(t => t.RolesReport)
                                           .ThenInclude(s => s.Report)
                                           .ThenInclude(d => d.ApplicationsReport)
                                           .ThenInclude(c => c.Application)
                                           .FirstOrDefaultAsync();

            if (user is null) return null;

            userDetail.Translation = await GetTranslationsAsync();

            foreach (var usrRole in user.UserRoles)
            {
                // Add reports
                foreach (var usrReport in usrRole.Role.RolesReport)
                {
                    var reportList = (from ApplicationReportEntity element in usrReport.Report.ApplicationsReport
                                      where element.Report.IsActive == true && element.Report.IsActivated == true
                                      select Build(element)).ToList();

                    if (reportList.Count != 0)
                    {
                        userDetail.Reports.AddRange(reportList);
                    }
                }
            }

            //Add date formate
            userDetail.DateFormat = _mapper.Map<DateFormatModel>(user?.Organization?.DateFormat);

            //Add thousand separator
            userDetail.ThousandSeparator = _mapper.Map<ThousandSeparatorModel>(user?.Organization?.ThousandSeparator);

            //Add thousand separator
            userDetail.DecimalSeparator = _mapper.Map<ThousandSeparatorModel>(user?.Organization?.DecimalSeparator);

            //Add prefrences
            userDetail.Preferences = _mapper.Map<UserPreferencesModel>(user?.Preferences);

            //Update prefrences if null
            if (userDetail.Preferences == null) userDetail.Preferences = new();

            return userDetail;
        }

        /// <summary>
        /// Builds AdminReportsModel from RolesReportEntity object.
        /// </summary>
        /// <param name="element">The AdminReportsModel Model to build from.</param>
        /// <returns>Created AdminReportsModel object</returns>
        public AdminReportsModel Build(ApplicationReportEntity element)
        {
            return new AdminReportsModel()
            {
                ReportName = element.Report.ReportName,
                ReportAccessor = element.ReportId,
                ApplicationId = element.ApplicationId,
                ReportMenuName = element.Report.ReportMenuName,
            };
        }

        /// <summary>
        /// Get Translations Async
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public async Task<TranslationViewModel> GetTranslationsViewAsync()
        {
            TranslationViewModel model = new();
            PasswordAuthentication PasswordAuthentication = _config.GetSection(nameof(PasswordAuthentication)).Get<PasswordAuthentication>();

            model.Translations = await GetTranslationsAsync();

            model.IsView = PasswordAuthentication.IsView;

            return model;
        }

        /// <summary>
        /// Get Translations Async
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.NotImplementedException"></exception>
        public async Task<TranslationModelBase> GetTranslationsAsync()
        {
            TranslationModelBase translation = new()
            {
                En = new(),
                El = new(),
                Es = new()
            };

            //Getting translation data
            var allTranslations = await _context.Localization.ToListAsync();

            var uniqueList = allTranslations.Where(x => x.Key != null).Select(x => x.Key).Distinct();

            var english = new Dictionary<string, string>();
            var greek = new Dictionary<string, string>();
            var spanish = new Dictionary<string, string>();

            foreach (var item in uniqueList)
            {
                var value = allTranslations.FirstOrDefault(x => x.Key == item && x.English != null)?.English ?? item;
                english.Add(item, value);

                greek.Add(item, allTranslations.FirstOrDefault(x => x.Key == item && !string.IsNullOrWhiteSpace(x.Greek))?.Greek ?? value);

                spanish.Add(item, allTranslations.FirstOrDefault(x => x.Key == item && !string.IsNullOrWhiteSpace(x.Spanish))?.Spanish ?? value);
            }

            //English translation
            translation.En.Common = english;

            //Greek translation
            translation.El.Common = greek;

            //Spanish translation
            translation.Es.Common = spanish;

            return translation;
        }
    }

}
