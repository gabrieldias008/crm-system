using CRMSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CRMSystem.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Area> Areas { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Opportunity> Opportunities { get; set; }
    public DbSet<Stage> Stages { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }
    public DbSet<Interaction> Interactions { get; set; }
    public DbSet<InteractionType> InteractionTypes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Impede apagar em cadeia: só apaga se não houver registos ligados. (Se um User tiver Companies ligadas, não deixa apagar o User)
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }

}