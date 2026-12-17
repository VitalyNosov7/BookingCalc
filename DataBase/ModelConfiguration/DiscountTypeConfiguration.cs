using BookingCalc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingCalc.DataBase.ModelConfiguration
{
    public class DiscountTypeConfiguration : IEntityTypeConfiguration<DiscountType>
    {
        public void Configure(EntityTypeBuilder<DiscountType> builder)
        {
            builder.HasData(
                new DiscountType() { DiscountTypeID = 1, DiscountTypeName = "Проценты" },
                new DiscountType() { DiscountTypeID = 2, DiscountTypeName = "Значение" },
                new DiscountType() { DiscountTypeID = 3, DiscountTypeName = "Кешбек" }
                );
        }
    }
}
