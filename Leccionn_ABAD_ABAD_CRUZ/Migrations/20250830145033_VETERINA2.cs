using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Leccionn_ABAD_ABAD_CRUZ.Migrations
{
    /// <inheritdoc />
    public partial class VETERINA2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CERDO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ALIMENTACION = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EDAD = table.Column<int>(type: "int", nullable: false),
                    COLOR = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FECHA_REGISTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PESO = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GENERO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CERDO", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "GATO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RAZA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EDAD = table.Column<int>(type: "int", nullable: false),
                    COLOR = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FECHA_REGISTRO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PESO = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GENERO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GATO", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CERDO");

            migrationBuilder.DropTable(
                name: "GATO");
        }
    }
}
