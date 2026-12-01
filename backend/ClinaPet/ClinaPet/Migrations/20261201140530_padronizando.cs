using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinaPet.Migrations
{
    /// <inheritdoc />
    public partial class padronizando : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animal_Dono_DonoId",
                table: "Animal");

            migrationBuilder.AlterColumn<int>(
                name: "DonoId",
                table: "Animal",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "Observacao",
                table: "Agendamento",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Animal_Dono_DonoId",
                table: "Animal",
                column: "DonoId",
                principalTable: "Dono",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Animal_Dono_DonoId",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "Observacao",
                table: "Agendamento");

            migrationBuilder.AlterColumn<int>(
                name: "DonoId",
                table: "Animal",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Animal_Dono_DonoId",
                table: "Animal",
                column: "DonoId",
                principalTable: "Dono",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
