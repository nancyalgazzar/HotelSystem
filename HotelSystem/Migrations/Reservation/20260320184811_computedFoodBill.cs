using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelSystem.Migrations.Reservation
{
    /// <inheritdoc />
    public partial class computedFoodBill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<byte>(
                name: "PaymentType",
                table: "Cards",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)0);

            migrationBuilder.AlterColumn<decimal>(
                name: "FoodBill",
                table: "FoodSelections",
                type: "decimal(18,2)",
                nullable: false,
                computedColumnSql: "[BreakFast]*7+[Lunch]*15+[Dinner]*15",
                stored: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "FoodBill",
                table: "FoodSelections",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldComputedColumnSql: "[BreakFast]*7+[Lunch]*15+[Dinner]*15");

            migrationBuilder.AlterColumn<byte>(
                name: "PaymentType",
                table: "Cards",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)1);
        }
    }
}
