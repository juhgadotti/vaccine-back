using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Vaccination.Domain.Entities;

namespace Vaccination.Infrastructure.Contexts
{
    public class VaccineContext(DbContextOptions<VaccineContext> options) : DbContext(options)
    {
        public virtual DbSet<UserDTO> User { get; set; }
        public virtual DbSet<VaccinationDTO> Vaccination { get; set; }
        public virtual DbSet<VaccineDTO> Vaccine { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .LogTo(Console.WriteLine)
                    .UseNpgsql(ConfigurationManager.AppSetting.GetConnectionString("DefaultConnection"))
                    .EnableSensitiveDataLogging();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VaccineDTO>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name);
                entity.Property(x => x.Doses);
            });

            modelBuilder.Entity<VaccinationDTO>(entity =>
            {
                entity.HasKey(x => x.Id);
               
                entity.Property(x => x.VaccineId);
                entity.Property(x => x.Dose);
                entity.Property(x => x.DateApplied);

                entity.HasOne(u => u.User)
                    .WithMany(u => u.Vaccinations)
                    .HasForeignKey(u => u.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.Vaccine)
                    .WithMany()
                    .HasForeignKey(v => v.VaccineId);
            });

            modelBuilder.Entity<UserDTO>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name);                
            });
        }
    }
}
