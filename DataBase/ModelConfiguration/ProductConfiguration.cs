
using BookingCalc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingCalc.DataBase.ModelConfiguration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Инициализация базы данных начальными данными
            builder.HasData(
            new Product() { ProductID = 1, ProductName = "Помощь на курорте", ProductPrice = 2130, StartDatePeriodPrice = new DateTime(2026, 09, 01), EndDatePeriodPrice = new DateTime(2026, 12, 31) },
            new Product() { ProductID = 2, ProductName = "Здоровое долголетие", ProductPrice = 6180, StartDatePeriodPrice = new DateTime(2026, 09, 01), EndDatePeriodPrice = new DateTime(2026, 12, 31) },
            new Product() { ProductID = 3, ProductName = "НГ банкет Планета", ProductPrice = 10500, StartDatePeriodPrice = new DateTime(2026, 09, 01), EndDatePeriodPrice = new DateTime(2026, 12, 31) }
           );
        }
    }
}
