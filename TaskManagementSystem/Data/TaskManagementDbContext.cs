using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Models;
using TaskManagementSystem.Models.Entities;

namespace TaskManagementSystem.Data
{
    public class TaskManagementDbContext : DbContext
    {
        public TaskManagementDbContext(DbContextOptions<TaskManagementDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<Tasks> Tasks => Set<Tasks>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(e =>
            {
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.FullName).IsRequired().HasMaxLength(150);
                e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<Team>(e =>
            {
                e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Tasks>(e =>
            {
                e.Property(x => x.Title).IsRequired().HasMaxLength(200);
                e.HasOne(x => x.AssignedTo)
                    .WithMany(u => u.AssignedTasks)
                    .HasForeignKey(x => x.AssignedToUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.CreatedBy)
                    .WithMany(u => u.CreatedTasks)
                    .HasForeignKey(x => x.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Team)
                    .WithMany(t => t.Tasks)
                    .HasForeignKey(x => x.TeamId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed default users
            var users = new List<User>
        {
            new User
            {
                Id = 1,
                FullName = "System Administrator",
                Email = "admin@demo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin
            },
            new User
            {
                Id = 2,
                FullName = "Project Manager",
                Email = "manager@demo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager123!"),
                Role = UserRole.Manager,
            },
            new User
            {
                Id = 3,
                FullName = "Team Employee",
                Email = "employee@demo.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee123!"),
                Role = UserRole.Employee,
            }
        };

            modelBuilder.Entity<User>().HasData(users);

        }
    }
}
