using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Products;
using FlashX.Core.Domain.Shops;
using Microsoft.EntityFrameworkCore;

namespace FlashX.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Shop> Shops { get; set; } = default!;
    public DbSet<Campaign> Campaigns { get; set; } = default!;
    public DbSet<Product> Products { get; set; } = default!;
    public DbSet<ProductVariant> ProductVariants { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
