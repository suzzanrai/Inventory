namespace Inventory.Entities;

public class AuditableEntity
{
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? CreatedBy { get; set; }
    
    public DateTime UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }
    
    public DateTime DaletedAt { get; set; }
    public Guid DeletedGy { get; set; }
}