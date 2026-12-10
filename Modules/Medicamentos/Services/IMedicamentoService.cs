using FarmaciaV1Api.Common;
using FarmaciaV1Api.Modules.Medicamentos.Dtos;

namespace FarmaciaV1Api.Modules.Medicamentos.Services;

public interface IMedicamentoService
{
    Task<List<MedicamentoResponseDto>> GetAllAsync();
    Task<MedicamentoResponseDto?> GetByIdAsync(Guid id);
    Task<ServiceResult<MedicamentoResponseDto>> CreateAsync(CreateMedicamentoDto dto);
    Task<ServiceResult<MedicamentoResponseDto>> UpdateAsync(Guid id, UpdateMedicamentoDto dto);
    Task<ServiceResult<bool>> DeleteAsync(Guid id);
}
