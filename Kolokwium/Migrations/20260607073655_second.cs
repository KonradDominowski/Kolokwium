using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kolokwium.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Appointment_AppointmentId1",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_AppointmentId1",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "AppointmentId1",
                table: "Appointment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppointmentId1",
                table: "Appointment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_AppointmentId1",
                table: "Appointment",
                column: "AppointmentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Appointment_AppointmentId1",
                table: "Appointment",
                column: "AppointmentId1",
                principalTable: "Appointment",
                principalColumn: "AppointmentId");
        }
    }
}
