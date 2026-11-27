using Microsoft.EntityFrameworkCore;

namespace MPFT_Clinic_Space.Data.Models
{
    public class ClinicSpaceDbContext : DbContext
    {
        public ClinicSpaceDbContext(DbContextOptions<ClinicSpaceDbContext> options) : base(options) { }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Site> Sites { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<ClinicalSpaceRequest> ClinicalSpaceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClinicalSpaceRequest>()
                .Property(r => r.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<ClinicalSpaceRequest>()
                .HasOne(r => r.Requester)
                .WithMany()
                .HasForeignKey(r => r.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClinicalSpaceRequest>()
                .HasOne(r => r.ProcessedBy)
                .WithMany()
                .HasForeignKey(r => r.ProcessedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClinicalSpaceRequest>()
                .HasOne(r => r.Building)
                .WithMany()
                .HasForeignKey(r => r.BuildingId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
