using HomeTask.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeTask.HomeTask.Infra.Data
{
    public class HomeTaskDbContext : DbContext
    {
        public HomeTaskDbContext(DbContextOptions<HomeTaskDbContext> options)
            : base(options)
        {
        }

        public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();
        public DbSet<TaskList> Tasks => Set<TaskList>();
        public DbSet<TaskAssignment> TaskAssignments => Set<TaskAssignment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FamilyMember>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .IsRequired();

                entity.Property(x => x.Email)
                    .IsRequired(false)
                    .HasMaxLength(254)
                    .UseCollation("NOCASE");

                entity.HasIndex(x => x.Email)
                    .IsUnique();

                entity.Property(x => x.Whatsapp)
                    .IsRequired()
                    .HasMaxLength(15);

                entity.HasIndex(x => x.Whatsapp)
                    .IsUnique();
            });

            modelBuilder.Entity<TaskList>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.NameTask)
                    .IsRequired();
            });

            modelBuilder.Entity<TaskAssignment>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne<TaskList>()
                    .WithMany()
                    .HasForeignKey(x => x.TaskListId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<FamilyMember>()
                    .WithMany()
                    .HasForeignKey(x => x.FamilyMemberId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
