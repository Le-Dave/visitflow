using Microsoft.EntityFrameworkCore;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Prison> Prisons => Set<Prison>();
    public DbSet<Inmate> Inmates => Set<Inmate>();
    public DbSet<Visitor> Visitors => Set<Visitor>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Stocke "Pending" en texte au lieu de 0, plus lisible dans la base
        modelBuilder.Entity<Visit>().Property(v => v.Status).HasConversion<string>();

        // Deux comptes ne peuvent pas avoir le même email
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // Données fictives de départ
        modelBuilder.Entity<Prison>().HasData(
            new Prison { Id = 1, Name = "Prison Alpha", MaxVisitsPerDay = 3 });

        modelBuilder.Entity<Inmate>().HasData(
            new Inmate { Id = 1, FullName = "Inmate One", InmateNumber = "A-1001", PrisonId = 1 },
            new Inmate { Id = 2, FullName = "Inmate Two", InmateNumber = "A-1002", PrisonId = 1 });

        modelBuilder.Entity<Visitor>().HasData(
            new Visitor { Id = 1, FullName = "Visitor One", Phone = "050-0000001", IsApproved = true },
            new Visitor { Id = 2, FullName = "Visitor Two", Phone = "050-0000002", IsApproved = false });
    }
}