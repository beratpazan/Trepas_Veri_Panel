using Microsoft.EntityFrameworkCore;
using Trepasveripanel.Models; 

namespace Trepasveripanel.Data 
{
    public class TrepasDbContext : DbContext
    {
        public TrepasDbContext(DbContextOptions<TrepasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Personel> People { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Personel>().HasKey(p => p.PersonId);
         

            // Department modeli
            modelBuilder.Entity<Department>().HasKey(d => d.DepartmentId);
            modelBuilder.Entity<Department>().HasIndex(d => d.DepartmentName).IsUnique();
            

            // Location modeli
            modelBuilder.Entity<Location>().HasKey(l => l.LocationId);
            modelBuilder.Entity<Location>().HasIndex(l => l.LocationName).IsUnique();
 


            // İlişkiler
            modelBuilder.Entity<Personel>()
                .HasOne(p => p.Department)
                .WithMany(d => d.Personeller)
                .HasForeignKey(p => p.DepartmentId)
                .IsRequired(false); // DepartmentId ve LocationId null olabiliyorsa

            modelBuilder.Entity<Personel>()
                .HasOne(p => p.Location)
                .WithMany(l => l.Personeller)
                .HasForeignKey(p => p.LocationId)
                .IsRequired(false); // DepartmentId ve LocationId null olabiliyorsa 


            base.OnModelCreating(modelBuilder);
        }
    }
}