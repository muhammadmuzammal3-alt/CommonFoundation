using AutoMapper;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Entities.AppContainer;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Models.Privileges;
using CF.Shared.Models.Privileges.AppContainer;

namespace CF.Auth.Api.Models.Mapping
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
            // Add as many of these lines as you need to map your objects
            CreateMap<UserEntity, UserReadModel>();
            CreateMap<UserReadModel, UserEntity>()
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.UserType, opt => opt.Ignore());

            CreateMap<RoleEntity, RoleBaseModel>();
            CreateMap<RoleBaseModel, RoleEntity>();

            CreateMap<DateFormatEntity, DateFormatModel>();
            CreateMap<DateFormatModel, DateFormatEntity>();

            CreateMap<ThousandSeparatorEntity, ThousandSeparatorModel>();
            CreateMap<ThousandSeparatorModel, ThousandSeparatorEntity>();

            CreateMap<RoleEntity, RolePaginationModel>();
            CreateMap<RolePaginationModel, RoleEntity>();

            CreateMap<RoleEntity, RoleModel>();
            CreateMap<RoleModel, RoleEntity>();

            CreateMap<UserEntity, UserReadPrivilegesModel>();
            CreateMap<UserReadPrivilegesModel, UserEntity>()
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.UserType, opt => opt.Ignore());

            CreateMap<ScreenEntity, ScreensModel>();
            CreateMap<ScreensModel, ScreenEntity>()
                .ForMember(dest => dest.Localizations, opt => opt.Ignore());

            CreateMap<ScreenElementEntity, ScreenElementModel>();
            CreateMap<ScreenElementModel, ScreenElementEntity>()
                .ForMember(dest => dest.Screen, opt => opt.Ignore());

            CreateMap<RoleScreenEntity, RoleScreenModel>()
                .ForMember(dest => dest.ScreenPriviliges, opt => opt.MapFrom(src => src.Privilege));
            CreateMap<RoleScreenModel, RoleScreenEntity>()
                .ForMember(dest => dest.Privilege, opt => opt.MapFrom(src => src.ScreenPriviliges))
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Screen, opt => opt.Ignore());

            CreateMap<RoleScreenElementEntity, RoleScreenElementModel>()
                .ForMember(dest => dest.Priviliges, opt => opt.MapFrom(src => src.Privilege));
            CreateMap<RoleScreenElementModel, RoleScreenElementEntity>()
                .ForMember(dest => dest.Privilege, opt => opt.MapFrom(src => src.Priviliges))
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.ScreenElement, opt => opt.Ignore());

            CreateMap<UserPreferencesEntity, UserPreferencesModel>();
            CreateMap<UserPreferencesModel, UserPreferencesEntity>()
                .ForMember(dest => dest.User, opt => opt.Ignore());

            CreateMap<UserGroupEntity, UserGroupModel>();
            CreateMap<UserGroupModel, UserGroupEntity>();

            CreateMap<UserTypeEntity, UserTypeModel>();
            CreateMap<UserTypeModel, UserTypeEntity>();

            CreateMap<OrganizationEntity, OrganizationModel>();
            CreateMap<OrganizationModel, OrganizationEntity>()
                .ForMember(dest => dest.OrganizationType, opt => opt.Ignore());

            CreateMap<ServicePointGroupEntity, ServicePointGroupModel>();

            CreateMap<UserScreenPreferenceEntity, UserScreenPreferenceModel>();

            CreateMap<UserScreenPageSizePreferenceEntity, PageSizePreferenceModel>();

            CreateMap<ApplicationEntity, ApplicationModel>();
            CreateMap<ApplicationModel, ApplicationEntity>();

            CreateMap<ApplicationEntity, AllPrivilegesModel>();
            CreateMap<AllPrivilegesModel, ApplicationEntity>();

            CreateMap<FilterPreferenceEntity, FilterPreferenceModel>();
            CreateMap<FilterPreferenceModel, FilterPreferenceEntity>();
        }
    }
}
