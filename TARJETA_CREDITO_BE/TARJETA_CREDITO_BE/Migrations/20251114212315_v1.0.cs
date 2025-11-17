using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TARJETA_CREDITO_BE.Migrations
{
    /// <inheritdoc />
    public partial class v10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TARJETA_DB",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TITULAR = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NUMERO_TARJETA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FECHA_EXPIRACION = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CVV = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TARJETA_DB", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TARJETA_DB");
        }
    }
}
