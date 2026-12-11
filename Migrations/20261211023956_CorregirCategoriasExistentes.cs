using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmaciaV1Api.Migrations
{
    public partial class CorregirCategoriasExistentes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT OR IGNORE INTO "Categorias"
                    ("Id", "Nombre", "Descripcion")
                VALUES
                    ('11111111-1111-1111-1111-111111111111',
                     'Sin categoría',
                     'Categoría predeterminada para medicamentos existentes.');

                UPDATE "Medicamentos"
                SET "CategoriaId" = '11111111-1111-1111-1111-111111111111'
                WHERE "CategoriaId" = '00000000-0000-0000-0000-000000000000';
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Se conserva la categoría para proteger las referencias existentes.
        }
    }
}
