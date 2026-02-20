using Inventory.Dto;

namespace Inventory.Service.Interface;

public interface IUnitService
{
        Task AddAsync(UnitDto dto);
    
        Task UpdateAsync( UnitDto dto);
    
        Task DeleteAsync(Guid id);
}
