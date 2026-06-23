using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TiendaApp.Migrations
{
    /// <inheritdoc />
    public partial class AgregaProveedor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProveedorId1",
                table: "Productos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Proveedor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedor", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProveedorId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProveedorId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProveedorId1",
                value: null);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4,
                column: "ProveedorId1",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ProveedorId1",
                table: "Productos",
                column: "ProveedorId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Proveedor_ProveedorId1",
                table: "Productos",
                column: "ProveedorId1",
                principalTable: "Proveedor",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Proveedor_ProveedorId1",
                table: "Productos");

            migrationBuilder.DropTable(
                name: "Proveedor");

            migrationBuilder.DropIndex(
                name: "IX_Productos_ProveedorId1",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "ProveedorId1",
                table: "Productos");
        }
    }
}
