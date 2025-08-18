using Microsoft.EntityFrameworkCore;
using TaskManager.Entities;

namespace TaskManager.Data
{
    public class LocalDbContext : DbContext
    {
        public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options)
        {
        }

        protected LocalDbContext()
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<AppTask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de AppTask
            modelBuilder.Entity<AppTask>(e =>
            {
                e.ToTable("Tasks");                  // 👈 nombre real de la tabla
                e.HasKey(x => x.Id);

                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Title)
                    .HasColumnName("title")
                    .IsRequired();

                e.Property(x => x.Description)
                    .HasColumnName("description");

                e.Property(x => x.Completed)
                    .HasColumnName("completed")
                    .IsRequired();

                e.Property(x => x.CreatedAt)
                    .HasColumnName("createdAt")
                    .HasColumnType("datetime2")      // 👈 mejor rango de tiempo
                    .HasDefaultValueSql("SYSDATETIME()");

                e.Property(x => x.UpdatedAt)
                    .HasColumnName("updatedAt")
                    .HasColumnType("datetime2");

                e.Property(x => x.UserId)
                    .HasColumnName("userId")
                    .IsRequired();
            });

        }
    }
}
