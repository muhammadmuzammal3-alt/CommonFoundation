using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class machineConfigNameUpdated : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonMachines_tblCommonMachineConfigurations_MachineConfigurationId",
                table: "tblCommonMachines");

            migrationBuilder.RenameColumn(
                name: "MachineConfigurationId",
                table: "tblCommonMachines",
                newName: "ConfigId");

            migrationBuilder.RenameIndex(
                name: "IX_tblCommonMachines_MachineConfigurationId",
                table: "tblCommonMachines",
                newName: "IX_tblCommonMachines_ConfigId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonMachines_tblCommonMachineConfigurations_ConfigId",
                table: "tblCommonMachines",
                column: "ConfigId",
                principalTable: "tblCommonMachineConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblCommonMachines_tblCommonMachineConfigurations_ConfigId",
                table: "tblCommonMachines");

            migrationBuilder.RenameColumn(
                name: "ConfigId",
                table: "tblCommonMachines",
                newName: "MachineConfigurationId");

            migrationBuilder.RenameIndex(
                name: "IX_tblCommonMachines_ConfigId",
                table: "tblCommonMachines",
                newName: "IX_tblCommonMachines_MachineConfigurationId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblCommonMachines_tblCommonMachineConfigurations_MachineConfigurationId",
                table: "tblCommonMachines",
                column: "MachineConfigurationId",
                principalTable: "tblCommonMachineConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
