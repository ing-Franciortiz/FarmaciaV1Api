using FarmaciaV1Api.Modules.Medicamentos.Entities;

namespace FarmaciaV1Api.Modules.Categorias.Entities;

public class Categoria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    // Una categoría tiene muchos medicamentos
    public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
}
