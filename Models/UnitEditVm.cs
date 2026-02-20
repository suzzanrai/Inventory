namespace Inventory.Models;

public class UnitEditVm
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string Symbol { get; set; }
    public bool IsActive { get; set; }
}