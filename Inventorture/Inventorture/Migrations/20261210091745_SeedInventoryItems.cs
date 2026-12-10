using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Inventorture.Migrations
{
    /// <inheritdoc />
    public partial class SeedInventoryItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Position = table.Column<string>(type: "TEXT", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "Id", "Name", "Position", "Quantity" },
                values: new object[,]
                {
                    { 1, "Dell Latitude 5540", "Lager A - Regal 1", 5 },
                    { 2, "Lenovo ThinkPad T14", "Lager A - Regal 2", 3 },
                    { 3, "HP EliteBook 840", "Lager B - Regal 1", 8 },
                    { 4, "Logitech MX Master 3S", "Lager C - Regal 1", 12 },
                    { 5, "Samsung 990 PRO 1TB", "Lager B - Regal 2", 7 },
                    { 6, "Dell WD19S Dockingstation", "Lager A - Regal 3", 4 },
                    { 7, "Corsair Vengeance DDR5 32GB", "Lager C - Regal 2", 15 },
                    { 8, "CAT6 Ethernet Kabel 2m", "Lager D - Regal 1", 50 },
                    { 9, "Ubiquiti UniFi U6+", "Lager B - Regal 3", 6 },
                    { 10, "Kingston DataTraveler 64GB", "Lager D - Regal 2", 20 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Items");
        }
    }
}
