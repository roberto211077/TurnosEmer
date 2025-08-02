using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TurnosEmer.Migrations
{
    /// <inheritdoc />
    public partial class AdminRol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"IF NOT EXISTS(SELECT Id FROM AspNetRoles WHERE Id = '9c489ebf-9545-4a3f-b4ff-6706a63db6e2')
                                    BEGIN
	                                    INSERT AspNetRoles (Id, [Name], [NormalizedName])
	                                    VALUES ('9c489ebf-9545-4a3f-b4ff-6706a63db6e2','admin','ADMIN')
                                    END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE AspNetRoles WHERE Id = '9c489ebf-9545-4a3f-b4ff-6706a63db6e2'");
        }
    }
}
