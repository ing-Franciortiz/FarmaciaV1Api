using FarmaciaV1Api.Common;
using FarmaciaV1Api.Modules.Categorias.Dtos;

namespace FarmaciaV1Api.Modules.Categorias.Services;

public interface ICategoriaService
{
    Task<List<CategoriaResponseDto>> GetAllAsync();
    Task<CategoriaResponseDto?> GetByIdAsync(Guid id);
    Task<ServiceResult<CategoriaResponseDto>> CreateAsync(CreateCategoriaDto dto);
    Task<ServiceResult<CategoriaResponseDto>> UpdateAsync(Guid id, UpdateCategoriaDto dto);
    Task<ServiceResult<bool>> DeleteAsync(Guid id);
}
