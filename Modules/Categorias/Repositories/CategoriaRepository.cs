using FarmaciaV1Api.Data;
using FarmaciaV1Api.Modules.Categorias.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmaciaV1Api.Modules.Categorias.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly FarmaciaDbContext _context;

    public CategoriaRepository(FarmaciaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> GetAllAsync()
    {
        return await _context.Categorias
            .Include(c => c.Medicamentos)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Categoria?> GetByIdAsync(Guid id)
    {
        return await _context.Categorias
            .Include(c => c.Medicamentos)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Categorias.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsByNombreAsync(string nombre, Guid? excludeId = null)
    {
        var nombreNormalizado = nombre.Trim().ToLower();

        return await _context.Categorias.AnyAsync(c =>
            c.Nombre.ToLower() == nombreNormalizado &&
            (excludeId == null || c.Id != excludeId));
    }

    public async Task<Categoria> CreateAsync(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task<Categoria> UpdateAsync(Categoria categoria)
    {
        await _context.SaveChangesAsync();
        return categoria;
    }

    public async Task DeleteAsync(Categoria categoria)
    {
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
    }
}
