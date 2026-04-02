using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelSystem.Migrations.Reservation
{
    /// <inheritdoc />
    public partial class ondeletecascasde : Migration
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
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CardID",
                table: "Reservations",
                column: "CardID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations",
                column: "CardID",
                principalTable: "Cards",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_CardID",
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
    }
}
