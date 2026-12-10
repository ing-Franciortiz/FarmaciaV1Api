using FarmaciaV1Api.Common;
using FarmaciaV1Api.Modules.Categorias.Repositories;
using FarmaciaV1Api.Modules.Medicamentos.Dtos;
using FarmaciaV1Api.Modules.Medicamentos.Entities;
using FarmaciaV1Api.Modules.Medicamentos.Repositories;

namespace FarmaciaV1Api.Modules.Medicamentos.Services;

public class MedicamentoService : IMedicamentoService
{
    private readonly IMedicamentoRepository _repository;
    private readonly ICategoriaRepository _categoriaRepository;

    public MedicamentoService(
        IMedicamentoRepository repository,
        ICategoriaRepository categoriaRepository)
    {
        _repository = repository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<MedicamentoResponseDto>> GetAllAsync()
    {
        var medicamentos = await _repository.GetAllAsync();
        return medicamentos.Select(ToDto).ToList();
    }

    public async Task<MedicamentoResponseDto?> GetByIdAsync(Guid id)
    {
        var medicamento = await _repository.GetByIdAsync(id);
        return medicamento is null ? null : ToDto(medicamento);
    }

    public async Task<ServiceResult<MedicamentoResponseDto>> CreateAsync(CreateMedicamentoDto dto)
    {
        if (!await _categoriaRepository.ExistsAsync(dto.CategoriaId!.Value))
            return ServiceResult<MedicamentoResponseDto>.Invalid("La categoría indicada no existe.");

        var medicamento = new Medicamento
        {
            Nombre = dto.Nombre.Trim(),
            Laboratorio = dto.Laboratorio.Trim(),
            Precio = dto.Precio!.Value,
            Stock = dto.Stock!.Value,
            FechaVencimiento = dto.FechaVencimiento!.Value,
            CategoriaId = dto.CategoriaId.Value
        };

        await _repository.CreateAsync(medicamento);
        return ServiceResult<MedicamentoResponseDto>.Success(ToDto(medicamento));
    }

    public async Task<ServiceResult<MedicamentoResponseDto>> UpdateAsync(Guid id, UpdateMedicamentoDto dto)
    {
        var medicamento = await _repository.GetByIdAsync(id);
        if (medicamento is null)
            return ServiceResult<MedicamentoResponseDto>.Missing($"No existe un medicamento con id {id}.");

        if (dto.Nombre is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return ServiceResult<MedicamentoResponseDto>.Invalid("El nombre no puede estar vacío.");
            medicamento.Nombre = dto.Nombre.Trim();
        }

        if (dto.Laboratorio is not null)
        {
            if (string.IsNullOrWhiteSpace(dto.Laboratorio))
                return ServiceResult<MedicamentoResponseDto>.Invalid("El laboratorio no puede estar vacío.");
            medicamento.Laboratorio = dto.Laboratorio.Trim();
        }

        if (dto.Precio.HasValue) medicamento.Precio = dto.Precio.Value;
        if (dto.Stock.HasValue) medicamento.Stock = dto.Stock.Value;
        if (dto.FechaVencimiento.HasValue) medicamento.FechaVencimiento = dto.FechaVencimiento.Value;

        if (dto.CategoriaId.HasValue)
        {
            if (!await _categoriaRepository.ExistsAsync(dto.CategoriaId.Value))
                return ServiceResult<MedicamentoResponseDto>.Invalid("La categoría indicada no existe.");
            medicamento.CategoriaId = dto.CategoriaId.Value;
        }

        await _repository.UpdateAsync(medicamento);
        return ServiceResult<MedicamentoResponseDto>.Success(ToDto(medicamento));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id)
    {
        var medicamento = await _repository.GetByIdAsync(id);
        if (medicamento is null)
            return ServiceResult<bool>.Missing($"No existe un medicamento con id {id}.");

        await _repository.DeleteAsync(medicamento);
        return ServiceResult<bool>.Success(true);
    }

    private static MedicamentoResponseDto ToDto(Medicamento medicamento) => new()
    {
        Id = medicamento.Id,
        Nombre = medicamento.Nombre,
        Laboratorio = medicamento.Laboratorio,
        Precio = medicamento.Precio,
        Stock = medicamento.Stock,
        FechaVencimiento = medicamento.FechaVencimiento,
        CategoriaId = medicamento.CategoriaId,
        CategoriaNombre = medicamento.Categoria?.Nombre
    };
}
