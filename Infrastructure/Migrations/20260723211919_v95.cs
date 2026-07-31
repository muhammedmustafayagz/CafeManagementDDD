using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v95 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TableId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TableId",
                table: "Payments",
                column: "TableId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Table_TableId",
                table: "Payments",
                column: "TableId",
                principalTable: "Table",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Table_TableId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_TableId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "TableId",
                table: "Payments");
        }
    }
}
