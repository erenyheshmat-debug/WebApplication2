using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
namespace WebApplication2.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<ChildModel> Child {  get; set; }
        public DbSet<ChildVaccineScheduleModel> ChildVaccineSchedule {  get; set; }
        public DbSet<VaccinesModel> Vaccines{ get; set; }
        public DbSet<HealthUnitModel> HealthUnit { get; set; }
        public DbSet<MeasurementsModel> Measurements { get; set; }
        public DbSet<GrowthReferenceModel> GrowthReferences { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HealthUnitModel>()
                .HasOne(h => h.User)
                .WithMany()
                .HasForeignKey(h => h.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ChildVaccineScheduleModel>()
        .Property(c => c.Status)
        .HasConversion<string>();
        }





    }
}
