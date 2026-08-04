using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class InitialMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblTCColours",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColourB = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false, comment: "backgound color (RGB)"),
                    ColourF = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false, comment: "foregound color (RGB)"),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "description")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCColours", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCGlobalCategories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Category description"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true, comment: "Parent Id into the tree. If ParentId is null then is a root item"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCGlobalCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonGlobalCategories_tblCommonGlobalCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "tblTCGlobalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCMessageCatalogues",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Message Catalogue name"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCMessageCatalogues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCMessagesReceived",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Message unique Id created by TMA (Unique Index)"),
                    RequestBody = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false, comment: "The raw message (as json) from SP to TC"),
                    IsProcessed = table.Column<bool>(type: "bit", nullable: false, comment: "true if message is matched and  is inserted into IncomingMessages"),
                    ErrorCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "the error code"),
                    ErrorDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "the error description if not matched or not inserted into IncomingMessages"),
                    ResponseBody = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true, comment: "The raw message (as json) from TC to SP"),
                    TimeReceived = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time the message received to TC (first time)"),
                    CountReceived = table.Column<int>(type: "int", nullable: false, comment: "The number of times the same message receives to TC")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCMessagesReceived", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCNotificationHistory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false, comment: "")
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotificationRuleId = table.Column<long>(type: "bigint", nullable: false, comment: "The rule that was executed"),
                    TimeStamp = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Date and time of rule execution"),
                    IncommingMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "Message that activated the rule"),
                    Recipients_to = table.Column<string>(type: "nchar(500)", fixedLength: true, maxLength: 500, nullable: true, comment: "Recipients of notification"),
                    Recipients_cc = table.Column<string>(type: "nchar(500)", fixedLength: true, maxLength: 500, nullable: true, comment: "Notified Recipients of notification"),
                    Recipients_bcc = table.Column<string>(type: "nchar(500)", fixedLength: true, maxLength: 500, nullable: true, comment: "Hidden Notified Recipients"),
                    NotificationTypeId = table.Column<int>(type: "int", nullable: true, comment: "Notification or Reminder")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCNotificationHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCNotificationsRules",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nchar(150)", fixedLength: true, maxLength: 150, nullable: true),
                    NotificationRecipientsGroupId = table.Column<long>(type: "bigint", nullable: true),
                    ReminderRecipientsGroupId = table.Column<long>(type: "bigint", nullable: true),
                    ServicePointGroupId = table.Column<long>(type: "bigint", nullable: true),
                    MessageGroupId = table.Column<long>(type: "bigint", nullable: true),
                    NotificationTempateId = table.Column<long>(type: "bigint", nullable: true),
                    ReminderTempateId = table.Column<long>(type: "bigint", nullable: true),
                    IsRecurrent = table.Column<bool>(type: "bit", nullable: true, comment: "The reminder should be executed repeatedly"),
                    RecurrentHours = table.Column<int>(type: "int", nullable: true, comment: "Repeat hours"),
                    RecurrentMinutes = table.Column<int>(type: "int", nullable: true, comment: "Repeat minutes"),
                    HasSilence = table.Column<bool>(type: "bit", nullable: true, comment: "Indicates that if a message has been sent for the specific machine and a message within \"SILENCE_HOURS\" hours, then do not activate the rule"),
                    SilenceHours = table.Column<int>(type: "int", nullable: true, comment: "Silence rule for number of hours"),
                    SilenceMinutes = table.Column<int>(type: "int", nullable: true, comment: "Silence rule for number of minutes"),
                    InBusinessHour = table.Column<bool>(type: "bit", nullable: true, comment: "Indicates that notifications should only be sent during machine working hours"),
                    InReminderBusinessHour = table.Column<bool>(type: "bit", nullable: true, comment: "Indicates that reminders should only be sent during machine hours"),
                    InheritRecipients = table.Column<bool>(type: "bit", nullable: true, comment: "If the rule includes notification and reminder, then the reminder to inherit the recipients of the notification"),
                    HasNotification = table.Column<bool>(type: "bit", nullable: true, comment: "Indicates that the rule has a notification"),
                    HasReminder = table.Column<bool>(type: "bit", nullable: true, comment: "Indicates that the rule has a reminder"),
                    ReceipentChanelTypeId = table.Column<int>(type: "int", nullable: true, comment: "Email,SMS Channel through which the notification will be sent")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCNotificationsRules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCNotificationsTemplates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nchar(50)", fixedLength: true, maxLength: 50, nullable: false, comment: "Template name"),
                    Subject = table.Column<string>(type: "nchar(250)", fixedLength: true, maxLength: 250, nullable: true, comment: "Subject"),
                    Body = table.Column<string>(type: "ntext", nullable: true, comment: "Body"),
                    ReceipentChanelTypeId = table.Column<int>(type: "int", nullable: false, comment: "Email,SMS"),
                    DefaultTemplate = table.Column<bool>(type: "bit", nullable: false, comment: "Indicates that it is the default template")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCNotificationsTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCOutOfOrderRulesGroups",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Description"),
                    isDefault = table.Column<bool>(type: "bit", nullable: true, comment: "only one record may be default"),
                    ServicePointGroupId = table.Column<long>(type: "bigint", nullable: true, comment: "Service Point Group (0 only for the Default Group)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCOutOfOrderRulesGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCOutOfOrderSummary",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false, comment: "ServicePointId"),
                    OperationDate = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Date"),
                    ExpectedOperationTime = table.Column<int>(type: "int", nullable: true, comment: "Predicted operating time in seconds"),
                    ActualOperationTime = table.Column<int>(type: "int", nullable: true, comment: "Actual operating time in seconds")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCOutOfOrderSummary", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTCGlobalMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    GlobalCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Global Message Code. It is the code that is displayed to the user"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, comment: "Description"),
                    ColourId = table.Column<long>(type: "bigint", nullable: true, comment: "The color of the message"),
                    SeverityId = table.Column<short>(type: "smallint", nullable: false, comment: "info=100 /warning=200 /error=300"),
                    SourceId = table.Column<long>(type: "bigint", nullable: false, comment: "0=System Messages, 1=Application Messages, 2=User Messages"),
                    GlobalCategoryId = table.Column<long>(type: "bigint", nullable: false, comment: "Global Category Id the global message belongs to"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCGlobalMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonGlobalMessages_tblCommonColours",
                        column: x => x.ColourId,
                        principalTable: "tblTCColours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonGlobalMessages_tblCommonGlobalCategories_GlobalCategoryId",
                        column: x => x.GlobalCategoryId,
                        principalTable: "tblTCGlobalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCServicePoints",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false, comment: "tblCommonServicePoints.Id (Unique Index)"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "tblCommonServicePoints.Code (Unique Index)"),
                    Status = table.Column<short>(type: "smallint", nullable: false, comment: "All Fine=0/Out of order=1/Working with errors=2/Needs attention=3/unknown=-1"),
                    MessageCatalogeId = table.Column<long>(type: "bigint", nullable: false, comment: "MessageCatalogues.Id"),
                    TimeStatusChanged = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time the status has changed")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCServicePoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCServicePoints_tblTCMessageCatalogues",
                        column: x => x.MessageCatalogeId,
                        principalTable: "tblTCMessageCatalogues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCIncommingMessages",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointId = table.Column<long>(type: "bigint", nullable: false, comment: "ServicePoint from which the message was received (tblCommonServicePoints.Id)"),
                    MessageCatalogeMappingId = table.Column<long>(type: "bigint", nullable: false, comment: "The manufacturer's message received"),
                    TimeOccured = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time the message was created on the machine (json's DateTimeOccured)"),
                    TimeReceived = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time the message received to TC"),
                    LastReceivedUpdate = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time the last message update to TC (initially TimeReceived = LastReceivedUpdate)"),
                    TimeClosed = table.Column<DateTime>(type: "datetime", nullable: true, comment: "Date and time the message was closed by another message"),
                    AdditionalData = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false, comment: "Original Message's Description from SP (json's Description)"),
                    MessageStatus = table.Column<bool>(type: "bit", nullable: false, comment: "Open/Close"),
                    SeverityId = table.Column<short>(type: "smallint", nullable: false, comment: "info/warning/error"),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "GlobalMessages.Id"),
                    GlobalMessageCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "GlobalMessages.Code"),
                    ColourId = table.Column<long>(type: "bigint", nullable: false, comment: "GlobalMessages.ColourId"),
                    MessageReceivedId = table.Column<long>(type: "bigint", nullable: false, comment: "MessagesReceived.Id"),
                    CloseByMessageId = table.Column<long>(type: "bigint", nullable: true, comment: "The message (IncommingMessages.Id) that closes the current message")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCIncommingMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblTCIncommingMessages_tblTCIncommingMessages1",
                        column: x => x.CloseByMessageId,
                        principalTable: "tblTCIncommingMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblTCIncommingMessages_tblTCMessagesReceived",
                        column: x => x.MessageReceivedId,
                        principalTable: "tblTCMessagesReceived",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCOutOfOrderRulesHeaders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RulesGroupId = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "Description")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCOutOfOrderRulesHeaders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonOutOfOrderRulesHeader_tblTCOutOfOrderRulesGroups",
                        column: x => x.RulesGroupId,
                        principalTable: "tblTCOutOfOrderRulesGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCOutOfOrderDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OutOfOrderSummaryId = table.Column<long>(type: "bigint", nullable: false),
                    IncommingMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "The message  that caused the downtime"),
                    Duration = table.Column<int>(type: "int", nullable: false, comment: "Duration of downtime due to this message in seconds"),
                    FromTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "start time for this downtime message"),
                    UntilTime = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Settlement time for this message"),
                    Initiator = table.Column<bool>(type: "bit", nullable: true, comment: "Indicates that the message is the first of a series of downtime messages that overlap in time")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCOutOfOrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonOutOfOrderDetails_tblCommonOutOfOrderSummary",
                        column: x => x.OutOfOrderSummaryId,
                        principalTable: "tblTCOutOfOrderSummary",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCMessageCatalogueMapping",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OriginalCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Message code as it is sent by the machine. Must be unique per message cataloge list"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "Message description"),
                    MessageCatalogueId = table.Column<long>(type: "bigint", nullable: false, comment: "Message Catalogue to which it belongs"),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "The Global message that should be displayed to the user"),
                    AllowDuplicateMsg = table.Column<byte>(type: "tinyint", nullable: false, comment: "0: never, 1: only if description is deferent, 2: allways"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCMessageCatalogueMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMessageCatalogueMapping_tblCommonGlobalMessages",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonMessageCatalogueMapping_tblCommonMessageCatalogues",
                        column: x => x.MessageCatalogueId,
                        principalTable: "tblTCMessageCatalogues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCMessageComments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncommingMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "Relation to the received message"),
                    UserId = table.Column<long>(type: "bigint", nullable: false, comment: "The user who add the comments(needs the users)"),
                    TimeStamp = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time of insertion"),
                    Comments = table.Column<string>(type: "ntext", nullable: true, comment: "Comments")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCMessageComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tlbCommonMessageComments_tblCommonInCommingMessages",
                        column: x => x.IncommingMessageId,
                        principalTable: "tblTCIncommingMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCMessageCustom",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncommingMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "Relation to the received message"),
                    OpenByUserId = table.Column<long>(type: "bigint", nullable: false, comment: "User who add the message (needs the users table)"),
                    TimeOccured = table.Column<DateTime>(type: "datetime", nullable: false, comment: "Date and time of insertion"),
                    TimeClosed = table.Column<string>(type: "ntext", nullable: true, comment: "DateTime of close"),
                    ClosedByUserId = table.Column<long>(type: "bigint", nullable: true, comment: "User who close the message(needs the users)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCMessageCustom", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tlbCommonMessageCustom_tblCommonInCommingMessages",
                        column: x => x.IncommingMessageId,
                        principalTable: "tblTCIncommingMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCOutOfOrderRulesDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RulesHeaderId = table.Column<long>(type: "bigint", nullable: false),
                    GlobalMessageId = table.Column<long>(type: "bigint", nullable: false, comment: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTCOutOfOrderRulesDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonOutOfOrderRulesDetails_tblCommonGlobalMessages",
                        column: x => x.GlobalMessageId,
                        principalTable: "tblTCGlobalMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonOutOfOrderRulesDetails_tblCommonOutOfOrderRulesHeader",
                        column: x => x.RulesHeaderId,
                        principalTable: "tblTCOutOfOrderRulesHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblTCMessageCloseBy",
                columns: table => new
                {
                    OriginalCodeId = table.Column<long>(type: "bigint", nullable: false, comment: "Original Manufacturer's message (the new incoming message id)"),
                    CloseOriginalCodeId = table.Column<long>(type: "bigint", nullable: false, comment: "The closing (older) incoming message Id"),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMessageCloseByOriginalCodeIdCloseOriginalCodeId", x => new { x.OriginalCodeId, x.CloseOriginalCodeId });
                    table.ForeignKey(
                        name: "FK_tblCommonMessageCloseBy_tblCommonMessageCatalogueMapping",
                        column: x => x.OriginalCodeId,
                        principalTable: "tblTCMessageCatalogueMapping",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonMessageCloseBy_tblCommonMessageCatalogueMapping1",
                        column: x => x.CloseOriginalCodeId,
                        principalTable: "tblTCMessageCatalogueMapping",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblTCGlobalCategories_ParentId",
                table: "tblTCGlobalCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCGlobalMessages_ColourId",
                table: "tblTCGlobalMessages",
                column: "ColourId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCGlobalMessages_GlobalCategoryId",
                table: "tblTCGlobalMessages",
                column: "GlobalCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCIncommingMessages_CloseByMessageId",
                table: "tblTCIncommingMessages",
                column: "CloseByMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCIncommingMessages_MessageReceivedId",
                table: "tblTCIncommingMessages",
                column: "MessageReceivedId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageCatalogueMapping_GlobalMessageId",
                table: "tblTCMessageCatalogueMapping",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageCatalogueMapping_MessageCatalogueId",
                table: "tblTCMessageCatalogueMapping",
                column: "MessageCatalogueId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageCloseBy_CloseOriginalCodeId",
                table: "tblTCMessageCloseBy",
                column: "CloseOriginalCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageComments_IncommingMessageId",
                table: "tblTCMessageComments",
                column: "IncommingMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCMessageCustom_IncommingMessageId",
                table: "tblTCMessageCustom",
                column: "IncommingMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCOutOfOrderDetails_OutOfOrderSummaryId",
                table: "tblTCOutOfOrderDetails",
                column: "OutOfOrderSummaryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCOutOfOrderRulesDetails_GlobalMessageId",
                table: "tblTCOutOfOrderRulesDetails",
                column: "GlobalMessageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCOutOfOrderRulesDetails_RulesHeaderId",
                table: "tblTCOutOfOrderRulesDetails",
                column: "RulesHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCOutOfOrderRulesHeaders_RulesGroupId",
                table: "tblTCOutOfOrderRulesHeaders",
                column: "RulesGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicePoints",
                table: "tblTCServicePoints",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCServicePoints_MessageCatalogeId",
                table: "tblTCServicePoints",
                column: "MessageCatalogeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblTCMessageCloseBy");

            migrationBuilder.DropTable(
                name: "tblTCMessageComments");

            migrationBuilder.DropTable(
                name: "tblTCMessageCustom");

            migrationBuilder.DropTable(
                name: "tblTCNotificationHistory");

            migrationBuilder.DropTable(
                name: "tblTCNotificationsRules");

            migrationBuilder.DropTable(
                name: "tblTCNotificationsTemplates");

            migrationBuilder.DropTable(
                name: "tblTCOutOfOrderDetails");

            migrationBuilder.DropTable(
                name: "tblTCOutOfOrderRulesDetails");

            migrationBuilder.DropTable(
                name: "tblTCServicePoints");

            migrationBuilder.DropTable(
                name: "tblTCMessageCatalogueMapping");

            migrationBuilder.DropTable(
                name: "tblTCIncommingMessages");

            migrationBuilder.DropTable(
                name: "tblTCOutOfOrderSummary");

            migrationBuilder.DropTable(
                name: "tblTCOutOfOrderRulesHeaders");

            migrationBuilder.DropTable(
                name: "tblTCGlobalMessages");

            migrationBuilder.DropTable(
                name: "tblTCMessageCatalogues");

            migrationBuilder.DropTable(
                name: "tblTCMessagesReceived");

            migrationBuilder.DropTable(
                name: "tblTCOutOfOrderRulesGroups");

            migrationBuilder.DropTable(
                name: "tblTCColours");

            migrationBuilder.DropTable(
                name: "tblTCGlobalCategories");
        }
    }
}
