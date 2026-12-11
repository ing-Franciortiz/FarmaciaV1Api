using FarmaciaV1Api.Data;
using FarmaciaV1Api.Modules.Medicamentos.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaV1Api.Modules.Medicamentos.Repositories;

public class MedicamentoRepository : IMedicamentoRepository
{
    private readonly FarmaciaDbContext _context;

    public MedicamentoRepository(FarmaciaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Medicamento>> GetAllAsync()
    {
        return await _context.Medicamentos
            .Include(m => m.Categoria)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Medicamento?> GetByIdAsync(Guid id)
    {
        return await _context.Medicamentos
            .Include(m => m.Categoria)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Medicamento> CreateAsync(Medicamento medicamento)
    {
        _context.Medicamentos.Add(medicamento);
        await _context.SaveChangesAsync();

        // Carga la categoría para poder devolver su nombre
        await _context.Entry(medicamento).Reference(m => m.Categoria).LoadAsync();
        return medicamento;
    }

    public async Task<Medicamento> UpdateAsync(Medicamento medicamento)
    {
        // La entidad ya viene rastreada desde GetByIdAsync, EF detecta los cambios.
        await _context.SaveChangesAsync();

        // Recarga la categoría por si cambió CategoriaId
        await _context.Entry(medicamento).Reference(m => m.Categoria).LoadAsync();
        return medicamento;
    }

    public async Task DeleteAsync(Medicamento medicamento)
    {
        _context.Medicamentos.Remove(medicamento);
        await _context.SaveChangesAsync();
    }
}
