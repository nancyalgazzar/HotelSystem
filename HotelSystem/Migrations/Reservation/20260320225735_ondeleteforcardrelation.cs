using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelSystem.Migrations.Reservation
{
    /// <inheritdoc />
    public partial class ondeleteforcardrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations");

            

            migrationBuilder.AlterColumn<int>(
                name: "CardID",
                table: "Reservations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations",
                column: "CardID",
                principalTable: "Cards",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations");

          

            migrationBuilder.AlterColumn<int>(
                name: "CardID",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

         

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations",
                column: "CardID",
                principalTable: "Cards",
                principalColumn: "ID",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
