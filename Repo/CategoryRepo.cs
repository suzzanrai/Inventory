using Inventory.Data;
using Inventory.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Repo;

public class CategoryRepo : ICategoryRepo
{
    private readonly ApplicationDbContext _context;

    public CategoryRepo(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<List<Category>> GetAllCategories()
    {
        return await  _context.Categories.ToListAsync();
    }

    public async Task<Category> GetById(Guid id)
    {
       var category = await _context.Categories.FindAsync(id);
       if (category == null)
       {
           throw new KeyNotFoundException($"Category with id {id} not found");
       }
        return  category;
        
    }
}