using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Database;

public class ECommerceDbContext : IdentityDbContext<User, IdentityRole<long>, long>
{
    private readonly IWorkContext _workContext;

    public ECommerceDbContext(
        DbContextOptions<ECommerceDbContext> options,
        IWorkContext workContext)
        : base(options)
    {
        _workContext = workContext;
    }

    public override int SaveChanges()
    {
        SetAuditFields();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void SetAuditFields()
    {
        var entries = ChangeTracker
            .Entries<IBaseEntity>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedBy = _workContext.User?.Id ?? 0;
                entry.Entity.CreatedOn = DateTime.UtcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.CreatedOn).IsModified = false;
                entry.Entity.ModifiedBy = _workContext.User?.Id ?? 0;
                entry.Entity.ModifiedOn = DateTime.UtcNow;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ECommerceDbContext).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(User).Assembly);
    }
}
