namespace FarmaciaV1Api.Modules.Categorias.Dtos;

public class CategoriaResponseDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public List<MedicamentoResumenDto> Medicamentos { get; set; } = new();
}

public class MedicamentoResumenDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}
