using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.Domain.Core.Migrations
{
    public partial class SeedDefaultApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                insert into RoleApplication
                  select
                  ApplicationId = r.DefaultApplicationId,
                  RoleId = r.Id,
                  IsActive = 1,
                  CreatedAt = 0,
                  UpdatedAt = 0
                  from Roles r
                  where r.DefaultApplicationId not in (select ra.ApplicationId from roleApplication ra where ra.RoleId = r.Id)
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
