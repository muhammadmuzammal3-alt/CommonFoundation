using AutoMapper;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Domain.Entities;
using System.Linq;

namespace CF.TotalCare.Api.Models.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<GlobalMessageEntity, MessageAndCodeModel>()
                .ForMember(dest => dest.MessageCode, opt => opt.MapFrom(
                    src => src.GlobalCode))
                .ForMember(dest => dest.Message, opt => opt.MapFrom(
                    src => src.Description));
            CreateMap<MessageAndCodeModel, GlobalMessageEntity>();

            
            CreateMap<GlobalMessageEntity, MessageAndCodeWithGlobalCategoryModel>()
                .ForMember(dest => dest.MessageCode, opt => opt.MapFrom(
                    src => src.GlobalCode))
                .ForMember(dest => dest.Message, opt => opt.MapFrom(
                    src => src.Description));
            CreateMap<MessageAndCodeWithGlobalCategoryModel, GlobalMessageEntity>();

            CreateMap<GlobalCategoryEntity, TreeModel>();
            CreateMap<TreeModel, GlobalCategoryEntity>();

            CreateMap<DowntimeCategorySetupEntity, DowntimeCategorySetupModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(
                    src => src.Name));
            CreateMap<DowntimeCategorySetupModel, DowntimeCategorySetupEntity>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.Description));

            CreateMap<TreeModel, DowntimeCategorySetupModel>();
            CreateMap<DowntimeCategorySetupModel, TreeModel>();

            CreateMap<DowntimeCategorySetupEntity, TreeModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(
                    src => src.Name));
            CreateMap<TreeModel, DowntimeCategorySetupEntity>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.Description));

            CreateMap<DowntimeCategorySetupEntity, DowntimeCategorySetupAddModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(
                    src => src.Name));
            CreateMap<DowntimeCategorySetupAddModel, DowntimeCategorySetupEntity>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.Description));

            CreateMap<DowntimeCategorySetupEntity, DowntimeCategorySetupUpdateModel>()
                .ForMember(dest => dest.Description, opt => opt.MapFrom(
                    src => src.Name));
            CreateMap<DowntimeCategorySetupUpdateModel, DowntimeCategorySetupEntity>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.Description));

            CreateMap<DowntimeMessageCategoryEntity, DowntimeMessageCategoryUpdateModel>();
            CreateMap<DowntimeMessageCategoryUpdateModel, DowntimeMessageCategoryEntity>();

            CreateMap<DowntimeMessageCategoryEntity, DowntimeCategoryListModel>();
            CreateMap<DowntimeCategoryListModel, DowntimeMessageCategoryEntity>();

            CreateMap<DowntimeMessageCategoryEntity, DowntimeMessageCategoryAddModel>();
            CreateMap<DowntimeMessageCategoryAddModel, DowntimeMessageCategoryEntity>();

            CreateMap<DowntimeMessageOrganizationsEntity, DowntimeMessageOrganizationsModel>();
            CreateMap<DowntimeMessageOrganizationsModel, DowntimeMessageOrganizationsEntity>();

            CreateMap<DowntimeMessageCategoryEntity, DowntimeMessageCategoryModel>();
            CreateMap<DowntimeMessageCategoryModel, DowntimeMessageCategoryEntity>();

            CreateMap<GlobalCategoryModel, TreeModel>();
            CreateMap<TreeModel, GlobalCategoryModel>();

            CreateMap<GlobalCategoryEntity, GlobalCategoryModel>();
            CreateMap<GlobalCategoryModel, GlobalCategoryEntity>();

            CreateMap<GlobalCategoryEntity, GlobalCategoryAddModel>();
            CreateMap<GlobalCategoryAddModel, GlobalCategoryEntity>();

            CreateMap<GlobalCategoryEntity, GlobalCategoryUpdateModel>();
            CreateMap<GlobalCategoryUpdateModel, GlobalCategoryEntity>();

            //Mapping catalogue message entity to its add model and vice versa
            CreateMap<MessageCatalogueEntity,CatalogueConfigurationAddModel>();
            CreateMap<CatalogueConfigurationAddModel, MessageCatalogueEntity>();

            //Mapping catalogue message entity to its update model and vice versa
            CreateMap<MessageCatalogueEntity, CatalogueConfigurationUpdateModel>();
            CreateMap<CatalogueConfigurationUpdateModel, MessageCatalogueEntity>();

            //Mapping Global messages entity to its add model and vice versa
            CreateMap<GlobalMessageEntity, GlobalMessagesAddModel>();
            CreateMap<GlobalMessagesAddModel, GlobalMessageEntity>();

            //mapping catalogue massage entity to its model
            CreateMap<MessageCatalogueEntity, CatalogueConfigurationModel>();

            //mapping global massage entity to its model
            CreateMap<GlobalMessageEntity, GlobalMessagesModel>();
            CreateMap<GlobalMessagesModel, GlobalMessageEntity>();

            //Mapping Global messages entity to its update model and vice versa
            CreateMap<GlobalMessageEntity, GlobalMessagesUpdateModel>();
            CreateMap<GlobalMessagesUpdateModel, GlobalMessageEntity>();

            //Mapping MessageCatalogueMappingEntity to its add model and vice versa
            CreateMap<MessageCatalogueMappingEntity, MessageCatalogueConfigurationMappingAddModel>();
            CreateMap<MessageCatalogueConfigurationMappingAddModel, MessageCatalogueMappingEntity>();

            //Mapping MessageCatalogueMappingEntity to its update model and vice versa
            CreateMap<MessageCatalogueMappingEntity, MessageCatalogueConfigurationMappingUpdateModel>();
            CreateMap<MessageCatalogueConfigurationMappingUpdateModel, MessageCatalogueMappingEntity>();

            CreateMap<MessageCatalogueMappingEntity, MessageCatalogueMappingModel>();
            CreateMap<MessageCatalogueMappingModel, MessageCatalogueMappingEntity>();

            CreateMap<SeverityEntity, SeverityModel>();
            CreateMap<SeverityModel, SeverityEntity>();

            
            CreateMap<AllowDuplicateMsgEntity, SeverityModel>();
            CreateMap<SeverityModel, AllowDuplicateMsgEntity>();

            CreateMap<SourceEntity, SourceModel>();
            CreateMap<SourceModel, SourceEntity>();

            CreateMap<ColourEntity, ColourModel>();
            CreateMap<ColourModel, ColourEntity>();

            CreateMap<ColourEntity, GlobalMessagesAddModel>();
            CreateMap<GlobalMessagesAddModel, ColourEntity>();

            CreateMap<MessageCatalogueEntity, CatalogueModel>();
            CreateMap<CatalogueModel, MessageCatalogueEntity>();

            CreateMap<TotalCareServicePointEntity, Shared.Models.ServicePointModel>();
            CreateMap<Shared.Models.ServicePointModel, TotalCareServicePointEntity>();

            CreateMap<ConsoleEntity, ConsoleAddModel>();
            CreateMap<ConsoleAddModel, ConsoleEntity>();

            CreateMap<ConsoleEntity, ConsoleUpdateModel>();
            CreateMap<ConsoleUpdateModel, ConsoleEntity>();

            CreateMap<ConsoleEntity, ConsoleReturnModel>(); 
            CreateMap<ConsoleReturnModel, ConsoleEntity>();

            CreateMap<ConsoleEntity, ConsoleGetByIdModel>();
            CreateMap<ConsoleGetByIdModel, ConsoleEntity>();

            CreateMap<ViewTypeEntity, ViewTypeModel>();
            CreateMap<ViewTypeModel, ViewTypeEntity>();
            
            CreateMap<OperationalStatusEntity, OperationalStatusModel>();
            CreateMap<OperationalStatusModel, OperationalStatusEntity>();

            CreateMap<IncommingMessageEntity, InCommingMessagesModel>()
                .ForMember(dest => dest.MessageComment, opt => opt.MapFrom(
                    src => src.TblTcmessageComments.Count > 0));

            CreateMap<InCommingMessagesModel, IncommingMessageEntity>();

            CreateMap<MessagesReceivedEntity, MessagesReceivedModel>()
                .ForMember(dest => dest.RequestBody, opt => opt.MapFrom(
                    src => FilterDataExist.DeserializeObject(src.RequestBody)));
            CreateMap<MessagesReceivedModel, MessagesReceivedEntity>();

            CreateMap<MessageCommentEntity, MessageCommentModel>();
            CreateMap<MessageCommentModel, MessageCommentEntity>();

            CreateMap<MessageCommentEntity, MessageCommentAddModel>();
            CreateMap<MessageCommentAddModel, MessageCommentEntity>();

            CreateMap<LocationEntity, LocationModel>();
            CreateMap<LocationModel, LocationEntity>();

            CreateMap<PreferenceEntity, PreferenceAddModel>();
            CreateMap<PreferenceAddModel, PreferenceEntity>();


            CreateMap<MessagesReceivedEntity, KioskIncidentModel>();
            CreateMap<KioskIncidentModel, MessagesReceivedEntity>();


            CreateMap<ServicesEntity, ServicesModel>();
            CreateMap<ServicesModel, ServicesEntity>();

            CreateMap<ServicesView, IdNameModelBase>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(
                    src => src.ServiceName))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(
                    src => src.Id));
            CreateMap<IdNameModelBase, ServicesView>();

            CreateMap<ServicesView, ServicesModel>();
            CreateMap<ServicesModel, ServicesView>();

            CreateMap<ServicesEntity, ServicesModelBase>();
            CreateMap<ServicesModelBase, ServicesEntity>();

            CreateMap<ServicesEntity, ServicesAddModel>(); 
            CreateMap<ServicesAddModel, ServicesEntity>(); 

            CreateMap<ServicesEntity, ServiceWithWorkingScheduleModel>();
            CreateMap<ServiceWithWorkingScheduleModel, ServicesEntity>();

            CreateMap<ServicesView, ServiceWithWorkingScheduleModel>();
            CreateMap<ServiceWithWorkingScheduleModel, ServicesView>();

            CreateMap<ServicePointEntity, ServicesServicePointModel>();
            CreateMap<ServicesServicePointModel, ServicePointEntity>();

            CreateMap<ServicesEntity, ServicesUpdateModel>();
            CreateMap<ServicesUpdateModel, ServicesEntity>();

            CreateMap<ServicesRulesEntity, ServicesRuleModel>();
            CreateMap<ServicesRuleModel, ServicesRulesEntity>();

            CreateMap<ServicesRulesEntity, ServiceRulesMessageCodesModel>();
            CreateMap<ServiceRulesMessageCodesModel, ServicesRulesEntity>();
            
            CreateMap<OrganizationEntity, OrganizationModel>();
            CreateMap<OrganizationModel, OrganizationEntity>();

            CreateMap<IncommingMessageEntity, UnixTimeFromToDateModel>()
                .ForMember(dest => dest.InActivationStarted, opt => opt.MapFrom(
                    src => src.EventStarted))
                .ForMember(dest => dest.InActivationStopped, opt => opt.MapFrom(
                    src => src.EventStopped));
            CreateMap<UnixTimeFromToDateModel, IncommingMessageEntity>();

            CreateMap<ServiceDownEntity, UnixTimeFromToDateModel>()
                .ForMember(dest => dest.InActivationStarted, opt => opt.MapFrom(
                    src => DateTimeHelper.ConvertToTimestamp(src.ServiceWentDown)))
                .ForMember(dest => dest.InActivationStopped, opt => opt.MapFrom(
                    src => DateTimeHelper.ConvertToTimestamp((System.DateTime)src.ServiceRestored)));
            CreateMap<UnixTimeFromToDateModel, ServiceDownEntity>();

            CreateMap<ServicePointActivationHistoryEntity, UnixTimeFromToDateModel>()
                .ForMember(dest => dest.InActivationStarted, opt => opt.MapFrom(
                    src => src.Since))
                .ForMember(dest => dest.InActivationStopped, opt => opt.MapFrom(
                    src => src.Until));
            CreateMap<UnixTimeFromToDateModel, ServicePointActivationHistoryEntity>();

            CreateMap<IncommingMessageEntity, ServicePointUptimeMessagesModel>()
                .ForMember(dest => dest.DowntimeStart, opt => opt.MapFrom(
                    src => DateTimeHelper.UnixTimeStampToDateTimeLocal(src.EventStarted)))
                .ForMember(dest => dest.DowntimeEnd, opt => opt.MapFrom(
                    src => DateTimeHelper.UnixTimeStampToDateTimeLocal((long)src.EventStopped)))
                .ForMember(dest => dest.TimeOccurred, opt => opt.MapFrom(
                    src => src.TimeOccured));
            CreateMap<UnixTimeFromToDateModel, IncommingMessageEntity>();

            CreateMap<UptimePerDayModel, ServiceUptimePerDayModel>();
            CreateMap<ServiceUptimePerDayModel, UptimePerDayModel>();

            CreateMap<OrganizationEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, OrganizationEntity>();

            CreateMap<AlertTemplateEntity, AlertTemplateModel>();
            CreateMap<AlertTemplateModel, AlertTemplateEntity>();

            CreateMap<AlertTemplateEntity, AlertTemplateAddModel>();
            CreateMap<AlertTemplateAddModel, AlertTemplateEntity>();
            
            CreateMap<AlertTemplateEntity, AlertTemplateUpdateModel>();
            CreateMap<AlertTemplateUpdateModel, AlertTemplateEntity>();

            CreateMap<CommunicationChannelEntity, CommunicationChannelModel>();
            CreateMap<CommunicationChannelModel, CommunicationChannelEntity>();

            CreateMap<CommunicationChannelDynamicFieldEntity, CommunicationChannelDynamicFieldModel>();
            CreateMap<CommunicationChannelDynamicFieldModel, CommunicationChannelDynamicFieldEntity>();

            CreateMap<CommunicationChannelEmailEntity, CommunicationChannelEmailModel>();
            CreateMap<CommunicationChannelEmailModel, CommunicationChannelEmailEntity>();

            CreateMap<CommunicationChannelSMSEntity, CommunicationChannelSMSModel>();
            CreateMap<CommunicationChannelSMSModel, CommunicationChannelSMSEntity>();

            CreateMap<CommunicationChannelVIBEREntity, CommunicationChannelVIBERModel>();
            CreateMap<CommunicationChannelVIBERModel, CommunicationChannelVIBEREntity>();

            CreateMap<AlertEntity, AlertModel>();
            CreateMap<AlertModel, AlertEntity>(); 

            CreateMap<AlertEntity, AlertBaseModel>();
            CreateMap<AlertBaseModel, AlertEntity>();

            CreateMap<AlertsView, AlertBaseModel>();
            CreateMap<AlertBaseModel, AlertsView>();

            CreateMap<AlertEntity, AlertAddModel>();
            CreateMap<AlertAddModel, AlertEntity>();

            CreateMap<AlertUpdateModel, AlertAddModel>();
            CreateMap<AlertAddModel, AlertUpdateModel>();

            CreateMap<AlertEntity, AlertUpdateModel>();
            CreateMap<AlertUpdateModel, AlertEntity>();

            CreateMap<AlertNotificationEntity, AlertNotificationModel>();
            CreateMap<AlertNotificationModel, AlertNotificationEntity>();

            CreateMap<NotificationAlertTemplateEntity, AlertTemplateRelationalModel>();
            CreateMap<AlertTemplateRelationalModel, NotificationAlertTemplateEntity>();

            CreateMap<AlertReminderEntity, AlertReminderAddModel>();
            CreateMap<AlertReminderAddModel, AlertReminderEntity>();

            CreateMap<AlertReminderAddModel, AlertReminderUpdateModel>();
            CreateMap<AlertReminderUpdateModel, AlertReminderAddModel>();

            CreateMap<AlertReminderEntity, AlertReminderUpdateModel>();
            CreateMap<AlertReminderUpdateModel, AlertReminderEntity>();

            CreateMap<AlertReminderEntity, AlertReminderUpdateModel>();
            CreateMap<AlertReminderUpdateModel, AlertReminderEntity>();

            CreateMap<ReminderAlertTemplateEntity, AlertTemplateRelationalBaseModel>();
            CreateMap<AlertTemplateRelationalBaseModel, ReminderAlertTemplateEntity>();

            CreateMap<AlertReminderEntity, AlertReminderModel>();
            CreateMap<AlertReminderModel, AlertReminderEntity>();

            CreateMap<AlertHistoryEntity, AlertHistoryModel>();
            CreateMap<AlertHistoryModel, AlertHistoryEntity>();

            CreateMap<AlertTypeEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, AlertTypeEntity>();

            CreateMap<AlertHistoryStatusEntity, IdNameModelBase>();
            CreateMap<IdNameModelBase, AlertHistoryStatusEntity>();
        }
    }
}
