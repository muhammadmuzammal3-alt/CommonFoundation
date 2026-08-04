using AutoMapper;
using CF.CommonFoundation.Api.Models.MetaData;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Entities.AppContainer;
using CF.Shared.Models;
using CF.Shared.Models.Models;

namespace CF.CommonFoundation.Api.Models.Mapping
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
            CreateMap<MachineModelImageEntity, MachineModelImageModel>();
            CreateMap<MachineModelImageModel, MachineModelImageEntity>()
                .ForMember(dest => dest.MachineModel, opt => opt.Ignore());

            CreateMap<MachineModelPeripheralEntity, MachineModelPeripheralModel>();
            CreateMap<MachineModelPeripheralModel, MachineModelPeripheralEntity>()
                .ForMember(dest => dest.MachineModel, opt => opt.Ignore())
                .ForMember(dest => dest.Peripheral, opt => opt.Ignore());

            CreateMap<CountyEntity, CountyModel>();
            CreateMap<CountyModel, CountyEntity>()
                .ForMember(dest => dest.GeographicalDept, opt => opt.Ignore());

            CreateMap<GeographicalDeptEntity, DeptsModel>();
            CreateMap<DeptsModel, GeographicalDeptEntity>()
                .ForMember(dest => dest.Country, opt => opt.Ignore());

            CreateMap<ApplicationEntity, ApplicationModel>(); 
            CreateMap<ApplicationModel, ApplicationEntity>();

            CreateMap<ContactEntity, MetaData.AllContactsModel>(); 
            CreateMap<MetaData.AllContactsModel, ContactEntity>();

            CreateMap<ContactEntity, ContactAddModel>();
            CreateMap<ContactAddModel, ContactEntity>();

            CreateMap<ContactEntity, ContactUpdateModel>();
            CreateMap<ContactUpdateModel, ContactEntity>();

            CreateMap<ContactTypeEntity, ContactTypesModel>();
            CreateMap<ContactTypesModel, ContactTypeEntity>();
            
            CreateMap<OrganizationEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, OrganizationEntity>();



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
        }
    }
}
