using FarmaciaV1Api.Modules.Categorias.Entities;

namespace FarmaciaV1Api.Modules.Categorias.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> GetAllAsync();
    Task<Categoria?> GetByIdAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
    Task<bool> ExistsByNombreAsync(string nombre, Guid? excludeId = null);
    Task<Categoria> CreateAsync(Categoria categoria);
    Task<Categoria> UpdateAsync(Categoria categoria);
    Task DeleteAsync(Categoria categoria);
}
