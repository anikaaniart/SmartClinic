using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartClinic.DAL.Migrations
{
    /// <inheritdoc />
    public partial class RenameDoctorIdToId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Doctors",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Doctors",
                newName: "ID");
        }
    }
}
