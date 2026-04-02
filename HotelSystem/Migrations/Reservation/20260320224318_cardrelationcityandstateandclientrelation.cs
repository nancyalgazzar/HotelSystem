using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelSystem.Migrations.Reservation
{
    /// <inheritdoc />
    public partial class cardrelationcityandstateandclientrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "city",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "state",
                table: "Clients");

            migrationBuilder.AddColumn<int>(
                name: "CardID",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "cityID",
                table: "Clients",
                type: "int",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "stateID",
                table: "Clients",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_City_cityID",
                table: "Clients",
                column: "cityID",
                principalTable: "City",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_State_stateID",
                table: "Clients",
                column: "stateID",
                principalTable: "State",
                principalColumn: "Id");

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
                name: "FK_Clients_City_cityID",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Clients_State_stateID",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Cards_CardID",
                table: "Reservations");

          


            migrationBuilder.DropColumn(
                name: "CardID",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "cityID",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "stateID",
                table: "Clients");

            migrationBuilder.AddColumn<string>(
                name: "city",
                table: "Clients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "state",
                table: "Clients",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }
    }
}
