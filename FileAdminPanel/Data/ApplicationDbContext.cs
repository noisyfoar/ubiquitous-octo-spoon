using Microsoft.EntityFrameworkCore;
using FileAdminPanel.Models;

namespace FileAdminPanel.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Build> Builds { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<DistributableFile> DistributableFiles { get; set; }
        public DbSet<Condition> Conditions { get; set; }
        public DbSet<BuildModule> BuildModules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связи многие-ко-многим между Build и Module
            modelBuilder.Entity<BuildModule>()
                .HasOne(bm => bm.Build)
                .WithMany(b => b.BuildModules)
                .HasForeignKey(bm => bm.BuildId);

            modelBuilder.Entity<BuildModule>()
                .HasOne(bm => bm.Module)
                .WithMany(m => m.BuildModules)
                .HasForeignKey(bm => bm.ModuleId);

            // Связь один-ко-многим: User -> Builds
            modelBuilder.Entity<Build>()
                .HasOne(b => b.User)
                .WithMany(u => u.Builds)
                .HasForeignKey(b => b.UserId);

            // Связь один-ко-многим: Module -> Files
            modelBuilder.Entity<DistributableFile>()
                .HasOne(f => f.Module)
                .WithMany(m => m.Files)
                .HasForeignKey(f => f.ModuleId);

            // Связь один-ко-многим: File -> Conditions
            modelBuilder.Entity<Condition>()
                .HasOne(c => c.File)
                .WithMany(f => f.Conditions)
                .HasForeignKey(c => c.DistributableFileId);
        }
    }
}
