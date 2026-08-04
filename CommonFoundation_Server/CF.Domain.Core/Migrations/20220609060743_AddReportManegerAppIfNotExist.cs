using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class AddReportManegerAppIfNotExist : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                if not exists (select * from applications where id = 4)
                begin
                    insert into applications values ('reports_manager', 1, 0, 0)
                end

            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
