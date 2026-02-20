using Inventory.Entities;

namespace Inventory.Repo;

public interface IUnitRepo
{
    Task<List<Unit>> GellAllUnits();
    Task<Unit> GetById(Guid id);
    Task<List<Category>> GetAllCategories();
    Task<Category> GetCategoryById(Guid id);
    
}