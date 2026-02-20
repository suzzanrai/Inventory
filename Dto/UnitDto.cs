namespace Inventory.Dto;

public class UnitDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string? Descroption { get; set; }
    public bool IsActive { get; set; }
}