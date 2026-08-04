using AutoMapper;
using CF.Core.Entities;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Models.Models;
using CF.Shared.Models.Models.Base;
using CF.Shared.Models.Privileges;
using CF.TotalCare.Domain.Entities;

namespace CF.Shared.Services.Models.Mapping
{
    /// <summary>
    /// The mapping profile.
    /// </summary>
    public class CommonMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommonMappingProfile"/> class.
        /// </summary>
        public CommonMappingProfile()
        {
            
            CreateMap<ServicePointActivationHistoryEntity, SPActivationHistoryModel>();
            CreateMap<SPActivationHistoryModel, ServicePointActivationHistoryEntity>()
                .ForMember(dest => dest.ServicePoint, opt => opt.Ignore());

            CreateMap<DateFormatEntity, DateFormatModel>();
            CreateMap<DateFormatModel, DateFormatEntity>();

            CreateMap<LocalizationModel, LocalizationEntity>()
                .ForMember(dest => dest.Screen, opt => opt.Ignore());
            CreateMap<LocalizationEntity, LocalizationModel>()
                .ForMember(dest => dest.English, opt => opt.MapFrom(
                    src => src.English ?? ""
                    ))
                .ForMember(dest => dest.Greek, opt => opt.MapFrom(
                    src => src.Greek ?? ""
                    ))
                .ForMember(dest => dest.Spanish, opt => opt.MapFrom(
                    src => src.Spanish ?? ""
                    ));

            CreateMap<ThousandSeparatorEntity, ThousandSeparatorModel>();
            CreateMap<ThousandSeparatorModel, ThousandSeparatorEntity>();

            CreateMap<MachineEntity, MachineModelBase>();
            CreateMap<MachineModelBase, MachineEntity>();

            CreateMap<MachineEntity, MachineModel>()
                 .ForMember(dest => dest.Config, opt => opt.MapFrom(
                    src => src.Config
                    ));
            CreateMap<MachineModel, MachineEntity>()
                .ForMember(dest => dest.Config, opt => opt.Ignore());

            CreateMap<MachineAddBulkSNModel, MachineModel>();
            CreateMap<MachineModel, MachineAddBulkSNModel>()
                .ForMember(dest => dest.Config, opt => opt.Ignore());

            CreateMap<AddressEntity, AddressModel>();
            CreateMap<AddressModel, AddressEntity>()
                .ForMember(dest => dest.City, opt => opt.Ignore());

            CreateMap<CityEntity, CityModel>();
            CreateMap<CityModel, CityEntity>()
                .ForMember(dest => dest.County, opt => opt.Ignore());

            CreateMap<CountryEntity, CountryModel>();
            CreateMap<CountryModel, CountryEntity>();

            CreateMap<WorkingScheduleEntity, WorkingScheduleModel>();
            CreateMap<WorkingScheduleModel, WorkingScheduleEntity>()
                .ForMember(dest => dest.Organization, opt => opt.Ignore());

            CreateMap<WorkingScheduleEntity, WorkingScheduleReadModel>();
            CreateMap<WorkingScheduleReadModel, WorkingScheduleEntity>();

            CreateMap<PeripheralsTypeEntity, PeripheralsTypeModel>();
            CreateMap<PeripheralsTypeModel, PeripheralsTypeEntity>();

            CreateMap<PeripheralEntity, PeripheralModel>();
            CreateMap<PeripheralModel, PeripheralEntity>()
                .ForMember(dest => dest.PeripheralType, opt => opt.Ignore());

            CreateMap<MachineFamilyEntity, MachineFamilyModel>();
            CreateMap<MachineFamilyModel, MachineFamilyEntity>()
                .ForMember(dest => dest.Vendor, opt => opt.Ignore());

            CreateMap<VendorEntity, IdCodeIntNameModelBase>();
            CreateMap<IdCodeIntNameModelBase, VendorEntity>();

            CreateMap<MachineModelEntity, MachineModelModel>();
            CreateMap<MachineModelModel, MachineModelEntity>()
                .ForMember(dest => dest.MachineFamily, opt => opt.Ignore());

            CreateMap<OrganizationEntity, OrganizationModel>();
            CreateMap<OrganizationModel, OrganizationEntity>()
                .ForMember(dest => dest.OrganizationType, opt => opt.Ignore());

            CreateMap<MachineConfigurationEntity, MachineConfigurationModel>();
            CreateMap<MachineConfigurationModel, MachineConfigurationEntity>()
                .ForMember(dest => dest.MachineModel, opt => opt.Ignore());

            CreateMap<MachineConfigurationImageEntity, MachineConfigurationImageModel>();
            CreateMap<MachineConfigurationImageModel, MachineConfigurationImageEntity>();

            CreateMap<MachineImageEntity, MachineImageModel>();
            CreateMap<MachineImageModel, MachineImageEntity>();

            CreateMap<OrganizationEntity, LocationOrganizationModel>();
            CreateMap<LocationOrganizationModel, OrganizationEntity>();

            CreateMap<ServicePointEntity, ServicePointModel>();
            CreateMap<ServicePointModel, ServicePointEntity>()
                .ForMember(dest => dest.Location, opt => opt.Ignore())
                .ForMember(dest => dest.HolidayProfile, opt => opt.Ignore())
                .ForMember(dest => dest.WorkingSchedule, opt => opt.Ignore())
                .ForMember(dest => dest.Machine, opt => opt.Ignore())
                .ForMember(dest => dest.InactivationReason, opt => opt.Ignore());

            CreateMap<ServicePointEntity, ServicePointUptimeModel>();
            CreateMap<ServicePointUptimeModel, ServicePointEntity>()
                .ForMember(dest => dest.Location, opt => opt.Ignore())
                .ForMember(dest => dest.HolidayProfile, opt => opt.Ignore())
                .ForMember(dest => dest.WorkingSchedule, opt => opt.Ignore())
                .ForMember(dest => dest.Machine, opt => opt.Ignore())
                .ForMember(dest => dest.InactivationReason, opt => opt.Ignore());

            CreateMap<ServicePointEntity, ServicePointUpdateModel>();
            CreateMap<ServicePointUpdateModel, ServicePointEntity>();

            CreateMap<ServicePointGroupEntity, ServicePointGroupModel>();
            CreateMap<ServicePointGroupModel, ServicePointGroupEntity>();

            CreateMap<InactivationReasonEntity, InactivationReasonModel>();

            CreateMap<UserGroupEntity, UserGroupModel>();
            CreateMap<UserGroupModel, UserGroupEntity>();

            //Common Mapping

            CreateMap<AddressEntity, AddressModel>();
            CreateMap<AddressModel, AddressEntity>()
                .ForMember(dest => dest.City, opt => opt.Ignore());

            CreateMap<CityEntity, CityModel>();
            CreateMap<CityModel, CityEntity>()
                .ForMember(dest => dest.County, opt => opt.Ignore());

            CreateMap<CountryEntity, CountryModel>();
            CreateMap<CountryModel, CountryEntity>();

            CreateMap<WorkingScheduleEntity, WorkingScheduleModel>();
            CreateMap<WorkingScheduleModel, WorkingScheduleEntity>()
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.Detail, opt => opt.Ignore());

            CreateMap<HolidayProfileEntity, HolidayProfileModel>();
            CreateMap<HolidayProfileModel, HolidayProfileEntity>()
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.Detail, opt => opt.Ignore());

            CreateMap<HolidayProfileEntity, HolidayProfileReadModel>();
            CreateMap<HolidayProfileReadModel, HolidayProfileEntity>();

            CreateMap<HolidayProfileDetailEntity, HolidayProfileDetailModel>();
            CreateMap<HolidayProfileDetailModel, HolidayProfileDetailEntity>();

            CreateMap<WorkingScheduleDetailEntity, WorkingScheduleDetailModel>();
            CreateMap<WorkingScheduleDetailModel, WorkingScheduleDetailEntity>()
                .ForMember(dest => dest.WorkingSchedule, opt => opt.Ignore());

            CreateMap<OrganizationEntity, OrganizationModel>();
            CreateMap<OrganizationModel, OrganizationEntity>()
                .ForMember(dest => dest.OrganizationType, opt => opt.Ignore());

            CreateMap<LocationEntity, LocationModel>();
            CreateMap<LocationModel, LocationEntity>()
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.HolidayProfile, opt => opt.Ignore())
                .ForMember(dest => dest.WorkingSchedule, opt => opt.Ignore());

            CreateMap<OrganizationEntity, LocationOrganizationModel>();
            CreateMap<LocationOrganizationModel, OrganizationEntity>();

            //Organization Mapping

            CreateMap<OrganizationEntity, OrganizationModel>();
            CreateMap<OrganizationModel, OrganizationEntity>()
                .ForMember(dest => dest.OrganizationType, opt => opt.Ignore());

            CreateMap<OrganizationEntity, LocationOrganizationModel>();
            CreateMap<LocationOrganizationModel, OrganizationEntity>();

            CreateMap<OrganizationTypeEntity, OrganizationTypeModel>();
            CreateMap<OrganizationTypeModel, OrganizationTypeEntity>();

            CreateMap<AddressEntity, AddressModel>();
            CreateMap<AddressModel, AddressEntity>()
                .ForMember(dest => dest.City, opt => opt.Ignore());

            CreateMap<CityEntity, CityModel>();
            CreateMap<CityModel, CityEntity>()
                .ForMember(dest => dest.County, opt => opt.Ignore())
                .ForMember(dest => dest.Country, opt => opt.Ignore());

            CreateMap<CountryEntity, CountryModel>();
            CreateMap<CountryModel, CountryEntity>();
            
            //MetaData Mapping

            CreateMap<OrganizationEntity, LocationOrganizationModel>();
            CreateMap<LocationOrganizationModel, OrganizationEntity>();

            CreateMap<AddressEntity, AddressModel>();
            CreateMap<AddressModel, AddressEntity>()
                .ForMember(dest => dest.City, opt => opt.Ignore());

            CreateMap<CityEntity, CityModel>();
            CreateMap<CityModel, CityEntity>()
                .ForMember(dest => dest.County, opt => opt.Ignore())
                .ForMember(dest => dest.Country, opt => opt.Ignore());

            CreateMap<CountryEntity, CountryModel>();
            CreateMap<CountryModel, CountryEntity>();

            CreateMap<InactivationReasonEntity, InactivationReasonModel>();
            CreateMap<InactivationReasonModel, InactivationReasonEntity>();

            CreateMap<ServicePointGroupEntity, ServicePointGroupModel>();
            CreateMap<ServicePointGroupModel, ServicePointGroupEntity>();

            CreateMap<ServicePointGroupSPEntity, ServicePointGroupSPModel>();
            CreateMap<ServicePointGroupSPModel, ServicePointGroupSPEntity>();

            CreateMap<ScreenEntity, ScreensModel>();
            CreateMap<ScreensModel, ScreenEntity>()
                .ForMember(dest => dest.Localizations, opt => opt.Ignore());
            
            CreateMap<ContactEntity, AllContactsModel>();
            CreateMap<AllContactsModel, ContactEntity>();

            CreateMap<OrganizationEntity, IdNameModelBase>(); 
            CreateMap<IdNameModelBase, OrganizationEntity>();

            CreateMap<ContactTypeEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, ContactTypeEntity>();

            CreateMap<UserEntity, IdNameModelBase>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.UserName
                    ));
            CreateMap<IdNameModelBase, UserEntity>();

            CreateMap<RoleEntity, IdNameModelBase>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.RoleDescription
                    ));
            CreateMap<IdNameModelBase, RoleEntity>();

            CreateMap<UserGroupEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, UserGroupEntity>();

            CreateMap<UserEntity, UserReadModel>();
            CreateMap<UserReadModel, UserEntity>()
                .ForMember(dest => dest.Organization, opt => opt.Ignore())
                .ForMember(dest => dest.UserType, opt => opt.Ignore());

            CreateMap<RoleEntity, RoleModel>();
            CreateMap<RoleModel, RoleEntity>();


            CreateMap<EmailAlertEntity, EmailAlertAddModel>();
            CreateMap<EmailAlertAddModel, EmailAlertEntity>();

            CreateMap<EmailAlertEntity, EmailAlertUpdateModel>();
            CreateMap<EmailAlertUpdateModel, EmailAlertEntity>();

            CreateMap<SMSAlertEntity, SMSAlertAddModel>();
            CreateMap<SMSAlertAddModel, SMSAlertEntity>();

            CreateMap<SMSAlertEntity, SMSAlertUpdateModel>();
            CreateMap<SMSAlertUpdateModel, SMSAlertEntity>();

            CreateMap<ViberAlertEntity, ViberAlertAddModel>();
            CreateMap<ViberAlertAddModel, ViberAlertEntity>();

            CreateMap<ViberAlertEntity, ViberAlertUpdateModel>();
            CreateMap<ViberAlertUpdateModel, ViberAlertEntity>();

            
            CreateMap<EncodingEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, EncodingEntity>();

            CreateMap<ConnectionSecurityEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, ConnectionSecurityEntity>();

            CreateMap<ContactTypeEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, ContactTypeEntity>();

            CreateMap<UserScreenPageSizePreferenceEntity, PageSizePreferenceModel>();

            CreateMap<AlertMessagesEntity, ChennelMessagesModel>();
            CreateMap<ChennelMessagesModel, AlertMessagesEntity>();

            CreateMap<AuditTableEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, AuditTableEntity>(); 

            CreateMap<AuditUserEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, AuditUserEntity>();

            CreateMap<FilterPreferenceEntity, FilterPreferenceModel>();
            CreateMap<FilterPreferenceModel, FilterPreferenceEntity>();
        }
    }
}
