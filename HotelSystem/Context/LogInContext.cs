
using Microsoft.EntityFrameworkCore;
using HotelSystem.Entities;

namespace HotelSystem.Context
{
    public class LogInContext:DbContext 
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data source=.;Initial Catalog=HotelLogIn;integrated security=true;Encrypt=false");
        }
        public DbSet<FrontendLogIn> FrontendLogIns { get; set; }
        public DbSet<KitchenLogIn> kitchenLogIns { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KitchenLogIn>().HasKey(p => p.UserName);
            modelBuilder.Entity<KitchenLogIn>().Property(p => p.UserName).IsRequired().HasMaxLength(50);

            modelBuilder.Entity<KitchenLogIn>().Property(p=>p.Password).IsRequired().HasMaxLength(50);

            base.OnModelCreating(modelBuilder);
        }
    }
}
