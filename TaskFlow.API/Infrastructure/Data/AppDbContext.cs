using Microsoft.EntityFrameworkCore;
using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<ChangeRequest> ChangeRequests => Set<ChangeRequest>();
        public DbSet<SystemSettings> SystemSettings => Set<SystemSettings>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // ── User ────────────────────────────────────────────────────
            mb.Entity<User>(e =>
            {
                e.HasIndex(u => u.Email).IsUnique();

                e.HasOne(u => u.Team)
                 .WithMany(t => t.Members)
                 .HasForeignKey(u => u.TeamId)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne(u => u.LedTeam)
                 .WithOne(t => t.TeamLeader)
                 .HasForeignKey<Team>(t => t.TeamLeaderId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ── Team ────────────────────────────────────────────────────
            mb.Entity<Team>(e =>
            {
                e.HasIndex(t => t.Name).IsUnique();
            });

            // ── TaskItem ────────────────────────────────────────────────
            mb.Entity<TaskItem>(e =>
            {
                e.ToTable(t => t.UseSqlOutputClause(false));

                e.HasOne(t => t.AssignedTo)
                 .WithMany(u => u.AssignedTasks)
                 .HasForeignKey(t => t.AssignedToId)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne(t => t.CreatedBy)
                 .WithMany(u => u.CreatedTasks)
                 .HasForeignKey(t => t.CreatedById)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne(t => t.Team)
                 .WithMany(t => t.Tasks)
                 .HasForeignKey(t => t.TeamId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ── ChangeRequest ───────────────────────────────────────────
            mb.Entity<ChangeRequest>(e =>
            {
                e.ToTable(t => t.UseSqlOutputClause(false));

                e.HasOne(cr => cr.Task)
                 .WithMany(t => t.ChangeRequests)
                 .HasForeignKey(cr => cr.TaskId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(cr => cr.RequestedBy)
                 .WithMany(u => u.SubmittedRequests)
                 .HasForeignKey(cr => cr.RequestedById)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(cr => cr.ReviewedBy)
                 .WithMany()
                 .HasForeignKey(cr => cr.ReviewedById)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // ── SystemSettings seed ─────────────────────────────────────
            mb.Entity<SystemSettings>().HasData(new SystemSettings { Id = 1 });

            // ── Demo seed data ──────────────────────────────────────────
            SeedDemoData(mb);
        }

        private static void SeedDemoData(ModelBuilder mb)
        {
            var now = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var hash = BCrypt.Net.BCrypt.HashPassword("Password123!");

            mb.Entity<Team>().HasData(
                new Team { Id = 1, Name = "Development Team Alpha", TeamLeaderId = 2, CreatedAt = now, UpdatedAt = now },
                new Team { Id = 2, Name = "Development Team Beta",  TeamLeaderId = 7, CreatedAt = now, UpdatedAt = now }
            );

            mb.Entity<User>().HasData(
                new User { Id = 1, FullName = "Admin User",    Email = "admin@company.com",  PasswordHash = hash, Role = "admin",       TeamId = 1, CreatedAt = now, UpdatedAt = now },
                new User { Id = 2, FullName = "Sarah Johnson", Email = "sarah@company.com",  PasswordHash = hash, Role = "team_leader", TeamId = 1, CreatedAt = now, UpdatedAt = now },
                new User { Id = 3, FullName = "Mike Chen",     Email = "mike@company.com",   PasswordHash = hash, Role = "member",      TeamId = 1, CreatedAt = now, UpdatedAt = now },
                new User { Id = 4, FullName = "Emily Davis",   Email = "emily@company.com",  PasswordHash = hash, Role = "member",      TeamId = 1, CreatedAt = now, UpdatedAt = now },
                new User { Id = 5, FullName = "James Wilson",  Email = "james@company.com",  PasswordHash = hash, Role = "member",      TeamId = 1, CreatedAt = now, UpdatedAt = now },
                new User { Id = 6, FullName = "Lisa Anderson", Email = "lisa@company.com",   PasswordHash = hash, Role = "member",      TeamId = 2, CreatedAt = now, UpdatedAt = now },
                new User { Id = 7, FullName = "Robert Taylor", Email = "robert@company.com", PasswordHash = hash, Role = "team_leader", TeamId = 2, CreatedAt = now, UpdatedAt = now }
            );
        }
    }
}
