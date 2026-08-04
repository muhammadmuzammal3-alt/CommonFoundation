using CF.Domain.Core.Entities;
using CF.Domain.Core.Entities.AppContainer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.DataEncryption;
using System;

#nullable disable

namespace CF.Domain.Core
{
    /// <summary>
    /// The foundation db context.
    /// </summary>
    public class CFDbContext : IdentityDbContext<UserAuthEntity>
    {
        private readonly IEncryptionProvider _provider;

        /// <summary>
        /// Initializes a new instance of the <see cref="CFDbContext"/> class.
        /// </summary>
        /// <param name="options">The options.</param>
        /// <param name="encryptionProvider">The encryption provider.</param>
        public CFDbContext(DbContextOptions<CFDbContext> options,
            IEncryptionProvider encryptionProvider)
            : base(options)
        {
            _provider = encryptionProvider;
            ChangeTracker.LazyLoadingEnabled = false;
        }

        /// <summary>
        /// Gets or sets the applications.
        /// </summary>
        public DbSet<ApplicationEntity> Applications { get; set; }

        /// <summary>
        /// Gets or sets the user screen preferences.
        /// </summary>
        public DbSet<UserScreenPreferenceEntity> UserScreenPreferences { get; set; }

        /// <summary>
        /// Gets or sets the addresses.
        /// </summary>
        public DbSet<AddressEntity> Addresses { get; set; }

        /// <summary>
        /// Gets or sets the cities.
        /// </summary>
        public DbSet<CityEntity> Cities { get; set; }

        /// <summary>
        /// Gets or sets the countries.
        /// </summary>
        public DbSet<CountryEntity> Countries { get; set; }

        /// <summary>
        /// Gets or sets the counties.
        /// </summary>
        public DbSet<CountyEntity> Counties { get; set; }

        /// <summary>
        /// Gets or sets the geographical depts.
        /// </summary>
        public DbSet<GeographicalDeptEntity> GeographicalDepts { get; set; }

        /// <summary>
        /// Gets or sets the holiday profiles.
        /// </summary>
        public DbSet<HolidayProfileEntity> HolidayProfiles { get; set; }

        /// <summary>
        /// Gets or sets the holiday profiles detail.
        /// </summary>
        public DbSet<HolidayProfileDetailEntity> HolidayProfilesDetail { get; set; }

        /// <summary>
        /// Gets or sets the Machines.
        /// </summary>
        public DbSet<MachineEntity> Machines { get; set; }

        /// <summary>
        /// Gets or sets the Machine families.
        /// </summary>
        public DbSet<MachineFamilyEntity> MachineFamilies { get; set; }

        /// <summary>
        /// Gets or sets the Machine models.
        /// </summary>
        public DbSet<MachineModelEntity> MachineModels { get; set; }

        /// <summary>
        /// Gets or sets the Machine model images.
        /// </summary>
        public DbSet<MachineModelImageEntity> MachineModelImages { get; set; }

        /// <summary>
        /// Gets or sets the Machine model peripherals.
        /// </summary>
        public DbSet<MachineModelPeripheralEntity> MachineModelPeripherals { get; set; }

        /// <summary>
        /// Gets or sets the locations.
        /// </summary>
        public DbSet<LocationEntity> Locations { get; set; }

        /// <summary>
        /// Gets or sets the organizations.
        /// </summary>
        public DbSet<OrganizationEntity> Organizations { get; set; }

        /// <summary>
        /// Gets or sets the organization types.
        /// </summary>
        public DbSet<OrganizationTypeEntity> OrganizationTypes { get; set; }

        /// <summary>
        /// Gets or sets the peripherals.
        /// </summary>
        public DbSet<PeripheralEntity> Peripherals { get; set; }

        /// <summary>
        /// Gets or sets the peripherals types.
        /// </summary>
        public DbSet<PeripheralsTypeEntity> PeripheralsTypes { get; set; }

        /// <summary>
        /// Gets or sets the working schedules.
        /// </summary>
        public DbSet<WorkingScheduleEntity> WorkingSchedules { get; set; }

        /// <summary>
        /// Gets or sets the working schedules detail.
        /// </summary>
        public DbSet<WorkingScheduleDetailEntity> WorkingSchedulesDetail { get; set; }

        /// <summary>
        /// Gets or sets the users.
        /// </summary>
        new public DbSet<UserEntity> Users { get; set; }

        /// <summary>
        /// Gets or sets the user groups.
        /// </summary>
        public DbSet<UserGroupEntity> UserGroups { get; set; }

        /// <summary>
        /// Gets or sets the user types.
        /// </summary>
        public DbSet<UserTypeEntity> UserTypes { get; set; }

        /// <summary>
        /// Gets or sets the user auth.
        /// </summary>
        public DbSet<UserAuthEntity> UserAuth { get; set; }

        /// <summary>
        /// Gets or sets the roles.
        /// </summary>
        new public DbSet<RoleEntity> Roles { get; set; }

        /// <summary>
        /// Gets or sets the user roles.
        /// </summary>
        new public DbSet<UserRoleEntity> UserRoles { get; set; }

        /// <summary>
        /// Gets or sets the screens.
        /// </summary>
        public DbSet<ScreenEntity> Screens { get; set; }

        /// <summary>
        /// Gets or sets the screen elements.
        /// </summary>
        public DbSet<ScreenElementEntity> ScreenElements { get; set; }

        /// <summary>
        /// Gets or sets the role screen.
        /// </summary>
        public DbSet<RoleScreenEntity> RoleScreen { get; set; }

        /// <summary>
        /// Gets or sets the Role Application.
        /// </summary>
        public DbSet<RoleApplicationEntity> RoleApplication { get; set; }

        /// <summary>
        /// Gets or sets the role screen element.
        /// </summary>
        public DbSet<RoleScreenElementEntity> RoleScreenElement { get; set; }

        /// <summary>
        /// Gets or sets the user preferences.
        /// </summary>
        public DbSet<UserPreferencesEntity> UserPreferences { get; set; }

        /// <summary>
        /// Gets or sets the column preferences.
        /// </summary>
        public DbSet<ColumnPreferenceEntity> ColumnPreferences { get; set; }

        /// <summary>
        /// Gets or sets the machine configurations.
        /// </summary>
        public DbSet<MachineConfigurationEntity> MachineConfigurations { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration images.
        /// </summary>
        public DbSet<MachineConfigurationImageEntity> MachineConfigurationImages { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration peripherals.
        /// </summary>
        public DbSet<MachineConfigurationPeripheralEntity> MachineConfigurationPeripherals { get; set; }

        /// <summary>
        /// Gets or sets the machine images.
        /// </summary>
        public DbSet<MachineImageEntity> MachineImages { get; set; }

        /// <summary>
        /// Gets or sets the machine configuration history.
        /// </summary>
        public DbSet<MachineConfigurationHistoryEntity> MachineConfigurationHistory { get; set; }

        /// <summary>
        /// Gets or sets the inactivation reasons.
        /// </summary>
        public DbSet<InactivationReasonEntity> InactivationReasons { get; set; }

        /// <summary>
        /// Gets or sets the service points.
        /// </summary>
        public DbSet<ServicePointEntity> ServicePoints { get; set; }

        /// <summary>
        /// Gets or sets the service point machine history.
        /// </summary>
        public DbSet<ServicePointMachineHistoryEntity> ServicePointMachineHistory { get; set; }

        /// <summary>
        /// Gets or sets the service point groups.
        /// </summary>
        public DbSet<ServicePointGroupEntity> ServicePointGroups { get; set; }

        /// <summary>
        /// Gets or sets the service point group service points.
        /// </summary>
        public DbSet<ServicePointGroupSPEntity> ServicePointGroupSPs { get; set; }

        /// <summary>
        /// Gets or sets the screen columns.
        /// </summary>
        public DbSet<ScreenColumnEntity> ScreenColumns { get; set; }

        /// <summary>
        /// Gets or sets the role screen columns.
        /// </summary>
        public DbSet<RoleScreenColumnEntity> RoleScreenColumns { get; set; }

        /// <summary>
        /// Gets or sets the user group service point groups.
        /// </summary>
        public DbSet<UserGroupServicePointGroupEntity> UserGroupServicePointGroups { get; set; }

        /// <summary>
        /// Gets or sets the user group users.
        /// </summary>
        public DbSet<UserGroupUserEntity> UserGroupUsers { get; set; }

        /// <summary>
        /// Gets or sets the user group users.
        /// </summary>
        public DbSet<ReportEntity> Reports { get; set; }

        /// <summary>
        /// Gets or sets the user group users.
        /// </summary>
        public DbSet<ReportTypeEntity> ReportType { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<RolesReportEntity> RolesReport { get; set; }

        /// <summary>
        /// Gets or sets the user DateFormat.
        /// </summary>
        public DbSet<DateFormatEntity> DateFormat { get; set; }

        /// <summary>
        /// Gets or sets the user DateFormat.
        /// </summary>
        public DbSet<ThousandSeparatorEntity> ThousandSeparator { get; set; }

        /// <summary>
        /// Gets or sets Localization.
        /// </summary>
        public DbSet<LocalizationEntity> Localization { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ServicePointActivationHistoryEntity> ServicePointActivationHistory { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactEntity> Contact { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactTypeEntity> ContactType { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactContactTypeEntity> ContactContactType { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactOrganizationEntity> ContactOrganization { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactServicePointEntity> ContactServicePoint { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactLocationEntity> ContactLocation { get; set; }

        /// <summary>
        /// Gets or sets the user Roles Report.
        /// </summary>
        public DbSet<ContactServicePointGroupEntity> ContactServicePointGroup { get; set; }

        /// <summary>
        /// Gets or sets the EmailAlert.
        /// </summary>
        public DbSet<EmailAlertEntity> EmailAlert { get; set; }

        /// <summary>
        /// Gets or sets the SMSAlert.
        /// </summary>
        public DbSet<SMSAlertEntity> SMSAlert { get; set; }

        /// <summary>
        /// Gets or sets the ViberAlert.
        /// </summary>
        public DbSet<ViberAlertEntity> ViberAlert { get; set; }

        /// <summary>
        /// Gets or sets the ConnectionSecurity.
        /// </summary>
        public DbSet<ConnectionSecurityEntity> ConnectionSecurity { get; set; }
        
        /// <summary>
        /// Gets or sets the ConnectionSecurity.
        /// </summary>
        public DbSet<EncodingEntity> Encoding { get; set; }

        /// <summary>
        /// Gets or sets the Vendor.
        /// </summary>
        public DbSet<VendorEntity> Vendor { get; set; }

        /// <summary>
        /// Gets or sets the UserScreenPageSizePreference.
        /// </summary>
        public DbSet<UserScreenPageSizePreferenceEntity> UserScreenPageSizePreference { get; set; }

        /// <summary>
        /// Gets or sets the FilterPreference.
        /// </summary>
        public DbSet<FilterPreferenceEntity> FilterPreference { get; set; }

        /// <summary>
        /// Ons the model creating.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Requires for encrypting and decrypting columns
            modelBuilder.UseEncryption(_provider);

            modelBuilder.HasAnnotation("Relational:Collation", "Greek_CI_AS");

            base.OnModelCreating(modelBuilder);

            BuildFoundationDatabase(modelBuilder);

            BuildAuthUsersModels(modelBuilder);

            BuildChangesInModel(modelBuilder);

            BuildColumnPreferencesModel(modelBuilder);

            BuildMachineConfigurationsModel(modelBuilder);

            BuildColumnPrivilegesModel(modelBuilder);

            BuildColumnChangesModel(modelBuilder);

            BuildLocalizationModel(modelBuilder);
        }

        /// <summary>
        /// Build localization model
        /// </summary>
        /// <param name="modelBuilder"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void BuildLocalizationModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LocalizationEntity>(entity =>
            {
                entity.Property(e => e.Key).IsRequired();
                entity.Property(e => e.English).IsRequired();
            });
        }

        /// <summary>
        /// Builds the column privileges model.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        private static void BuildColumnChangesModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ReportTypeEntity>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(50);
            });
            modelBuilder.Entity<ReportEntity>(entity =>
            {
                entity.Property(e => e.ReportName).HasMaxLength(50);
                entity.Property(e => e.ReportMenuName).HasMaxLength(50);
                entity.Property(e => e.DataSourceName).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(100);
                entity.Property(e => e.XmlContent).HasColumnType("nvarchar(max)");
            });
            modelBuilder.Entity<OrganizationEntity>(entity =>
            {
                entity.Property(e => e.ReportHeader1).HasMaxLength(50);
                entity.Property(e => e.ReportHeader2).HasMaxLength(50);
                entity.Property(e => e.ReportHeader3).HasMaxLength(50);
                entity.Property(e => e.FilePath).HasMaxLength(256);
            });
        }
        /// <summary>
        /// Builds the column privileges model.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        private static void BuildColumnPrivilegesModel(ModelBuilder modelBuilder)
        {
            //
            modelBuilder.Entity<ReportTypeEntity>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(50);
            });
            modelBuilder.Entity<ReportEntity>(entity =>
            {
                entity.Property(e => e.ReportName).HasMaxLength(50);
                entity.Property(e => e.ReportMenuName).HasMaxLength(50);
                entity.Property(e => e.DataSourceName).HasMaxLength(50);
                entity.Property(e => e.XmlContent).HasMaxLength(100);  //?
                entity.Property(e => e.Description).HasMaxLength(100);
            });
            //

            modelBuilder.Entity<ScreenColumnEntity>(entity =>
            {
                entity.Property(e => e.ColumnName).HasMaxLength(50);
            });
        }

        /// <summary>
        /// Builds the machine configurations model.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        private static void BuildMachineConfigurationsModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MachineConfigurationEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineConfigurations");
                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Code).HasMaxLength(50);
            });

            modelBuilder.Entity<MachineConfigurationImageEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineConfigurationImages");
                entity.Property(e => e.FilePath).HasMaxLength(256);
            });

            modelBuilder.Entity<MachineConfigurationPeripheralEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineConfigurationPeripherals");
            });

            modelBuilder.Entity<MachineImageEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineImages");
                entity.Property(e => e.FilePath).HasMaxLength(256);
            });

            modelBuilder.Entity<MachineConfigurationHistoryEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineConfigurationHistory");
            });

            modelBuilder.Entity<InactivationReasonEntity>(entity =>
            {
                entity.ToTable("tblCommonInactivationReasons");
                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Code).HasMaxLength(50);
            });

            modelBuilder.Entity<ServicePointEntity>(entity =>
            {
                entity.ToTable("tblCommonServicePoints");
                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Code).HasMaxLength(50);
                entity.Property(e => e.IPAddress).HasMaxLength(50);
                entity.Property(e => e.ComputerName).HasMaxLength(50);
            });

            modelBuilder.Entity<ServicePointMachineHistoryEntity>(entity =>
            {
                entity.ToTable("tblCommonServicePointMachineHistory");
            });

            modelBuilder.Entity<ServicePointGroupEntity>(entity =>
            {
                entity.ToTable("tblCommonServicePointGroups");
                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Code).HasMaxLength(50);
            });

            modelBuilder.Entity<ServicePointGroupSPEntity>(entity =>
            {
                entity.ToTable("tblCommonServicePointGroupSPs");
            });

            modelBuilder.Entity<ServicePointActivationHistoryEntity>(entity =>
            {
                entity.ToTable("tblCommonServicePointActivationHistories");
            });
            
            modelBuilder.Entity<DateFormatEntity>(entity =>
            {
                entity.ToTable("tblCommonDateFormates");
            });

            modelBuilder.Entity<ThousandSeparatorEntity>(entity =>
            {
                entity.ToTable("tblCommonThousandSeparators");
            });

            modelBuilder.Entity<LocalizationEntity>(entity =>
            {
                entity.ToTable("tblCommonLocalizations");
            });

            modelBuilder.Entity<ContactEntity>(entity =>
            {
                entity.ToTable("tblCommonContacts");
            });

            modelBuilder.Entity<ContactTypeEntity>(entity =>
            {
                entity.ToTable("tblCommonContactTypes");
            });

            modelBuilder.Entity<ContactContactTypeEntity>(entity =>
            {
                entity.ToTable("tblCommonContactContactTypes");
            });

            modelBuilder.Entity<ContactOrganizationEntity>(entity =>
            {
                entity.ToTable("tblCommonContactOrganizations");
            });

            modelBuilder.Entity<ContactServicePointEntity>(entity =>
            {
                entity.ToTable("tblCommonContactServicePoints");
            });

            modelBuilder.Entity<ContactLocationEntity>(entity =>
            {
                entity.ToTable("tblCommonContactLocations");
            });

            modelBuilder.Entity<ContactServicePointGroupEntity>(entity =>
            {
                entity.ToTable("tblCommonContactServicePointGroups");
            });

            modelBuilder.Entity<EmailAlertEntity>(entity =>
            {
                entity.ToTable("tblCommonEmailAlerts");
            });

            modelBuilder.Entity<SMSAlertEntity>(entity =>
            {
                entity.ToTable("tblCommonSMSAlerts");
            });

            modelBuilder.Entity<ViberAlertEntity>(entity =>
            {
                entity.ToTable("tblCommonViberAlerts");
            });

            modelBuilder.Entity<ConnectionSecurityEntity>(entity =>
            {
                entity.ToTable("tblCommonConnectionSecurities");
            });

            modelBuilder.Entity<EncodingEntity>(entity =>
            {
                entity.ToTable("tblCommonEncodings");
            });

            modelBuilder.Entity<VendorEntity>(entity =>
            {
                entity.ToTable("tblCommonVendors");
            });

            modelBuilder.Entity<UserScreenPageSizePreferenceEntity>(entity =>
            {
                entity.ToTable("tblCommonUserScreenPageSizePreferences");
            });

            modelBuilder.Entity<FilterPreferenceEntity>(entity =>
            {
                entity.ToTable("tblCommonFilterPreferences");
            });
        }

        /// <summary>
        /// Builds the column preferences model.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        private static void BuildColumnPreferencesModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ColumnPreferenceEntity>(entity =>
            {
                entity.Property(e => e.ColumnName).HasMaxLength(50);
            });
        }

        /// <summary>
        /// Build small required changes in the model
        /// </summary>
        /// <param name="modelBuilder"></param>
        private static void BuildChangesInModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MachineModelImageEntity>(entity =>
            {
                entity.Property(e => e.FilePath).HasMaxLength(256);
            });

            modelBuilder.Entity<AddressEntity>(entity =>
            {
                entity.Property(e => e.PostCode).HasMaxLength(50);
            });
        }

        /// <summary>
        /// Builds the foundation database.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        static void BuildFoundationDatabase(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AddressEntity>(entity =>
            {
                entity.ToTable("tblCommonAddresses");

                entity.Property(e => e.Latitude).HasColumnType("decimal(12, 6)");

                entity.Property(e => e.Longitude).HasColumnType("decimal(12, 6)");

                entity.Property(e => e.StreetName).HasMaxLength(50);

                entity.Property(e => e.StreetNumber).HasMaxLength(50);

                entity.Property(e => e.StateProvinceRegion).HasMaxLength(50);

                entity.HasOne(d => d.City)
                    .WithMany(p => p.Addresses)
                    .HasForeignKey(d => d.CityId)
                    .HasConstraintName("FK_tblAddresses_tblCities");
            });

            modelBuilder.Entity<ReportEntity>(entity =>
            {
                entity.ToTable("Reports");
                entity.Property(e => e.DataSourceName).HasMaxLength(100);
            });

            modelBuilder.Entity<CityEntity>(entity =>
            {
                entity.ToTable("tblCommonCities");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameLatin)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.County)
                    .WithMany(p => p.Cities)
                    .HasForeignKey(d => d.CountyId)
                    .HasConstraintName("FK_tblCities_tblCounties");
            });

            modelBuilder.Entity<CountryEntity>(entity =>
            {
                entity.ToTable("tblCommonCountries");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<CountyEntity>(entity =>
            {
                entity.ToTable("tblCommonCounties");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameLatin)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.GeographicalDept)
                    .WithMany(p => p.Counties)
                    .HasForeignKey(d => d.GeographicalDeptId)
                    .HasConstraintName("FK_tblCounties_tblGeographicalDepts");
            });

            modelBuilder.Entity<GeographicalDeptEntity>(entity =>
            {
                entity.ToTable("tblCommonGeographicalDepts");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.NameLatin)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Country)
                    .WithMany(p => p.GeographicalDepts)
                    .HasForeignKey(d => d.CountryId)
                    .HasConstraintName("FK_tblGeographicalDepts_tblCountries");
            });

            modelBuilder.Entity<HolidayProfileEntity>(entity =>
            {
                entity.ToTable("tblCommonHolidayProfiles");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(e => e.Name).IsUnique();

                entity.HasOne(d => d.Organization)
                    .WithMany(p => p.HolidayProfiles)
                    .HasForeignKey(d => d.OrganizationId)
                    .HasConstraintName("FK_tblCommonHolidayProfiles_tblCommonOrganizations");
            });

            modelBuilder.Entity<HolidayProfileDetailEntity>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(50);

                entity.ToTable("tblCommonHolidayProfilesDetail");
            });

            modelBuilder.Entity<MachineEntity>(entity =>
            {
                entity.ToTable("tblCommonMachines");

                entity.Property(e => e.SerialNumber).HasMaxLength(50);
            });

            modelBuilder.Entity<MachineFamilyEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineFamilies");

                entity.Property(e => e.Code).HasMaxLength(50);

                entity.Property(e => e.Name).HasMaxLength(50);
            });

            modelBuilder.Entity<MachineModelEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineModels");

                entity.Property(e => e.Code).HasMaxLength(50);

                entity.Property(e => e.Name).HasMaxLength(50);

                entity.HasOne(d => d.MachineFamily)
                    .WithMany(p => p.MachineModels)
                    .HasForeignKey(d => d.MachineFamilyId)
                    .HasConstraintName("FK_tblMachineModel_tblMachineFamily");
            });

            modelBuilder.Entity<MachineModelImageEntity>(entity =>
            {
                entity.ToTable("tblCommonMachineModelImages");

                entity.HasOne(d => d.MachineModel)
                    .WithMany(p => p.MachineModelImages)
                    .HasForeignKey(d => d.MachineModelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMachineModelImages_tblCommonMachineModels");
            });

            modelBuilder.Entity<MachineModelPeripheralEntity>(entity =>
            {
                entity.HasKey("Id");

                entity.ToTable("tblCommonMachineModelPeripherals");

                entity.HasIndex(e => new { e.MachineModelId, e.PeripheralId }, "IX_tblCommonMachineModelPeripherals")
                    .IsUnique();

                entity.HasOne(d => d.MachineModel)
                    .WithMany()
                    .HasForeignKey(d => d.MachineModelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMachineModelPeripherals_tblCommonMachineModels");

                entity.HasOne(d => d.Peripheral)
                    .WithMany()
                    .HasForeignKey(d => d.PeripheralId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblCommonMachineModelPeripherals_tblCommonPeripherals");
            });

            modelBuilder.Entity<LocationEntity>(entity =>
            {
                entity.ToTable("tblCommonLocations");

                entity.HasOne(d => d.Address)
                    .WithMany(p => p.Locations)
                    .HasForeignKey(d => d.AddressId)
                    .HasConstraintName("FK_tblLocations_tblAddresses");

                entity.HasOne(d => d.Organization)
                    .WithMany(p => p.Locations)
                    .HasForeignKey(d => d.OrganizationId)
                    .HasConstraintName("FK_tblLocation_tblOrganizations");
            });

            modelBuilder.Entity<OrganizationEntity>(entity =>
            {
                entity.ToTable("tblCommonOrganizations");

                entity.Property(e => e.Email).HasMaxLength(50);

                entity.Property(e => e.Fax).HasMaxLength(50);

                entity.Property(e => e.ThousandSeparatorId);

                entity.Property(e => e.DecimalSeparatorId);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Phone).HasMaxLength(50);

                entity.HasOne(d => d.ThousandSeparator)
                   .WithMany(p => p.OrganizationsThousandSeparator)
                   .HasForeignKey(d => d.ThousandSeparatorId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_tblCommonOrganizations_tblCommonThousandSeparators");

                entity.HasOne(d => d.DecimalSeparator)
                   .WithMany(p => p.OrganizationsDecimalSeparator)
                   .HasForeignKey(d => d.DecimalSeparatorId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_tblCommonOrganizations_tblCommonThousandSeparators1");

                entity.HasOne(d => d.OrganizationType)
                    .WithMany(p => p.Organizations)
                    .HasForeignKey(d => d.OrganizationTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblOrganizations_tblOrganizationType");
            });

            modelBuilder.Entity<OrganizationTypeEntity>(entity =>
            {
                entity.ToTable("tblCommonOrganizationType");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<PeripheralEntity>(entity =>
            {
                entity.ToTable("tblCommonPeripherals");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasOne(d => d.PeripheralType)
                    .WithMany(p => p.Peripherals)
                    .HasForeignKey(d => d.PeripheralTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblPeripherals_tblPeripheralsTypes");
            });

            modelBuilder.Entity<PeripheralsTypeEntity>(entity =>
            {
                entity.ToTable("tblCommonPeripheralsTypes");

                entity.Property(e => e.Code).HasMaxLength(50);

                entity.Property(e => e.Name).HasMaxLength(50);
            });

            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.ToTable("tblCommonUsers");

                entity.Property(e => e.UserName).HasMaxLength(50);

                entity.HasIndex(e => e.UserName).IsUnique();

                entity.HasOne(d => d.Organization)
                    .WithMany(p => p.Users)
                    .HasForeignKey(d => d.OrganizationId)
                    .HasConstraintName("FK_tblUsers_tblOrganizations");

                entity.HasOne(d => d.UserType)
                    .WithMany(p => p.Users)
                    .HasForeignKey(d => d.UserTypeId)
                    .HasConstraintName("FK_tblUsers_tblUserType");
            });

            modelBuilder.Entity<UserGroupEntity>(entity =>
            {
                entity.ToTable("tblCommonUserGroups");

                entity.Property(e => e.Name).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            modelBuilder.Entity<UserGroupServicePointGroupEntity>(entity =>
            {
                entity.ToTable("tblCommonUserGroupServicePointGroups");
            });

            modelBuilder.Entity<UserGroupUserEntity>(entity =>
            {
                entity.ToTable("tblCommonUserGroupUsers");
            });

            modelBuilder.Entity<UserTypeEntity>(entity =>
            {
                entity.ToTable("tblCommonUserTypes");

                entity.Property(e => e.Name).HasMaxLength(50);
            });

            modelBuilder.Entity<WorkingScheduleEntity>(entity =>
            {
                entity.ToTable("tblCommonWorkingSchedules");

                entity.Property(e => e.Code)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(e => e.Name).IsUnique();

                entity.HasOne(d => d.Organization)
                    .WithMany(p => p.WorkingSchedules)
                    .HasForeignKey(d => d.OrganizationId)
                    .HasConstraintName("FK_tblCommonWorkingSchedules_tblCommonOrganizations");
            });

            modelBuilder.Entity<WorkingScheduleDetailEntity>(entity =>
            {
                entity.ToTable("tblCommonWorkingSchedulesDetail");

                entity.Property(e => e.StartTime)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(e => e.EndTime)
                    .IsRequired()
                    .HasMaxLength(10);
            });
        }

        /// <summary>
        /// Builds the auth users models.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        static void BuildAuthUsersModels(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserRoleEntity>().HasKey(sc => new { sc.UserId, sc.RoleId });

            modelBuilder.Entity<UserRoleEntity>()
                .HasOne<UserEntity>(sc => sc.User)
                .WithMany(s => s.UserRoles)
                .HasForeignKey(sc => sc.UserId);

            modelBuilder.Entity<UserRoleEntity>()
                .HasOne(sc => sc.Role)
                .WithMany(s => s.UserRoles)
                .HasForeignKey(sc => sc.RoleId);

            modelBuilder.Entity<ScreenEntity>(builder =>
            {
                builder.Property(s => s.Id).UseIdentityColumn().IsRequired();
                builder.Property(s => s.ScreenName).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<ScreenElementEntity>(builder =>
            {
                builder.Property(s => s.Id).UseIdentityColumn().IsRequired();
                builder.Property(s => s.ScreenElementName).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<RoleScreenEntity>()
                .HasOne(r => r.Role)
                .WithMany(r => r.RoleScreens)
                .HasForeignKey(r => r.RoleId);

            modelBuilder.Entity<RoleScreenEntity>()
                .HasOne(r => r.Screen)
                .WithMany(r => r.RoleScreens)
                .HasForeignKey(r => r.ScreenId);

            modelBuilder.Entity<RoleScreenEntity>(builder =>
            {
                builder.Property(u => u.Id).UseIdentityColumn().IsRequired();
            });

            modelBuilder.Entity<RoleScreenElementEntity>()
                .HasOne(r => r.Role)
                .WithMany(r => r.RoleScreenElements)
                .HasForeignKey(r => r.RoleId);

            modelBuilder.Entity<RoleScreenElementEntity>()
                .HasOne(r => r.ScreenElement)
                .WithMany(r => r.RoleScreenElements)
                .HasForeignKey(r => r.ScreenElementId);

            modelBuilder.Entity<RoleScreenElementEntity>(builder =>
            {
                builder.Property(u => u.Id).UseIdentityColumn().IsRequired();
            });

            modelBuilder.Entity<UserPreferencesEntity>(b =>
            {
                b.HasKey(k => k.UserId);
                b.Property(p => p.Locale).HasMaxLength(50);
            });

            modelBuilder.Entity<UserPreferencesEntity>()
                .HasOne(r => r.User)
                .WithOne(r => r.Preferences)
                .HasForeignKey<UserPreferencesEntity>(r => r.UserId);

            modelBuilder.Entity<UserEntity>().Property(t => t.IsActive).IsRequired();

            modelBuilder.Entity<UserEntity>(b =>
            {
                b.Property(p => p.IsActive).IsRequired();
                b.Property(p => p.Email).HasMaxLength(256);
            });

            modelBuilder.Entity<RoleEntity>(b =>
            {
                b.Property(p => p.RoleDescription).HasMaxLength(50);
            });
        }
    }
}
