using HotelSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSystem.Context
{
    public class ReservationContext:DbContext
    {
        public ReservationContext()
        {
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Reservation;Integrated Security=True;Encrypt=False");


        public DbSet<Room> Rooms { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<FoodSelection> FoodSelections { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<State> states { get; set; }
        public DbSet<City> Cities { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Card>(entity =>
            {
                entity.Property(c => c.CardType).HasDefaultValue(CardType.Unknown);
                entity.Property(c => c.PaymentType).HasDefaultValue(PaymentType.Debit);
                entity.HasOne(p => p.reservation).WithOne(p => p.Card).HasForeignKey<Reservation>(r => r.CardID)
              .OnDelete(DeleteBehavior.Cascade);

            });
            modelBuilder.Entity<Reservation>(entity => {
                entity.HasOne(p => p.FoodSelection)
                        .WithOne(p => p.reservation)
                        .HasForeignKey("HotelSystem.Entities.FoodSelection", "ReservationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();
              
            });
            modelBuilder.Entity<FoodSelection>(entity =>
            {
                entity.Property(p => p.FoodBill).HasComputedColumnSql("[BreakFast]*7+[Lunch]*15+[Dinner]*15", stored: true);
            });
          
            modelBuilder.Entity<Client>(entity => {
                entity.Property(p => p.gender).HasDefaultValue(GenderEnum.PreferNotToSay);
            });

            base.OnModelCreating(modelBuilder);
        }

    }
}
