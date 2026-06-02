using Microsoft.EntityFrameworkCore;
using StepApp.Api.Entities;

namespace StepApp.Api.Configuration
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Define DbSets
        public DbSet<TaskItem> TaskItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Forzar a EF Core a guardar los Enums como Strings en la Base de Datos
            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Type)
                .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Status)
                .HasConversion<string>();

            modelBuilder.Entity<TaskItem>()
                .Property(t => t.Severity)
                .HasConversion<string>();
        }
    }
}
