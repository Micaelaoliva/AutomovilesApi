using Microsoft.EntityFrameworkCore;
using AutomovilesApi.Models;

namespace AutomovilesApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Automovil> Automoviles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Automovil>()
            .HasIndex(a => a.NumeroMotor)
            .IsUnique();

        modelBuilder.Entity<Automovil>()
            .HasIndex(a => a.NumeroChasis)
            .IsUnique();
    }
}
