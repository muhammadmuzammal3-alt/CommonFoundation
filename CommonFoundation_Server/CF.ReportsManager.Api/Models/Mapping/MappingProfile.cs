using AutoMapper;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Entities.AppContainer;

namespace CF.ReportsManager.Api.Models.Mapping
{
    /// <summary>
    /// The mapping profile.
    /// </summary>
    public class MappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MappingProfile"/> class.
        /// </summary>
        public MappingProfile()
        {
            CreateMap<RolesReportModel, RolesReportEntity>();
            CreateMap<RolesReportEntity, RolesReportModel>();

            CreateMap<ReportEntity, ReportsModel>();
            CreateMap<ReportsModel, ReportEntity>();

            CreateMap<ReportEntity, AdminReportsModel>();
            CreateMap<AdminReportsModel, ReportEntity>();

            CreateMap<ApplicationEntity, ApplicationModel>();
            CreateMap<ApplicationModel, ApplicationEntity>();

            CreateMap<ReportsModel, AdminReportsModel>();
            CreateMap<AdminReportsModel, ReportsModel>();

            CreateMap<ApplicationsReportModel, ApplicationReportEntity>();
            CreateMap<ApplicationReportEntity, ApplicationsReportModel>();

            CreateMap<ApplicationsReportModel, ApplicationModel>();
            CreateMap<ApplicationModel, ApplicationsReportModel>();

            CreateMap<RolesModel, RoleEntity>();
            CreateMap<RoleEntity, RolesModel>();

            CreateMap<ReportTypesModel, ReportTypeEntity>();
            CreateMap<ReportTypeEntity, ReportTypesModel>();
        }
    }
}
