using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShedShare.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBlockedDays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlockedDays",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    Day = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlockedDays", x => new { x.ItemId, x.Day });
                    table.ForeignKey(
                        name: "FK_BlockedDays_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlockedDays");
        }
    }
}
