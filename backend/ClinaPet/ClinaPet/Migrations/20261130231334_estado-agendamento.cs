using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinaPet.Migrations
{
    /// <inheritdoc />
    public partial class estadoagendamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EstadoAgendamento",
                table: "Agendamento",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstadoAgendamento",
                table: "Agendamento");
        }
    }
}
