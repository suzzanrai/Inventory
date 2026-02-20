using Inventory.Entities;

namespace Inventory.Service.Interface;

public interface IProductService
{
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Guid id);
}