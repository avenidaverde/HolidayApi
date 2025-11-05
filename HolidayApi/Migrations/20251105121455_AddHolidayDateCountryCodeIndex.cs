using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolidayApi.Migrations
{
    /// <inheritdoc />
    public partial class AddHolidayDateCountryCodeIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CountryCode",
                table: "Holidays",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_Date_CountryCode",
                table: "Holidays",
                columns: new[] { "Date", "CountryCode" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Holidays_Date_CountryCode",
                table: "Holidays");

            migrationBuilder.AlterColumn<string>(
                name: "CountryCode",
                table: "Holidays",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
