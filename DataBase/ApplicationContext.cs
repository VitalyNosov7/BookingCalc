using BookingCalc.DataBase.ModelConfiguration;
using BookingCalc.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace BookingCalc.DataBase
{
    /// <summary>Контекст данных БД</summary>
    public class ApplicationContext : DbContext
    {

        public ApplicationContext() { }

        public DbSet<PriceBooking> PriceBookings { get; set; } = null!;
        public DbSet<Sanatorium> Sanatoriums { get; set; } = null!;
        public DbSet<TarifCategory> TarifCategories { get; set; } = null!;
        public DbSet<AccommodationType> AccommodationTypes { get; set; } = null!;
        public DbSet<PriceTargetCategory> PriceTargetCategories { get; set; } = null!;
        public DbSet<RoomCategory> RoomCategories { get; set; } = null!;
        public DbSet<BookingDiscount> BookingDiscounts { get; set; } = null!;
        public DbSet<DiscountType> DiscountTyps { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "databaseBC.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PriceBookingConfiguration());
            modelBuilder.ApplyConfiguration(new AccommodationTypeConfiguration());
            modelBuilder.ApplyConfiguration(new PriceTargetCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new RoomCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new SanatoriumConfiguration());
            modelBuilder.ApplyConfiguration(new TarifCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new BookingDiscountConfiguration());
            modelBuilder.ApplyConfiguration(new DiscountTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
        }
    }
}
