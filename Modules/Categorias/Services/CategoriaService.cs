using FarmaciaV1Api.Common;
using FarmaciaV1Api.Modules.Categorias.Dtos;
using FarmaciaV1Api.Modules.Categorias.Entities;
using FarmaciaV1Api.Modules.Categorias.Repositories;

namespace FarmaciaV1Api.Modules.Categorias.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _repository;

    public CategoriaService(ICategoriaRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CategoriaResponseDto>> GetAllAsync()
    {
        var categorias = await _repository.GetAllAsync();
        return categorias.Select(ToDto).ToList();
    }

    public async Task<CategoriaResponseDto?> GetByIdAsync(Guid id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        return categoria is null ? null : ToDto(categoria);
    }

    public async Task<ServiceResult<CategoriaResponseDto>> CreateAsync(CreateCategoriaDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return ServiceResult<CategoriaResponseDto>.Invalid("El nombre es obligatorio.");

        if (await _repository.ExistsByNombreAsync(dto.Nombre))
            return ServiceResult<CategoriaResponseDto>.Invalid("Ya existe una categoría con ese nombre.");

        var categoria = new Categoria
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion?.Trim()
        };

        await _repository.CreateAsync(categoria);
        return ServiceResult<CategoriaResponseDto>.Success(ToDto(categoria));
    }

    public async Task<ServiceResult<CategoriaResponseDto>> UpdateAsync(Guid id, UpdateCategoriaDto dto)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria is null)
            return ServiceResult<CategoriaResponseDto>.Missing($"No existe una categoría con id {id}.");

        if (dto.Nombre is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return ServiceResult<CategoriaResponseDto>.Invalid("El nombre no puede estar vacío.");

            if (await _repository.ExistsByNombreAsync(dto.Nombre, id))
                return ServiceResult<CategoriaResponseDto>.Invalid("Ya existe una categoría con ese nombre.");

            categoria.Nombre = dto.Nombre.Trim();
        }

        if (dto.Descripcion is not null)
            categoria.Descripcion = dto.Descripcion.Trim();

        await _repository.UpdateAsync(categoria);
        return ServiceResult<CategoriaResponseDto>.Success(ToDto(categoria));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        if (categoria is null)
            return ServiceResult<bool>.Missing($"No existe una categoría con id {id}.");

        if (categoria.Medicamentos.Count > 0)
            return ServiceResult<bool>.Invalid("No se puede eliminar la categoría porque tiene medicamentos asociados.");

        await _repository.DeleteAsync(categoria);
        return ServiceResult<bool>.Success(true);
    }

    private static CategoriaResponseDto ToDto(Categoria categoria) => new()
    {
        Id = categoria.Id,
        Nombre = categoria.Nombre,
        Descripcion = categoria.Descripcion,
        Medicamentos = categoria.Medicamentos.Select(m => new MedicamentoResumenDto
        {
            Id = m.Id,
            Nombre = m.Nombre,
            Precio = m.Precio,
            Stock = m.Stock
        }).ToList()
    };
}
