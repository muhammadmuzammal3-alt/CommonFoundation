using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TotalCare.Domain.Migrations
{
    public partial class AddingEventStartAndEventStopColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "EventStarted",
                table: "tblTCIncommingMessages",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "EventStopped",
                table: "tblTCIncommingMessages",
                type: "bigint",
                nullable: true);

            //migrationBuilder.Sql(@"
            //        CREATE FUNCTION UNIX_TIMESTAMP (
            //                @ctimestamp datetime
            //                )
            //                RETURNS bigint
            //                AS
            //                BEGIN
            //                  /* Function body */
            //                  declare @return bigint
   
            //                  SELECT @return = DATEDIFF(SECOND,{d '1970-01-01'}, @ctimestamp)
   
            //                  return @return
            //                END
            //");

            //migrationBuilder.Sql(@"
                    
            //    UPDATE [dbo].[tblTCIncommingMessages]
            //    SET    [EventStarted]  = dbo.UNIX_TIMESTAMP(TimeOccured);

            //    UPDATE [dbo].[tblTCIncommingMessages]
            //    SET    [EventStopped]  = dbo.UNIX_TIMESTAMP(TimeClosed);
            //");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EventStarted",
                table: "tblTCIncommingMessages");

            migrationBuilder.DropColumn(
                name: "EventStopped",
                table: "tblTCIncommingMessages");
        }
    }
}
