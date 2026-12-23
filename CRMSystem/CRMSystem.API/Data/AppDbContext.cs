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
    public DbSet<LossReason> LossReasons { get; set; }
    public DbSet<StageHistory> StageHistories { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Impede apagar em cadeia: só apaga se não houver registos ligados. (Se um User tiver Companies ligadas, não deixa apagar o User)
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        //Insere dados iniciais (ou "seed data") na DB

        modelBuilder.Entity<Role>().HasData(
    new Role { RoleId = 1, RoleName = "Gestor" },
    new Role { RoleId = 2, RoleName = "Comercial" });

        modelBuilder.Entity<Stage>().HasData(
            new Stage { StageId = 1, Name = "Novo", Position = 1 },
            new Stage { StageId = 2, Name = "Contactado", Position = 2 },
            new Stage { StageId = 3, Name = "Proposta", Position = 3 },
            new Stage { StageId = 4, Name = "Negociação", Position = 4 },
            new Stage { StageId = 5, Name = "Ganho", Position = 5 },
            new Stage { StageId = 6, Name = "Perdido", Position = 6 });

        modelBuilder.Entity<InteractionType>().HasData(
            new InteractionType { InteractionTypeId = 1, Name = "Chamada" },
            new InteractionType { InteractionTypeId = 2, Name = "Email" },
            new InteractionType { InteractionTypeId = 3, Name = "Reunião" },
            new InteractionType { InteractionTypeId = 4, Name = "Nota" },
            new InteractionType { InteractionTypeId = 5, Name = "Mudança de fase" },
            new InteractionType { InteractionTypeId = 6, Name = "Reatribuição" });

        modelBuilder.Entity<Area>().HasData(
            new Area { AreaId = 1, AreaName = "Tecnologia" },
            new Area { AreaId = 2, AreaName = "Saúde" },
            new Area { AreaId = 3, AreaName = "Educação" },
            new Area { AreaId = 4, AreaName = "Comércio" },
            new Area { AreaId = 5, AreaName = "Indústria" },
            new Area { AreaId = 6, AreaName = "Serviços" },
            new Area { AreaId = 7, AreaName = "Outro" });

        modelBuilder.Entity<LossReason>().HasData(
            new LossReason { LossReasonId = 1, Name = "Preço", IsActive = true },
            new LossReason { LossReasonId = 2, Name = "Concorrente", IsActive = true },
            new LossReason { LossReasonId = 3, Name = "Sem resposta", IsActive = true },
            new LossReason { LossReasonId = 4, Name = "Outro", IsActive = true });

        modelBuilder.Entity<StageHistory>(entity =>
        {
            entity.HasOne(h => h.Opportunity).WithMany()
                .HasForeignKey(h => h.OpportunityId).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.FromStage).WithMany()
                .HasForeignKey(h => h.FromStageId).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.ToStage).WithMany()
                .HasForeignKey(h => h.ToStageId).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.ChangedByUser).WithMany()
                .HasForeignKey(h => h.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.LossReason).WithMany()
                .HasForeignKey(h => h.LossReasonId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(h => h.OpportunityId);
        });

    }

}