using FarmaciaV1Api.Modules.Medicamentos.Dtos;
using FarmaciaV1Api.Modules.Medicamentos.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaV1Api.Modules.Medicamentos.Controllers;

[ApiController]
[Route("medicamentos")]
public class MedicamentosController : ControllerBase
{
    private readonly IMedicamentoService _service;

    public MedicamentosController(IMedicamentoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var medicamento = await _service.GetByIdAsync(id);

        if (medicamento is null)
            return NotFound(new { mensaje = $"No existe un medicamento con id {id}." });

        return Ok(medicamento);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMedicamentoDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.Error is not null)
            return BadRequest(new { mensaje = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateMedicamentoDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        if (result.IsNotFound)
            return NotFound(new { mensaje = result.Error });

        if (result.Error is not null)
            return BadRequest(new { mensaje = result.Error });

        return Ok(result.Data);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _service.DeleteAsync(id);

        if (result.IsNotFound)
            return NotFound(new { mensaje = result.Error });

        return Ok(new { mensaje = $"Medicamento {id} eliminado correctamente." });
    }
}
