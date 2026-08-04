using CF.TotalCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

#nullable disable

namespace CF.TotalCare.Domain.Database
{
    public partial class TotalCareContext : DbContext
    {
        public TotalCareContext(DbContextOptions<TotalCareContext> options)
            : base(options)
        {
            ChangeTracker.LazyLoadingEnabled = false;
        }
        public virtual DbSet<SeverityEntity> TblTcmessageSeverity { get; set; }

        public virtual DbSet<SourceEntity> TblTcmessageSource { get; set; }
        public virtual DbSet<ColourEntity> TblTccolours { get; set; }
        public virtual DbSet<GlobalCategoryEntity> TblTcglobalCategories { get; set; }
        public virtual DbSet<GlobalMessageEntity> TblTcglobalMessages { get; set; }
        public virtual DbSet<IncommingMessageEntity> TblTcincommingMessages { get; set; }
        public virtual DbSet<MessageCatalogueEntity> TblTcmessageCatalogues { get; set; }
        public virtual DbSet<MessageCatalogueMappingEntity> TblTcmessageCatalogueMappings { get; set; }
        public virtual DbSet<MessageCloseByEntity> TblTcmessageCloseBies { get; set; }
        public virtual DbSet<MessageCommentEntity> TblTcmessageComments { get; set; }
        public virtual DbSet<MessageCustomEntity> TblTcmessageCustoms { get; set; }
        public virtual DbSet<MessagesReceivedEntity> TblTcmessagesReceiveds { get; set; }
        public virtual DbSet<NotificationHistoryEntity> TblTcnotificationHistories { get; set; }
        public virtual DbSet<NotificationsRuleEntity> TblTcnotificationsRules { get; set; }
        public virtual DbSet<NotificationsTemplateEntity> TblTcnotificationsTemplates { get; set; }
        public virtual DbSet<OutOfOrderDetailEntity> TblTcoutOfOrderDetails { get; set; }
        public virtual DbSet<OutOfOrderRulesDetailEntity> TblTcoutOfOrderRulesDetails { get; set; }
        public virtual DbSet<OutOfOrderRulesGroupEntity> TblTcoutOfOrderRulesGroups { get; set; }
        public virtual DbSet<OutOfOrderRulesHeaderEntity> TblTcoutOfOrderRulesHeaders { get; set; }
        public virtual DbSet<OutOfOrderSummaryEntity> TblTcoutOfOrderSummaries { get; set; }
        public virtual DbSet<TotalCareServicePointEntity> TblTcservicePoints { get; set; }
        public virtual DbSet<ConsoleGlobalCategoryMappingEntity> tblTCConsoleGlobalCategoryMapping { get; set; }
        public virtual DbSet<ConsoleGlobalMessageMappingEntity> tblTCConsoleGlobalMessageMapping { get; set; }
        public virtual DbSet<ConsoleOperationalStatusMappingEntity> tblTCConsoleOperationalStatusMapping { get; set; }
        
        public virtual DbSet<TotalCareConsoleServicePointGroupEntity> tblTCConsoleServicePointGroup { get; set; }
        public virtual DbSet<TotalCareConsoleServicePointEntity> tblTCConsoleServicePoint { get; set; }
        public virtual DbSet<TotalCareConsoleLocationEntity> tblTCConsoleLocation { get; set; }

        public virtual DbSet<OperationalStatusEntity> TblTcoperationalStatuses { get; set; }
        public virtual DbSet<ViewTypeEntity> TblTcviewTypes { get; set; }
        public virtual DbSet<ConsoleEntity> TblTconsoles { get; set; }

        public virtual DbSet<PreferenceEntity> TblTPreference { get; set; }

        public virtual DbSet<ServicesEntity> tblTCServices { get; set; }

        public virtual DbSet<ServicesServicePointsEntity> tblTCServicesServicePoints { get; set; }

        public virtual DbSet<ServicesServicePointGroupsEntity> tblTCServicesServicePointGroups { get; set; }

        public virtual DbSet<ServicesRulesEntity> tblTCServicesRules { get; set; }

        public virtual DbSet<ServicesRulesMessageCategoriesEntity> tblTCServicesRulesMessageCategories { get; set; }

        public virtual DbSet<ServicesRulesMessagesEntity> tblTCServicesRulesMessages { get; set; }

        public virtual DbSet<ServicesView> ServicesView { get; set; }

        public virtual DbSet<AlertsView> AlertsView { get; set; }

        public virtual DbSet<DowntimeMessageCategoryEntity> DowntimeMessageCategory { get; set; }
        public virtual DbSet<DowntimeMessageOrganizationsEntity> DowntimeMessageOrganizations { get; set; }
        public virtual DbSet<DowntimeCategorySetupEntity> DowntimeCategorySetup { get; set; }

        public virtual DbSet<AllowDuplicateMsgEntity> AllowDuplicateMsg { get; set; }

        public virtual DbSet<ServiceDownEntity> ServiceDown { get; set; }

        public virtual DbSet<AlertTemplateEntity> AlertsTemplate { get; set; }

        public virtual DbSet<CommunicationChannelEntity> CommunicationChannel { get; set; }

        public virtual DbSet<CommunicationChannelEmailEntity> CommunicationChannelEmail { get; set; }

        public virtual DbSet<CommunicationChannelSMSEntity> CommunicationChannelSMS { get; set; }

        public virtual DbSet<CommunicationChannelVIBEREntity> CommunicationChannelVIBER { get; set; }

        public virtual DbSet<CommunicationChannelDynamicFieldEntity> CommunicationChannelDynamicField { get; set; }

        public virtual DbSet<AlertEntity> Alert { get; set; }

        public virtual DbSet<AlertOrganizationEntity> AlertOrganization { get; set; }

        public virtual DbSet<AlertOperationalStatusEntity> AlertOperationalStatus { get; set; }

        public virtual DbSet<AlertMessageSeverityEntity> AlertMessageSeverity { get; set; }

        public virtual DbSet<AlertGlobalCategoryEntity> AlertGlobalCategory { get; set; }

        public virtual DbSet<AlertGlobalMessageEntity> AlertGlobalMessage { get; set; }

        public virtual DbSet<AlertServicePointGroupEntity> AlertServicePointGroup { get; set; }

        public virtual DbSet<AlertServicePointEntity> AlertServicePoint { get; set; }

        public virtual DbSet<UserTypesEntity> UserTypes { get; set; }

        public virtual DbSet<AlertContactTypesEntity> AlertContactTypes { get; set; }

        public virtual DbSet<AlertUserEntity> AlertUser { get; set; }

        public virtual DbSet<AlertUserGroupEntity> AlertUserGroup { get; set; }

        public virtual DbSet<AlertNotificationEntity> AlertNotification { get; set; }

        public virtual DbSet<NotificationAlertTemplateEntity> NotificationAlertTemplate { get; set; }

        public virtual DbSet<AlertReminderEntity> AlertReminder { get; set; }

        public virtual DbSet<ReminderContactTypesEntity> ReminderContactTypes { get; set; }

        public virtual DbSet<ReminderUserEntity> ReminderUser { get; set; }

        public virtual DbSet<ReminderUserGroupEntity> ReminderUserGroup { get; set; }

        public virtual DbSet<ReminderUserRoleEntity> ReminderUserRole { get; set; }

        public virtual DbSet<AlertUserRoleEntity> AlertUserRole { get; set; }

        public virtual DbSet<ReminderAlertTemplateEntity> ReminderAlertTemplate { get; set; }

        public virtual DbSet<ReminderAlertEntity> ReminderAlert { get; set; }

        public virtual DbSet<AlertHistoryEntity> AlertHistory { get; set; }

        public virtual DbSet<AlertWorkingScheduleEntity> AlertWorkingSchedule { get; set; }

        public virtual DbSet<NotificationQueueEntity> NotificationQueue { get; set; }

        public virtual DbSet<AlertMessagesEntity> AlertMessages { get; set; }

        public virtual DbSet<NotificationMessagesEntity> NotificationMessages { get; set; }

        public virtual DbSet<ReminderQueueEntity> ReminderQueue { get; set; }

        public virtual DbSet<ReminderMessagesEntity> ReminderMessages { get; set; }

        public virtual DbSet<AlertTypeEntity> AlertType { get; set; }

        public virtual DbSet<AlertHistoryStatusEntity> AlertHistoryStatus { get; set; }

        private void OnCommonFoundationModelCreation(ModelBuilder builder)
        {
            builder.Entity<SeverityEntity>(x =>
            {
                x.ToTable("tblTcmessageSeverity");
                x.Property(y => y.Name).HasMaxLength(50);
            });

            builder.Entity<SourceEntity>(x =>
            {
                x.ToTable("tblTcmessageSource");
                x.Property(y => y.Name).HasMaxLength(50);
            });
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DowntimeMessageCategoryEntity>(entity =>
            {
                entity.ToTable("tblTcDowntimeMessageCategory");

                entity.Property(e => e.ShortDescription).HasMaxLength(100);
                entity.Property(e => e.LongDescription).HasMaxLength(500);
            });

            modelBuilder.Entity<DowntimeCategorySetupEntity>(entity =>
            {
                entity.ToTable("tblTcDowntimeCategorySetup");

                entity.Property(e => e.Name).HasMaxLength(50);
            });

            modelBuilder.Entity<DowntimeMessageOrganizationsEntity>(entity =>
            {
                entity.ToTable("tblTcDowntimeMessageOrganizations");

            });

            modelBuilder.Entity<AllowDuplicateMsgEntity>(entity =>
            {
                entity.ToTable("tblTcAllowDuplicateMsgs");

            });

            modelBuilder.Entity<ServiceDownEntity>(entity =>
            {
                entity.ToTable("tblTcServiceDowns");

            });

            modelBuilder.Entity<AlertTemplateEntity>(entity =>
            {
                entity.ToTable("tblTcAlertTemplates");

            });

            modelBuilder.Entity<CommunicationChannelEntity>(entity =>
            {
                entity.ToTable("tblTcCommunicationChannels");

            });

            modelBuilder.Entity<CommunicationChannelEmailEntity>(entity =>
            {
                entity.ToTable("tblTcCommunicationChannelEmails");

            });

            modelBuilder.Entity<CommunicationChannelSMSEntity>(entity =>
            {
                entity.ToTable("tblTcCommunicationChannelSMSs");

            });

            modelBuilder.Entity<CommunicationChannelVIBEREntity>(entity =>
            {
                entity.ToTable("tblTcCommunicationChannelVIBERs");

            });

            modelBuilder.Entity<CommunicationChannelDynamicFieldEntity>(entity =>
            {
                entity.ToTable("tblTcCommunicationChannelDynamicFields");

            });

            modelBuilder.Entity<AlertEntity>(entity =>
            {
                entity.ToTable("tblTcAlerts");

            });

            modelBuilder.Entity<AlertOrganizationEntity>(entity =>
            {
                entity.ToTable("tblTcAlertOrganizations");

            });

            modelBuilder.Entity<AlertOperationalStatusEntity>(entity =>
            {
                entity.ToTable("tblTcAlertOperationalStatuses");

            });

            modelBuilder.Entity<AlertGlobalCategoryEntity>(entity =>
            {
                entity.ToTable("tblTcAlertGlobalCategories");

            });

            modelBuilder.Entity<AlertGlobalMessageEntity>(entity =>
            {
                entity.ToTable("tblTcAlertGlobalMessages");

            });

            modelBuilder.Entity<AlertServicePointGroupEntity>(entity =>
            {
                entity.ToTable("tblTcAlertServicePointGroups");

            });

            modelBuilder.Entity<AlertServicePointEntity>(entity =>
            {
                entity.ToTable("tblTcAlertServicePoints");

            });

            modelBuilder.Entity<UserTypesEntity>(entity =>
            {
                entity.ToTable("tblTcUserTypes");

            });

            modelBuilder.Entity<AlertContactTypesEntity>(entity =>
            {
                entity.ToTable("tblTcAlertContactTypes");

            });

            modelBuilder.Entity<AlertUserEntity>(entity =>
            {
                entity.ToTable("tblTcAlertUsers");

            });

            modelBuilder.Entity<AlertUserGroupEntity>(entity =>
            {
                entity.ToTable("tblTcAlertUserGroups");

            });

            modelBuilder.Entity<AlertUserRoleEntity>(entity =>
            {
                entity.ToTable("tblTcAlertUserRoles");

            });

            modelBuilder.Entity<AlertNotificationEntity>(entity =>
            {
                entity.ToTable("tblTcAlertNotifications");

            });

            modelBuilder.Entity<NotificationAlertTemplateEntity>(entity =>
            {
                entity.ToTable("tblTcNotificationAlertTemplates");

            });

            modelBuilder.Entity<AlertReminderEntity>(entity =>
            {
                entity.ToTable("tblTcAlertReminders");

            });

            modelBuilder.Entity<ReminderContactTypesEntity>(entity =>
            {
                entity.ToTable("tblTcReminderContactTypes");

            });

            modelBuilder.Entity<ReminderUserEntity>(entity =>
            {
                entity.ToTable("tblTcReminderUsers");

            });

            modelBuilder.Entity<ReminderUserGroupEntity>(entity =>
            {
                entity.ToTable("tblTcReminderUserGroups");

            });

            modelBuilder.Entity<ReminderUserRoleEntity>(entity =>
            {
                entity.ToTable("tblTcReminderUserRoles");

            });

            modelBuilder.Entity<ReminderAlertTemplateEntity>(entity =>
            {
                entity.ToTable("tblTcReminderAlertTemplates");

            });

            modelBuilder.Entity<ReminderAlertEntity>(entity =>
            {
                entity.ToTable("tblTcReminderAlerts");

            });

            modelBuilder.Entity<AlertHistoryEntity>(entity =>
            {
                entity.ToTable("tblTcAlertHistories");

            });

            modelBuilder.Entity<AlertMessageSeverityEntity>(entity =>
            {
                entity.ToTable("tblTcAlertMessageSeverities");

            });

            modelBuilder.Entity<AlertWorkingScheduleEntity>(entity =>
            {
                entity.ToTable("tblTcAlertWorkingSchedules");

            });

            modelBuilder.Entity<NotificationQueueEntity>(entity =>
            {
                entity.ToTable("tblTcNotificationQueue");

            });

            modelBuilder.Entity<AlertMessagesEntity>(entity =>
            {
                entity.ToTable("tblTcAlertMessages");

            });

            modelBuilder.Entity<NotificationMessagesEntity>(entity =>
            {
                entity.ToTable("tblTcNotificationMessages");

            });

            modelBuilder.Entity<ReminderQueueEntity>(entity =>
            {
                entity.ToTable("tblTcReminderQueue");

            });

            modelBuilder.Entity<ReminderMessagesEntity>(entity =>
            {
                entity.ToTable("tblTcReminderMessages");

            });

            modelBuilder.Entity<AlertTypeEntity>(entity =>
            {
                entity.ToTable("tblTcAlertTypes");

            });

            modelBuilder.Entity<AlertHistoryStatusEntity>(entity =>
            {
                entity.ToTable("tblTcAlertHistoryStatuses");

            });

            modelBuilder.Entity<ServicesView>().ToTable(nameof(ServicesView), t => t.ExcludeFromMigrations());
            modelBuilder.Entity<AlertsView>().ToTable(nameof(AlertsView), t => t.ExcludeFromMigrations());

            modelBuilder.HasAnnotation("Relational:Collation", "Greek_CI_AS");
            modelBuilder.Entity<ViewTypeEntity>().HasData(
                new ViewTypeEntity
                {
                    Id= 1,
                    Name = "Condensed"
                }, new ViewTypeEntity
                {
                    Id = 2,
                    Name = "Detailed"
                }, new ViewTypeEntity
                {
                    Id = 3,
                    Name = "Icon"
                }, new ViewTypeEntity
                {
                    Id = 4,
                    Name = "Google"
                });
            modelBuilder.Entity<ColourEntity>(entity =>
            {
                entity.ToTable("tblTCColours");

                entity.Property(e => e.ColourB)
                    .IsRequired()
                    .HasMaxLength(6)
                    .HasComment("backgound color (RGB)");

                entity.Property(e => e.ColourF)
                    .IsRequired()
                    .HasMaxLength(6)
                    .HasComment("foregound color (RGB)");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("description");
            });

            modelBuilder.Entity<GlobalCategoryEntity>(entity =>
            {
                entity.ToTable("tblTCGlobalCategories");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasComment("Category description");

                entity.Property(e => e.ParentId).HasComment("Parent Id into the tree. If ParentId is null then is a root item");

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK_tblCommonGlobalCategories_tblCommonGlobalCategories_ParentId");
            });

            modelBuilder.Entity<GlobalMessageEntity>(entity =>
            {
                entity.ToTable("tblTCGlobalMessages");

                entity.Property(e => e.ColourId).HasComment("The color of the message");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .HasComment("Description");

                entity.Property(e => e.GlobalCategoryId)
                    .ValueGeneratedOnAdd()
                    .HasComment("Global Category Id the global message belongs to");

                entity.Property(e => e.GlobalCode)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Global Message Code. It is the code that is displayed to the user");

                entity.Property(e => e.SeverityId).HasComment("info=100 /warning=200 /error=300");

                entity.Property(e => e.SourceId).HasComment("0=System Messages, 1=Application Messages, 2=User Messages");

                entity.HasOne(d => d.Colour)
                    .WithMany(p => p.TblTcglobalMessages)
                    .HasForeignKey(d => d.ColourId)
                    .HasConstraintName("FK_tblCommonGlobalMessages_tblCommonColours");

                entity.HasOne(d => d.GlobalCategory)
                    .WithMany(p => p.GlobalMessages)
                    .HasForeignKey(d => d.GlobalCategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId");
            });

            modelBuilder.Entity<IncommingMessageEntity>(entity =>
            {
                entity.ToTable("tblTCIncommingMessages");

                entity.Property(e => e.AdditionalData)
                    .IsRequired()
                    .HasMaxLength(2000)
                    .HasComment("Original Message's Description from SP (json's Description)");

                entity.Property(e => e.CloseByMessageId).HasComment("The message (IncommingMessages.Id) that closes the current message");

                entity.Property(e => e.ColourId).HasComment("GlobalMessages.ColourId");

                entity.Property(e => e.GlobalMessageCode)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("GlobalMessages.Code");

                entity.Property(e => e.GlobalMessageId).HasComment("GlobalMessages.Id");

                entity.Property(e => e.LastReceivedUpdate)
                    .HasColumnType("datetime")
                    .HasComment("Date and time the last message update to TC (initially TimeReceived = LastReceivedUpdate)");

                entity.Property(e => e.MessageCatalogeMappingId).HasComment("The manufacturer's message received");

                entity.Property(e => e.MessageReceivedId).HasComment("MessagesReceived.Id");

                entity.Property(e => e.MessageStatus).HasComment("Open/Close");

                entity.Property(e => e.ServicePointId).HasComment("ServicePoint from which the message was received (tblCommonServicePoints.Id)");

                entity.Property(e => e.SeverityId).HasComment("info/warning/error");

                entity.Property(e => e.TimeClosed)
                    .HasColumnType("datetime")
                    .HasComment("Date and time the message was closed by another message");

                entity.Property(e => e.TimeOccured)
                    .HasColumnType("datetime")
                    .HasComment("Date and time the message was created on the machine (json's DateTimeOccured)");

                entity.Property(e => e.TimeReceived)
                    .HasColumnType("datetime")
                    .HasComment("Date and time the message received to TC");

                entity.HasOne(d => d.CloseByMessage)
                    .WithMany(p => p.InverseCloseByMessage)
                    .HasForeignKey(d => d.CloseByMessageId)
                    .HasConstraintName("FK_tblTCIncommingMessages_tblTCIncommingMessages1");

                entity.HasOne(d => d.MessageReceived)
                    .WithMany(p => p.TblTcincommingMessages)
                    .HasForeignKey(d => d.MessageReceivedId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTCIncommingMessages_tblTCMessagesReceived");
            });

            modelBuilder.Entity<MessageCatalogueEntity>(entity =>
            {
                entity.ToTable("tblTCMessageCatalogues");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasComment("Message Catalogue name");
            });

            modelBuilder.Entity<MessageCatalogueMappingEntity>(entity =>
            {
                entity.ToTable("tblTCMessageCatalogueMapping");

                entity.Property(e => e.Description)
                    .HasMaxLength(1000)
                    .HasComment("Message description");

                entity.Property(e => e.GlobalMessageId).HasComment("The Global message that should be displayed to the user");

                entity.Property(e => e.MessageCatalogueId).HasComment("Message Catalogue to which it belongs");

                entity.Property(e => e.OriginalCode)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Message code as it is sent by the machine. Must be unique per message cataloge list");

                entity.HasOne(d => d.GlobalMessage)
                    .WithMany(p => p.TblTcmessageCatalogueMappings)
                    .HasForeignKey(d => d.GlobalMessageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages");

                entity.HasOne(d => d.MessageCatalogue)
                    .WithMany(p => p.TblTcmessageCatalogueMappings)
                    .HasForeignKey(d => d.MessageCatalogueId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMessageCatalogueMapping_tblCommonMessageCatalogues");
            });

            modelBuilder.Entity<MessageCloseByEntity>(entity =>
            {
                entity.HasKey(e => new { e.OriginalCodeId, e.CloseOriginalCodeId })
                    .HasName("PK_tblCommonMessageCloseByOriginalCodeIdCloseOriginalCodeId");

                entity.ToTable("tblTCMessageCloseBy");

                entity.Property(e => e.OriginalCodeId).HasComment("Original Manufacturer's message (the new incoming message id)");

                entity.Property(e => e.CloseOriginalCodeId).HasComment("The closing (older) incoming message Id");

                entity.HasOne(d => d.CloseOriginalCode)
                    .WithMany(p => p.TblTcmessageCloseByCloseOriginalCodes)
                    .HasForeignKey(d => d.CloseOriginalCodeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMessageCloseBy_tblCommonMessageCatalogueMapping1");

                entity.HasOne(d => d.OriginalCode)
                    .WithMany(p => p.TblTcmessageCloseByOriginalCodes)
                    .HasForeignKey(d => d.OriginalCodeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMessageCloseBy_tblCommonMessageCatalogueMapping");
            });

            modelBuilder.Entity<MessageCommentEntity>(entity =>
            {
                entity.ToTable("tblTCMessageComments");

                entity.Property(e => e.Comment)
                    .HasColumnType("ntext")
                    .HasComment("Comments");

                entity.Property(e => e.IncommingMessageId).HasComment("Relation to the received message");

                entity.Property(e => e.TimeStamp)
                    .HasColumnType("datetime")
                    .HasComment("Date and time of insertion");

                entity.Property(e => e.UserId).HasComment("The user who add the comments(needs the users)");

                entity.HasOne(d => d.IncommingMessage)
                    .WithMany(p => p.TblTcmessageComments)
                    .HasForeignKey(d => d.IncommingMessageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tlbCommonMessageComments_tblCommonInCommingMessages");
            });

            modelBuilder.Entity<MessageCustomEntity>(entity =>
            {
                entity.ToTable("tblTCMessageCustom");

                entity.Property(e => e.ClosedByUserId).HasComment("User who close the message(needs the users)");

                entity.Property(e => e.IncommingMessageId).HasComment("Relation to the received message");

                entity.Property(e => e.OpenByUserId).HasComment("User who add the message (needs the users table)");

                entity.Property(e => e.TimeClosed)
                    .HasColumnType("ntext")
                    .HasComment("DateTime of close");

                entity.Property(e => e.TimeOccured)
                    .HasColumnType("datetime")
                    .HasComment("Date and time of insertion");

                entity.HasOne(d => d.IncommingMessage)
                    .WithMany(p => p.TblTcmessageCustoms)
                    .HasForeignKey(d => d.IncommingMessageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tlbCommonMessageCustom_tblCommonInCommingMessages");
            });

            modelBuilder.Entity<MessagesReceivedEntity>(entity =>
            {
                entity.ToTable("tblTCMessagesReceived");

                entity.Property(e => e.CountReceived).HasComment("The number of times the same message receives to TC");

                entity.Property(e => e.ErrorCode)
                    .HasMaxLength(20)
                    .HasComment("the error code");

                entity.Property(e => e.ErrorDescription)
                    .HasMaxLength(1000)
                    .HasComment("the error description if not matched or not inserted into IncomingMessages");

                entity.Property(e => e.IsProcessed).HasComment("true if message is matched and  is inserted into IncomingMessages");

                entity.Property(e => e.MessageId)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Message unique Id created by TMA (Unique Index)");

                entity.Property(e => e.RequestBody)
                    .IsRequired()
                    .HasMaxLength(4000)
                    .HasComment("The raw message (as json) from SP to TC");

                entity.Property(e => e.ResponseBody)
                    .HasMaxLength(4000)
                    .HasComment("The raw message (as json) from TC to SP");

                entity.Property(e => e.TimeReceived)
                    .HasColumnType("datetime")
                    .HasComment("Date and time the message received to TC (first time)");
            });

            modelBuilder.Entity<NotificationHistoryEntity>(entity =>
            {
                entity.ToTable("tblTCNotificationHistory");

                entity.Property(e => e.Id).HasComment("");

                entity.Property(e => e.IncommingMessageId).HasComment("Message that activated the rule");

                entity.Property(e => e.NotificationRuleId).HasComment("The rule that was executed");

                entity.Property(e => e.NotificationTypeId).HasComment("Notification or Reminder");

                entity.Property(e => e.RecipientsBcc)
                    .HasMaxLength(500)
                    .HasColumnName("Recipients_bcc")
                    .IsFixedLength(true)
                    .HasComment("Hidden Notified Recipients");

                entity.Property(e => e.RecipientsCc)
                    .HasMaxLength(500)
                    .HasColumnName("Recipients_cc")
                    .IsFixedLength(true)
                    .HasComment("Notified Recipients of notification");

                entity.Property(e => e.RecipientsTo)
                    .HasMaxLength(500)
                    .HasColumnName("Recipients_to")
                    .IsFixedLength(true)
                    .HasComment("Recipients of notification");

                entity.Property(e => e.TimeStamp).HasComment("Date and time of rule execution");
            });

            modelBuilder.Entity<NotificationsRuleEntity>(entity =>
            {
                entity.ToTable("tblTCNotificationsRules");

                entity.Property(e => e.Description)
                    .HasMaxLength(150)
                    .IsFixedLength(true);

                entity.Property(e => e.HasNotification).HasComment("Indicates that the rule has a notification");

                entity.Property(e => e.HasReminder).HasComment("Indicates that the rule has a reminder");

                entity.Property(e => e.HasSilence).HasComment("Indicates that if a message has been sent for the specific machine and a message within \"SILENCE_HOURS\" hours, then do not activate the rule");

                entity.Property(e => e.InBusinessHour).HasComment("Indicates that notifications should only be sent during machine working hours");

                entity.Property(e => e.InReminderBusinessHour).HasComment("Indicates that reminders should only be sent during machine hours");

                entity.Property(e => e.InheritRecipients).HasComment("If the rule includes notification and reminder, then the reminder to inherit the recipients of the notification");

                entity.Property(e => e.IsRecurrent).HasComment("The reminder should be executed repeatedly");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsFixedLength(true);

                entity.Property(e => e.ReceipentChanelTypeId).HasComment("Email,SMS Channel through which the notification will be sent");

                entity.Property(e => e.RecurrentHours).HasComment("Repeat hours");

                entity.Property(e => e.RecurrentMinutes).HasComment("Repeat minutes");

                entity.Property(e => e.SilenceHours).HasComment("Silence rule for number of hours");

                entity.Property(e => e.SilenceMinutes).HasComment("Silence rule for number of minutes");
            });

            modelBuilder.Entity<NotificationsTemplateEntity>(entity =>
            {
                entity.ToTable("tblTCNotificationsTemplates");

                entity.Property(e => e.Body)
                    .HasColumnType("ntext")
                    .HasComment("Body");

                entity.Property(e => e.DefaultTemplate).HasComment("Indicates that it is the default template");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsFixedLength(true)
                    .HasComment("Template name");

                entity.Property(e => e.ReceipentChanelTypeId).HasComment("Email,SMS");

                entity.Property(e => e.Subject)
                    .HasMaxLength(250)
                    .IsFixedLength(true)
                    .HasComment("Subject");
            });

            modelBuilder.Entity<OutOfOrderDetailEntity>(entity =>
            {
                entity.ToTable("tblTCOutOfOrderDetails");

                entity.Property(e => e.Duration).HasComment("Duration of downtime due to this message in seconds");

                entity.Property(e => e.FromTime).HasComment("start time for this downtime message");

                entity.Property(e => e.IncommingMessageId).HasComment("The message  that caused the downtime");

                entity.Property(e => e.Initiator).HasComment("Indicates that the message is the first of a series of downtime messages that overlap in time");

                entity.Property(e => e.UntilTime).HasComment("Settlement time for this message");

                entity.HasOne(d => d.OutOfOrderSummary)
                    .WithMany(p => p.TblTcoutOfOrderDetails)
                    .HasForeignKey(d => d.OutOfOrderSummaryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonOutOfOrderDetails_tblCommonOutOfOrderSummary");
            });

            modelBuilder.Entity<OutOfOrderRulesDetailEntity>(entity =>
            {
                entity.ToTable("tblTCOutOfOrderRulesDetails");

                entity.Property(e => e.GlobalMessageId).HasComment("");

                entity.HasOne(d => d.GlobalMessage)
                    .WithMany(p => p.TblTcoutOfOrderRulesDetails)
                    .HasForeignKey(d => d.GlobalMessageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages");

                entity.HasOne(d => d.RulesHeader)
                    .WithMany(p => p.TblTcoutOfOrderRulesDetails)
                    .HasForeignKey(d => d.RulesHeaderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonOutOfOrderRulesDetails_tblCommonOutOfOrderRulesHeader");
            });

            modelBuilder.Entity<OutOfOrderRulesGroupEntity>(entity =>
            {
                entity.ToTable("tblTCOutOfOrderRulesGroups");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasComment("Description");

                entity.Property(e => e.IsDefault)
                    .HasColumnName("isDefault")
                    .HasComment("only one record may be default");

                entity.Property(e => e.ServicePointGroupId).HasComment("Service Point Group (0 only for the Default Group)");
            });

            modelBuilder.Entity<OutOfOrderRulesHeaderEntity>(entity =>
            {
                entity.ToTable("tblTCOutOfOrderRulesHeaders");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasComment("Description");

                entity.HasOne(d => d.RulesGroup)
                    .WithMany(p => p.TblTcoutOfOrderRulesHeaders)
                    .HasForeignKey(d => d.RulesGroupId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonOutOfOrderRulesHeader_tblTCOutOfOrderRulesGroups");
            });

            modelBuilder.Entity<OutOfOrderSummaryEntity>(entity =>
            {
                entity.ToTable("tblTCOutOfOrderSummary");

                entity.Property(e => e.ActualOperationTime).HasComment("Actual operating time in seconds");

                entity.Property(e => e.ExpectedOperationTime).HasComment("Predicted operating time in seconds");

                entity.Property(e => e.OperationDate).HasComment("Date");

                entity.Property(e => e.ServicePointId).HasComment("ServicePointId");
            });

            modelBuilder.Entity<TotalCareServicePointEntity>(entity =>
            {
                entity.ToTable("tblTCServicePoints");

                entity.HasIndex(e => e.Id, "IX_tblTCServicePoints");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("tblCommonServicePoints.Code (Unique Index)");

                entity.Property(e => e.MessageCatalogueId).HasComment("MessageCatalogues.Id");

                entity.Property(e => e.ServicePointId).HasComment("tblCommonServicePoints.Id (Unique Index)");

                entity.Property(e => e.Status).HasComment("All Fine=0/Out of order=1/Working with errors=2/Needs attention=3/unknown=-1");

                entity.Property(e => e.TimeStatusChanged)
                    .HasColumnType("datetime")
                    .HasComment("Date and time the status has changed");

                entity.HasOne(d => d.MessageCatalogue)
                    .WithMany(p => p.TblTcservicePoints)
                    .HasForeignKey(d => d.MessageCatalogueId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblTCServicePoints_tblTCMessageCatalogues");
            });

            OnModelCreatingPartial(modelBuilder);

            OnCommonFoundationModelCreation(modelBuilder);
        }

        

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
