using E_Sof_Api.Models;
using E_Sof_Api.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace E_Sof_Api.Data;

public class EShopDbContext : DbContext
{
    public EShopDbContext(DbContextOptions<EShopDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    public DbSet<Category> Categories { get; set; }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var time = DateTime.UtcNow;
        foreach(var e in ChangeTracker.Entries<BaseEntity>())
        {
            if(e.State == EntityState.Modified)
            {
                e.Entity.UpdatedAt = time;
            }
            else if(e.State == EntityState.Added)
            {
                e.Entity.CreatedAt = time;
                e.Entity.UpdatedAt = time;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
