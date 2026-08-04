using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class Add1NRelationOfSourceAndSeverity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "SourceId",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: true,
                comment: "0=System Messages, 1=Application Messages, 2=User Messages",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldComment: "0=System Messages, 1=Application Messages, 2=User Messages");

            migrationBuilder.AlterColumn<long>(
                name: "SeverityId",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: true,
                comment: "info=100 /warning=200 /error=300",
                oldClrType: typeof(short),
                oldType: "smallint",
                oldComment: "info=100 /warning=200 /error=300");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCGlobalMessages_SeverityId",
                table: "tblTCGlobalMessages",
                column: "SeverityId");

            migrationBuilder.CreateIndex(
                name: "IX_tblTCGlobalMessages_SourceId",
                table: "tblTCGlobalMessages",
                column: "SourceId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcmessageSeverity_SeverityId",
                table: "tblTCGlobalMessages",
                column: "SeverityId",
                principalTable: "tblTcmessageSeverity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcmessageSource_SourceId",
                table: "tblTCGlobalMessages",
                column: "SourceId",
                principalTable: "tblTcmessageSource",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcmessageSeverity_SeverityId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_tblTCGlobalMessages_tblTcmessageSource_SourceId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCGlobalMessages_SeverityId",
                table: "tblTCGlobalMessages");

            migrationBuilder.DropIndex(
                name: "IX_tblTCGlobalMessages_SourceId",
                table: "tblTCGlobalMessages");

            migrationBuilder.AlterColumn<long>(
                name: "SourceId",
                table: "tblTCGlobalMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                comment: "0=System Messages, 1=Application Messages, 2=User Messages",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "0=System Messages, 1=Application Messages, 2=User Messages");

            migrationBuilder.AlterColumn<short>(
                name: "SeverityId",
                table: "tblTCGlobalMessages",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0,
                comment: "info=100 /warning=200 /error=300",
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true,
                oldComment: "info=100 /warning=200 /error=300");
        }
    }
}
