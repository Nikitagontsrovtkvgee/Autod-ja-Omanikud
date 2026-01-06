using System.Data.Entity;
using AutodJaOmanikud.Models;

namespace AutodJaOmanikud.Data
{
    public class AutoDbContext : DbContext
    {
        public AutoDbContext() : base("name=AutoDbContext")
        {
        }

        public DbSet<Owner> Omanikud { get; set; }
        public DbSet<Car> Autod { get; set; }
        public DbSet<Service> Teenused { get; set; }
        public DbSet<CarService> Hooldused { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CarService>()
                .HasKey(cs => new { cs.CarId, cs.ServiceId });

            modelBuilder.Entity<Car>()
                .HasRequired(c => c.Omanik)
                .WithMany(o => o.Autod)
                .HasForeignKey(c => c.OwnerId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CarService>()
                .HasRequired(cs => cs.Auto)
                .WithMany(c => c.Hooldused)
                .HasForeignKey(cs => cs.CarId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CarService>()
                .HasRequired(cs => cs.Teenus)
                .WithMany(s => s.Hooldused)
                .HasForeignKey(cs => cs.ServiceId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}