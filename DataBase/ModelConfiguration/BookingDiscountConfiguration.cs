using BookingCalc.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingCalc.DataBase.ModelConfiguration
{
    public class BookingDiscountConfiguration : IEntityTypeConfiguration<BookingDiscount>
    {
        public void Configure(EntityTypeBuilder<BookingDiscount> builder)
        {
            builder.HasData(
                new BookingDiscount() { BookingDiscountID = 1, BookingDiscountName = "Скидка 10%", BookingDiscountTypeID = 1, BookingDiscountValue = 10 },
                new BookingDiscount() { BookingDiscountID = 2, BookingDiscountName = "Скидка 20%", BookingDiscountTypeID = 1, BookingDiscountValue = 20 },
                new BookingDiscount() { BookingDiscountID = 3, BookingDiscountName = "Скидка 30%", BookingDiscountTypeID = 1, BookingDiscountValue = 30 },
                new BookingDiscount() { BookingDiscountID = 4, BookingDiscountName = "Скидка 5000 руб.", BookingDiscountTypeID = 2, BookingDiscountValue = 5000 },
                new BookingDiscount() { BookingDiscountID = 5, BookingDiscountName = "Кешбек 20%", BookingDiscountTypeID = 3, BookingDiscountValue = 20 }
                );
        }
    }
}
