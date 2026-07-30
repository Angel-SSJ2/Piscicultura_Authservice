using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace AuthService.Persistence.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuración específica de MongoDB
        modelBuilder.Entity<User>().ToCollection("users");
        
        // Mapear Id al _id de MongoDB generado automáticamente
        modelBuilder.Entity<User>()
            .Property(u => u.Id)
            .HasElementName("_id");
    }
}