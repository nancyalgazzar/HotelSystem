using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelSystem.Migrations.Reservation
{
    /// <inheritdoc />
    public partial class clientpk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           

         

            migrationBuilder.DropIndex(
                name: "IX_Reservations_clientemail_address",
                table: "Reservations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

         

            migrationBuilder.DropColumn(
                name: "clientemail_address",
                table: "Reservations");

         

            migrationBuilder.AddColumn<int>(
                name: "clientId",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Clients",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

         

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

          

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_clientId",
                table: "Reservations",
                column: "clientId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_StateId",
                table: "Cities",
                column: "StateId");

          

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_Cities_cityID",
                table: "Clients",
                column: "cityID",
                principalTable: "Cities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_states_stateID",
                table: "Clients",
                column: "stateID",
                principalTable: "states",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Clients_clientId",
                table: "Reservations",
                column: "clientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_states_StateId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Clients_Cities_cityID",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Clients_states_stateID",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Clients_clientId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_clientId",
                table: "Reservations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

          

            migrationBuilder.DropIndex(
                name: "IX_Cities_StateId",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "clientId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Clients");

      

            migrationBuilder.AddColumn<string>(
                name: "clientemail_address",
                table: "Reservations",
                type: "nvarchar(40)",
                nullable: true);

         

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "email_address");

          

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_clientemail_address",
                table: "Reservations",
                column: "clientemail_address");

           

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Clients_clientemail_address",
                table: "Reservations",
                column: "clientemail_address",
                principalTable: "Clients",
                principalColumn: "email_address");
        }
    }
}
