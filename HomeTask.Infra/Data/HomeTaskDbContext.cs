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
                    .HasMaxLength(254);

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

                entity.Property(x => x.Description)
                    .IsRequired(false);

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.Property(x => x.IsActive)
                    .IsRequired();
            });

            modelBuilder.Entity<TaskAssignment>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.AssignedAt)
                    .IsRequired();

                entity.Property(x => x.DueDate)
                    .HasColumnType("date")
                    .IsRequired();

                entity.Property(x => x.Status)
                    .IsRequired();

                entity.Property(x => x.CompletedAt)
                    .IsRequired(false);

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