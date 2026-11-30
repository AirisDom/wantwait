using Microsoft.EntityFrameworkCore;
using WantWait.Api.Models;

namespace WantWait.Api.Data;

public class WantWaitDbContext(DbContextOptions<WantWaitDbContext> options) : DbContext(options)
{
    public DbSet<WishItem> Items => Set<WishItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var item = modelBuilder.Entity<WishItem>();

        item.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(200);

        item.Property(i => i.Category)
            .IsRequired()
            .HasMaxLength(50);

        item.Property(i => i.Decision)
            .HasConversion<string>();
    }
}
