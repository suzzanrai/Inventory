using Inventory.Data;
using Inventory.Dto;
using Inventory.Entities;
using Inventory.Service.Interface;

namespace Inventory.Service;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;

    public CategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(CategoryDto dto)
    {
        var category = new Category()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            IsActive = true,
        };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
      
    }

    public async Task UpdateAsync(CategoryDto dto)
    {
        var category = _context.Categories.Find(dto.Id);
        if (category == null)
        {
            throw new KeyNotFoundException("Category not found");
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

  

    public async Task<Category> GetById(Guid id)
    {
      return await _context.Categories.FindAsync(id);
    }

    public async Task DeltetAsync(Guid id)
    {

        var category = _context.Categories.FindAsync(id);
        if (category == null)
        {
            throw new KeyNotFoundException("Category not found");
        }
        _context.Categories.Remove(await category);
        await _context.SaveChangesAsync();
    }

   
}
