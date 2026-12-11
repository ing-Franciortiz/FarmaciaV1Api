using FarmaciaV1Api.Modules.Categorias.Entities;

namespace FarmaciaV1Api.Modules.Medicamentos.Entities;

public class Medicamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public string Laboratorio { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public DateTime FechaVencimiento { get; set; }

    // Un medicamento pertenece a una categoría
    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}
