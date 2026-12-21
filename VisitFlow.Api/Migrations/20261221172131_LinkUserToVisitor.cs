using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisitFlow.Api.Migrations
{
    /// <inheritdoc />
    public partial class LinkUserToVisitor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VisitorId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_VisitorId",
                table: "Users",
                column: "VisitorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Visitors_VisitorId",
                table: "Users",
                column: "VisitorId",
                principalTable: "Visitors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Visitors_VisitorId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_VisitorId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "VisitorId",
                table: "Users");
        }
    }
}
