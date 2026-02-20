using Inventory.Data;
using Inventory.Dto;
using Inventory.Entities;
using Inventory.Service.Interface;

namespace Inventory.Service;

public class UnitService : IUnitService
{
    private readonly ApplicationDbContext _context;

    public UnitService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(UnitDto dto)
    {
        var unit = new Unit()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Symbol = dto.Symbol,
            Description = dto.Descroption,
            IsActive = true,
        };
        _context.Units.Add(unit);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UnitDto dto)
    {
        var unit = await _context.Units.FindAsync(dto.Id);
        if(unit==null)
        {
           throw new KeyNotFoundException("Unit not found"); 
        }
        unit.Name = dto.Name;
        unit.Symbol = dto.Symbol;
        unit.Description = dto.Descroption;
        unit .IsActive = dto.IsActive;
        _context.Units.Update(unit);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var unit = await _context.Units.FindAsync(id);
        if(unit==null)
        {
            throw new KeyNotFoundException("Unit not found"); 
        }
        _context.Units.Remove(unit);
        await _context.SaveChangesAsync();
    }
}