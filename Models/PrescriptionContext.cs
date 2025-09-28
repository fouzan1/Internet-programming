using Microsoft.EntityFrameworkCore;

namespace PrescriptionList.Models
{
    public class PrescriptionContext(DbContextOptions<PrescriptionContext> options) : DbContext(options)
    {
        public DbSet<Prescription> Prescriptions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Prescription>().HasData
            (
                new Prescription
                {
                    PrescriptionId = 1,
                    Name = "Casablanca",
                    FillStatus = "New",
                    Cost = 5,
                    RequestTime = new DateTime(2025, 9, 18, 17, 30, 0)
                },
                new Prescription
                {
                    PrescriptionId = 2,
                    Name = "Cas",
                    FillStatus = "New",
                    Cost = 5,
                    RequestTime = new DateTime(2025, 9, 18, 17, 30, 0)
                },
                new Prescription
                {
                    PrescriptionId = 3,
                    Name = "blanca",
                    FillStatus = "New",
                    Cost = 5,
                    RequestTime = new DateTime(2025, 9, 18, 17, 30, 0)
                }
               
            );
        }
    }
}
