using Medium.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Medium.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
     : base(options)
    {
        
    }
    
    public DbSet<Foydalanuvchi> Foydalanuvchilar { get; set; }
    public DbSet<Maqola> Maqolalar { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Maqola>()
            .HasOne(m => m.Muallif)
            .WithMany(f => f.Maqolalari)
            .HasForeignKey(m => m.Muallif_id);
    }
}