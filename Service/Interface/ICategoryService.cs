using Inventory.Dto;
using Inventory.Entities;

namespace Inventory.Service.Interface;

public interface ICategoryService
{
    Task AddAsync (CategoryDto dto);
    Task UpdateAsync(CategoryDto dto);



    Task<Category> GetById(Guid id);
    Task DeltetAsync(Guid id);
}