using Inventory.Entities;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Data;

public class ApplicationDbContext : DbContext
{
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options) {}
    public DbSet<Unit> Units { get; set; }

    public DbSet<Category> Categories { get; set; }
}