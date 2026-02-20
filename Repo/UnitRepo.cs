using Inventory.Data;
using Inventory.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repo;

public class UnitRepo : IUnitRepo
{
    private readonly ApplicationDbContext _context;

    public UnitRepo(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Unit>> GellAllUnits()
    {
        return await _context.Units.ToListAsync();
    }

    public async Task<Unit> GetById(Guid id)
    {
        return await _context.Units.FindAsync(id);
    }

    public Task<List<Category>> GetAllCategories()
    {
        throw new NotImplementedException();
    }

    public Task<Category> GetCategoryById(Guid id)
    {
        throw new NotImplementedException();
    }
}