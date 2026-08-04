using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    /// <summary>
    /// The initial migration.
    /// </summary>
    public partial class InitialMigration : Migration
    {
        /// <summary>
        /// Ups the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleDescription = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonCountries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonCountries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonInactivationReasons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonInactivationReasons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineFamilies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineFamilies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonOrganizationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonOrganizationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonPeripheralsTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonPeripheralsTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonServicePointGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonServicePointGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonUserGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonUserGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonUserTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonUserTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modules_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonGeographicalDepts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameLatin = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonGeographicalDepts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblGeographicalDepts_tblCountries",
                        column: x => x.CountryId,
                        principalTable: "tblCommonCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MachineFamilyId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblMachineModel_tblMachineFamily",
                        column: x => x.MachineFamilyId,
                        principalTable: "tblCommonMachineFamilies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonOrganizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationTypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AddressId = table.Column<int>(type: "int", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonOrganizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblOrganizations_tblOrganizationType",
                        column: x => x.OrganizationTypeId,
                        principalTable: "tblCommonOrganizationType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonPeripherals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PeripheralTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonPeripherals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblPeripherals_tblPeripheralsTypes",
                        column: x => x.PeripheralTypeId,
                        principalTable: "tblCommonPeripheralsTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonUserGroupServicePointGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserGroupId = table.Column<int>(type: "int", nullable: false),
                    ServicePointGroupId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonUserGroupServicePointGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonUserGroupServicePointGroups_tblCommonServicePointGroups_ServicePointGroupId",
                        column: x => x.ServicePointGroupId,
                        principalTable: "tblCommonServicePointGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonUserGroupServicePointGroups_tblCommonUserGroups_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "tblCommonUserGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Screens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ModuleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Screens_Modules_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "Modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonCounties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameLatin = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    GeographicalDeptId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonCounties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCounties_tblGeographicalDepts",
                        column: x => x.GeographicalDeptId,
                        principalTable: "tblCommonGeographicalDepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MachineModelId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurations_tblCommonMachineModels_MachineModelId",
                        column: x => x.MachineModelId,
                        principalTable: "tblCommonMachineModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineModelImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineModelId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineModelImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineModelImages_tblCommonMachineModels",
                        column: x => x.MachineModelId,
                        principalTable: "tblCommonMachineModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonHolidayProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonHolidayProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonHolidayProfiles_tblCommonOrganizations",
                        column: x => x.OrganizationId,
                        principalTable: "tblCommonOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    UserTypeId = table.Column<int>(type: "int", nullable: true),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblUsers_tblOrganizations",
                        column: x => x.OrganizationId,
                        principalTable: "tblCommonOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblUsers_tblUserType",
                        column: x => x.UserTypeId,
                        principalTable: "tblCommonUserTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonWorkingSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonWorkingSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonWorkingSchedules_tblCommonOrganizations",
                        column: x => x.OrganizationId,
                        principalTable: "tblCommonOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineModelPeripherals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineModelId = table.Column<int>(type: "int", nullable: false),
                    PeripheralId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineModelPeripherals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineModelPeripherals_tblCommonMachineModels",
                        column: x => x.MachineModelId,
                        principalTable: "tblCommonMachineModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineModelPeripherals_tblCommonPeripherals",
                        column: x => x.PeripheralId,
                        principalTable: "tblCommonPeripherals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RoleScreen",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ScreenId = table.Column<int>(type: "int", nullable: false),
                    Privilege = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleScreen", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleScreen_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleScreen_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScreenColumns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenId = table.Column<int>(type: "int", nullable: false),
                    ColumnName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DefaultOrder = table.Column<int>(type: "int", nullable: false),
                    DefaultVisibility = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreenColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScreenColumns_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScreenElements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScreenElementName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ScreenId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScreenElements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScreenElements_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonCities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameLatin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountyId = table.Column<int>(type: "int", nullable: true),
                    CountryId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonCities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCities_tblCounties",
                        column: x => x.CountyId,
                        principalTable: "tblCommonCounties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonCities_tblCommonCountries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "tblCommonCountries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineConfigurationPeripherals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeripheralId = table.Column<int>(type: "int", nullable: false),
                    MachineConfigurationId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineConfigurationPeripherals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurationPeripherals_tblCommonMachineConfigurations_MachineConfigurationId",
                        column: x => x.MachineConfigurationId,
                        principalTable: "tblCommonMachineConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurationPeripherals_tblCommonPeripherals_PeripheralId",
                        column: x => x.PeripheralId,
                        principalTable: "tblCommonPeripherals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineConfigurationId = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SerialNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ProductionDate = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachines_tblCommonMachineConfigurations_MachineConfigurationId",
                        column: x => x.MachineConfigurationId,
                        principalTable: "tblCommonMachineConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineConfigurationImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineModelImageId = table.Column<int>(type: "int", nullable: false),
                    MachineConfigurationId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineConfigurationImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurationImages_tblCommonMachineConfigurations_MachineConfigurationId",
                        column: x => x.MachineConfigurationId,
                        principalTable: "tblCommonMachineConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurationImages_tblCommonMachineModelImages_MachineModelImageId",
                        column: x => x.MachineModelImageId,
                        principalTable: "tblCommonMachineModelImages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonHolidayProfilesDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HolidayProfileId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Date = table.Column<long>(type: "bigint", nullable: false),
                    ToDate = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonHolidayProfilesDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonHolidayProfilesDetail_tblCommonHolidayProfiles_HolidayProfileId",
                        column: x => x.HolidayProfileId,
                        principalTable: "tblCommonHolidayProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ColumnPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScreenId = table.Column<int>(type: "int", nullable: false),
                    ColumnName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColumnPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ColumnPreferences_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ColumnPreferences_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonUserGroupUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserGroupId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonUserGroupUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonUserGroupUsers_tblCommonUserGroups_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "tblCommonUserGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonUserGroupUsers_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Locale = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_UserPreferences_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserScreenPreferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ScreenId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserScreenPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserScreenPreferences_Screens_ScreenId",
                        column: x => x.ScreenId,
                        principalTable: "Screens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserScreenPreferences_tblCommonUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "tblCommonUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonWorkingSchedulesDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkingScheduleId = table.Column<int>(type: "int", nullable: false),
                    DayInWeek = table.Column<int>(type: "int", nullable: false),
                    ScheduleType = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    EndTime = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonWorkingSchedulesDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonWorkingSchedulesDetail_tblCommonWorkingSchedules_WorkingScheduleId",
                        column: x => x.WorkingScheduleId,
                        principalTable: "tblCommonWorkingSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleScreenColumns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ScreenColumnId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleScreenColumns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleScreenColumns_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleScreenColumns_ScreenColumns_ScreenColumnId",
                        column: x => x.ScreenColumnId,
                        principalTable: "ScreenColumns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoleScreenElement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ScreenElementId = table.Column<int>(type: "int", nullable: false),
                    Privilege = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleScreenElement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleScreenElement_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoleScreenElement_ScreenElements_ScreenElementId",
                        column: x => x.ScreenElementId,
                        principalTable: "ScreenElements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonAddresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StreetName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StreetNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(12,6)", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(12,6)", nullable: true),
                    StateProvinceRegion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonAddresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblAddresses_tblCities",
                        column: x => x.CityId,
                        principalTable: "tblCommonCities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineConfigurationHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    MachineConfigurationId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineConfigurationHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurationHistory_tblCommonMachineConfigurations_MachineConfigurationId",
                        column: x => x.MachineConfigurationId,
                        principalTable: "tblCommonMachineConfigurations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineConfigurationHistory_tblCommonMachines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "tblCommonMachines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonMachineImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineModelImageId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonMachineImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineImages_tblCommonMachineModelImages_MachineModelImageId",
                        column: x => x.MachineModelImageId,
                        principalTable: "tblCommonMachineModelImages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonMachineImages_tblCommonMachines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "tblCommonMachines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    AddressId = table.Column<int>(type: "int", nullable: true),
                    HolidayProfileId = table.Column<int>(type: "int", nullable: true),
                    WorkingScheduleId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonLocations_tblCommonHolidayProfiles_HolidayProfileId",
                        column: x => x.HolidayProfileId,
                        principalTable: "tblCommonHolidayProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonLocations_tblCommonWorkingSchedules_WorkingScheduleId",
                        column: x => x.WorkingScheduleId,
                        principalTable: "tblCommonWorkingSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblLocation_tblOrganizations",
                        column: x => x.OrganizationId,
                        principalTable: "tblCommonOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblLocations_tblAddresses",
                        column: x => x.AddressId,
                        principalTable: "tblCommonAddresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonServicePoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    WorkingScheduleId = table.Column<int>(type: "int", nullable: false),
                    HolidayProfileId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    ActivationDate = table.Column<long>(type: "bigint", nullable: false),
                    InactivationDate = table.Column<long>(type: "bigint", nullable: true),
                    InactivationReasonId = table.Column<int>(type: "int", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ComputerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsIPAddressSelected = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonServicePoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePoints_tblCommonHolidayProfiles_HolidayProfileId",
                        column: x => x.HolidayProfileId,
                        principalTable: "tblCommonHolidayProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePoints_tblCommonInactivationReasons_InactivationReasonId",
                        column: x => x.InactivationReasonId,
                        principalTable: "tblCommonInactivationReasons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePoints_tblCommonLocations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "tblCommonLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePoints_tblCommonMachines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "tblCommonMachines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePoints_tblCommonWorkingSchedules_WorkingScheduleId",
                        column: x => x.WorkingScheduleId,
                        principalTable: "tblCommonWorkingSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonServicePointGroupSPs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePointGroupId = table.Column<int>(type: "int", nullable: false),
                    ServicePointId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonServicePointGroupSPs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePointGroupSPs_tblCommonServicePointGroups_ServicePointGroupId",
                        column: x => x.ServicePointGroupId,
                        principalTable: "tblCommonServicePointGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePointGroupSPs_tblCommonServicePoints_ServicePointId",
                        column: x => x.ServicePointId,
                        principalTable: "tblCommonServicePoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblCommonServicePointMachineHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    ServicePointId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    CreatedAt = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCommonServicePointMachineHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePointMachineHistory_tblCommonMachines_MachineId",
                        column: x => x.MachineId,
                        principalTable: "tblCommonMachines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_tblCommonServicePointMachineHistory_tblCommonServicePoints_ServicePointId",
                        column: x => x.ServicePointId,
                        principalTable: "tblCommonServicePoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserId",
                table: "AspNetUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ColumnPreferences_ScreenId",
                table: "ColumnPreferences",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_ColumnPreferences_UserId",
                table: "ColumnPreferences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Modules_ApplicationId",
                table: "Modules",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleScreen_RoleId",
                table: "RoleScreen",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleScreen_ScreenId",
                table: "RoleScreen",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleScreenColumns_RoleId",
                table: "RoleScreenColumns",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleScreenColumns_ScreenColumnId",
                table: "RoleScreenColumns",
                column: "ScreenColumnId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleScreenElement_RoleId",
                table: "RoleScreenElement",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleScreenElement_ScreenElementId",
                table: "RoleScreenElement",
                column: "ScreenElementId");

            migrationBuilder.CreateIndex(
                name: "IX_ScreenColumns_ScreenId",
                table: "ScreenColumns",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_ScreenElements_ScreenId",
                table: "ScreenElements",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_Screens_ModuleId",
                table: "Screens",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonAddresses_CityId",
                table: "tblCommonAddresses",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonCities_CountryId",
                table: "tblCommonCities",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonCities_CountyId",
                table: "tblCommonCities",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonCounties_GeographicalDeptId",
                table: "tblCommonCounties",
                column: "GeographicalDeptId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonGeographicalDepts_CountryId",
                table: "tblCommonGeographicalDepts",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonHolidayProfiles_Name",
                table: "tblCommonHolidayProfiles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonHolidayProfiles_OrganizationId",
                table: "tblCommonHolidayProfiles",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonHolidayProfilesDetail_HolidayProfileId",
                table: "tblCommonHolidayProfilesDetail",
                column: "HolidayProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonLocations_AddressId",
                table: "tblCommonLocations",
                column: "AddressId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonLocations_HolidayProfileId",
                table: "tblCommonLocations",
                column: "HolidayProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonLocations_OrganizationId",
                table: "tblCommonLocations",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonLocations_WorkingScheduleId",
                table: "tblCommonLocations",
                column: "WorkingScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurationHistory_MachineConfigurationId",
                table: "tblCommonMachineConfigurationHistory",
                column: "MachineConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurationHistory_MachineId",
                table: "tblCommonMachineConfigurationHistory",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurationImages_MachineConfigurationId",
                table: "tblCommonMachineConfigurationImages",
                column: "MachineConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurationImages_MachineModelImageId",
                table: "tblCommonMachineConfigurationImages",
                column: "MachineModelImageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurationPeripherals_MachineConfigurationId",
                table: "tblCommonMachineConfigurationPeripherals",
                column: "MachineConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurationPeripherals_PeripheralId",
                table: "tblCommonMachineConfigurationPeripherals",
                column: "PeripheralId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineConfigurations_MachineModelId",
                table: "tblCommonMachineConfigurations",
                column: "MachineModelId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineImages_MachineId",
                table: "tblCommonMachineImages",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineImages_MachineModelImageId",
                table: "tblCommonMachineImages",
                column: "MachineModelImageId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineModelImages_MachineModelId",
                table: "tblCommonMachineModelImages",
                column: "MachineModelId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineModelPeripherals",
                table: "tblCommonMachineModelPeripherals",
                columns: new[] { "MachineModelId", "PeripheralId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineModelPeripherals_PeripheralId",
                table: "tblCommonMachineModelPeripherals",
                column: "PeripheralId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachineModels_MachineFamilyId",
                table: "tblCommonMachineModels",
                column: "MachineFamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonMachines_MachineConfigurationId",
                table: "tblCommonMachines",
                column: "MachineConfigurationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonOrganizations_OrganizationTypeId",
                table: "tblCommonOrganizations",
                column: "OrganizationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonPeripherals_PeripheralTypeId",
                table: "tblCommonPeripherals",
                column: "PeripheralTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePointGroupSPs_ServicePointGroupId",
                table: "tblCommonServicePointGroupSPs",
                column: "ServicePointGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePointGroupSPs_ServicePointId",
                table: "tblCommonServicePointGroupSPs",
                column: "ServicePointId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePointMachineHistory_MachineId",
                table: "tblCommonServicePointMachineHistory",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePointMachineHistory_ServicePointId",
                table: "tblCommonServicePointMachineHistory",
                column: "ServicePointId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePoints_HolidayProfileId",
                table: "tblCommonServicePoints",
                column: "HolidayProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePoints_InactivationReasonId",
                table: "tblCommonServicePoints",
                column: "InactivationReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePoints_LocationId",
                table: "tblCommonServicePoints",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePoints_MachineId",
                table: "tblCommonServicePoints",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonServicePoints_WorkingScheduleId",
                table: "tblCommonServicePoints",
                column: "WorkingScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUserGroupServicePointGroups_ServicePointGroupId",
                table: "tblCommonUserGroupServicePointGroups",
                column: "ServicePointGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUserGroupServicePointGroups_UserGroupId",
                table: "tblCommonUserGroupServicePointGroups",
                column: "UserGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUserGroupUsers_UserGroupId",
                table: "tblCommonUserGroupUsers",
                column: "UserGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUserGroupUsers_UserId",
                table: "tblCommonUserGroupUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUsers_OrganizationId",
                table: "tblCommonUsers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUsers_UserName",
                table: "tblCommonUsers",
                column: "UserName",
                unique: true,
                filter: "[UserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonUsers_UserTypeId",
                table: "tblCommonUsers",
                column: "UserTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonWorkingSchedules_Name",
                table: "tblCommonWorkingSchedules",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonWorkingSchedules_OrganizationId",
                table: "tblCommonWorkingSchedules",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_tblCommonWorkingSchedulesDetail_WorkingScheduleId",
                table: "tblCommonWorkingSchedulesDetail",
                column: "WorkingScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserScreenPreferences_ScreenId",
                table: "UserScreenPreferences",
                column: "ScreenId");

            migrationBuilder.CreateIndex(
                name: "IX_UserScreenPreferences_UserId",
                table: "UserScreenPreferences",
                column: "UserId");
        }

        /// <summary>
        /// Downs the.
        /// </summary>
        /// <param name="migrationBuilder">The migration builder.</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ColumnPreferences");

            migrationBuilder.DropTable(
                name: "RoleScreen");

            migrationBuilder.DropTable(
                name: "RoleScreenColumns");

            migrationBuilder.DropTable(
                name: "RoleScreenElement");

            migrationBuilder.DropTable(
                name: "tblCommonHolidayProfilesDetail");

            migrationBuilder.DropTable(
                name: "tblCommonMachineConfigurationHistory");

            migrationBuilder.DropTable(
                name: "tblCommonMachineConfigurationImages");

            migrationBuilder.DropTable(
                name: "tblCommonMachineConfigurationPeripherals");

            migrationBuilder.DropTable(
                name: "tblCommonMachineImages");

            migrationBuilder.DropTable(
                name: "tblCommonMachineModelPeripherals");

            migrationBuilder.DropTable(
                name: "tblCommonServicePointGroupSPs");

            migrationBuilder.DropTable(
                name: "tblCommonServicePointMachineHistory");

            migrationBuilder.DropTable(
                name: "tblCommonUserGroupServicePointGroups");

            migrationBuilder.DropTable(
                name: "tblCommonUserGroupUsers");

            migrationBuilder.DropTable(
                name: "tblCommonWorkingSchedulesDetail");

            migrationBuilder.DropTable(
                name: "UserPreferences");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "UserScreenPreferences");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ScreenColumns");

            migrationBuilder.DropTable(
                name: "ScreenElements");

            migrationBuilder.DropTable(
                name: "tblCommonMachineModelImages");

            migrationBuilder.DropTable(
                name: "tblCommonPeripherals");

            migrationBuilder.DropTable(
                name: "tblCommonServicePoints");

            migrationBuilder.DropTable(
                name: "tblCommonServicePointGroups");

            migrationBuilder.DropTable(
                name: "tblCommonUserGroups");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "tblCommonUsers");

            migrationBuilder.DropTable(
                name: "Screens");

            migrationBuilder.DropTable(
                name: "tblCommonPeripheralsTypes");

            migrationBuilder.DropTable(
                name: "tblCommonInactivationReasons");

            migrationBuilder.DropTable(
                name: "tblCommonLocations");

            migrationBuilder.DropTable(
                name: "tblCommonMachines");

            migrationBuilder.DropTable(
                name: "tblCommonUserTypes");

            migrationBuilder.DropTable(
                name: "Modules");

            migrationBuilder.DropTable(
                name: "tblCommonHolidayProfiles");

            migrationBuilder.DropTable(
                name: "tblCommonWorkingSchedules");

            migrationBuilder.DropTable(
                name: "tblCommonAddresses");

            migrationBuilder.DropTable(
                name: "tblCommonMachineConfigurations");

            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "tblCommonOrganizations");

            migrationBuilder.DropTable(
                name: "tblCommonCities");

            migrationBuilder.DropTable(
                name: "tblCommonMachineModels");

            migrationBuilder.DropTable(
                name: "tblCommonOrganizationType");

            migrationBuilder.DropTable(
                name: "tblCommonCounties");

            migrationBuilder.DropTable(
                name: "tblCommonMachineFamilies");

            migrationBuilder.DropTable(
                name: "tblCommonGeographicalDepts");

            migrationBuilder.DropTable(
                name: "tblCommonCountries");
        }
    }
}
