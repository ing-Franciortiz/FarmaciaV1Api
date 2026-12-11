using FarmaciaV1Api.Modules.Categorias.Dtos;
using FarmaciaV1Api.Modules.Categorias.Services;
using Microsoft.AspNetCore.Mvc;

namespace FarmaciaV1Api.Modules.Categorias.Controllers;

[ApiController]
[Route("categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public CategoriasController(ICategoriaService service)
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
        var categoria = await _service.GetByIdAsync(id);

        if (categoria is null)
            return NotFound(new { mensaje = $"No existe una categoría con id {id}." });

        return Ok(categoria);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoriaDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result.Error is not null)
            return BadRequest(new { mensaje = result.Error });

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCategoriaDto dto)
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

        if (result.Error is not null)
            return BadRequest(new { mensaje = result.Error });

        return Ok(new { mensaje = $"Categoría {id} eliminada correctamente." });
    }
}
