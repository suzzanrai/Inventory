using Inventory.Entities;

namespace Inventory.Repo;

public interface ICategoryRepo
{
    Task<List<Category>> GetAllCategories();
    Task<Category> GetById(Guid id);
}