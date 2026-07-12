using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLearnLMS.Migrations
{
    /// <inheritdoc />
    public partial class AdminInstructorDashboardChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "department",
                table: "Users",
                newName: "Department");

            migrationBuilder.AddColumn<string>(
                name: "AdminLevel",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageCourses",
                table: "Users",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanManageUsers",
                table: "Users",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminLevel",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanManageCourses",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanManageUsers",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "Department",
                table: "Users",
                newName: "department");
        }
    }
}
