using Microsoft.EntityFrameworkCore;
using Domain.Modelos;

namespace Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<UserOrganization> UserOrganizations { get; set; }
        public DbSet<Board> Boards { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TaskTag> TaskTags { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasMany(e => e.UserOrganizations)
                    .WithOne(uo => uo.User)
                    .HasForeignKey(uo => uo.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Organization>(entity =>
            {
                entity.HasKey(e => e.OrganizationId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.HasMany(e => e.UserOrganizations)
                    .WithOne(uo => uo.Organization)
                    .HasForeignKey(uo => uo.OrganizationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Board>(entity =>
            {
                entity.HasKey(e => e.BoardId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.HasOne(e => e.Organization)
                    .WithMany(o => o.Boards)
                    .HasForeignKey(e => e.OrganizationId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasMany(e => e.Tasks)
                    .WithOne(t => t.Board)
                    .HasForeignKey(t => t.BoardId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.TaskId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.DueDate).IsRequired(false);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.HasOne(e => e.CreatedBy)
                    .WithMany(u => u.CreatedTasks)
                    .HasForeignKey(e => e.CreatedById)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(t => t.AssignedTo)
                    .WithMany(u => u.AssignedTasks)
                    .HasForeignKey(t => t.AssignedToId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(t => t.Board)
                    .WithMany(b => b.Tasks)
                    .HasForeignKey(t => t.BoardId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.TagId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(30);
                entity.HasMany(e => e.TaskTags)
                    .WithOne(tt => tt.Tag)
                    .HasForeignKey(tt => tt.TagId);
            });

            modelBuilder.Entity<TaskTag>(entity =>
            {
                entity.HasKey(e => new { e.TaskId, e.TagId });
                entity.HasOne(e => e.Task)
                    .WithMany(t => t.TaskTags)
                    .HasForeignKey(e => e.TaskId);
                entity.HasOne(e => e.Tag)
                    .WithMany(t => t.TaskTags)
                    .HasForeignKey(e => e.TagId);
            });

            modelBuilder.Entity<UserOrganization>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.OrganizationId });
                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserOrganizations)
                    .HasForeignKey(e => e.UserId);
                entity.HasOne(e => e.Organization)
                    .WithMany(o => o.UserOrganizations)
                    .HasForeignKey(e => e.OrganizationId);
            });
        }
    }
}