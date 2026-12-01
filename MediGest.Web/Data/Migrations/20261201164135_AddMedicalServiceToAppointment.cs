using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediGest.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicalServiceToAppointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InvoiceDetails_AppointmentId",
                table: "InvoiceDetails");

            migrationBuilder.AddColumn<int>(
                name: "MedicalServiceId",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDetails_AppointmentId",
                table: "InvoiceDetails",
                column: "AppointmentId",
                unique: true,
                filter: "[AppointmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MedicalServiceId",
                table: "Appointments",
                column: "MedicalServiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_MedicalServices_MedicalServiceId",
                table: "Appointments",
                column: "MedicalServiceId",
                principalTable: "MedicalServices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_MedicalServices_MedicalServiceId",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceDetails_AppointmentId",
                table: "InvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_MedicalServiceId",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "MedicalServiceId",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDetails_AppointmentId",
                table: "InvoiceDetails",
                column: "AppointmentId");
        }
    }
}
