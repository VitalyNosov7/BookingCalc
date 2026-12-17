namespace BookingCalc.Models
{
    /// <summary>Класс содержит информацию о скидках(акциях, бонусах и т.п.) бронирования</summary>
    public class BookingDiscount
    {
        /// <summary>Идентификатор скидки бронирования</summary>
        private Int32 _bookingDiscountID;
        /// <summary>Идентификатор скидки бронирования</summary>
		public Int32 BookingDiscountID
        {
			get { return _bookingDiscountID; }
			set { _bookingDiscountID = value; }
		}

        /// <summary>Наименование скидки бронирования</summary>
        private String _bookingDiscountName = String.Empty;
        /// <summary>Наименование скидки бронирования</summary>
        public String BookingDiscountName
        {
			get { return _bookingDiscountName; }
			set { _bookingDiscountName = value; }
		}

        /// <summary>Значение скидки бронирования</summary>
		private Int32 _bookingDiscountValue;
        /// <summary>Значение скидки бронирования</summary>
		public Int32 BookingDiscountValue
        {
			get { return _bookingDiscountValue; }
			set { _bookingDiscountValue = value; }
		}

        /// <summary>Идентификатор Типа скидки бронирования</summary>
        private Int32 _bookingDiscountTypeID;
        /// <summary>Идентификатор Типа скидки бронирования</summary>
        public Int32 BookingDiscountTypeID
        {
			get { return _bookingDiscountTypeID; }
			set { _bookingDiscountTypeID = value; }
		}

		/// <summary>Тип скидки бронирования(процентное, значение)</summary>
		private DiscountType _bookingDiscountType = null!;
        /// <summary>Тип скидки бронирования</summary>
		public DiscountType BookingDiscountType
        {
			get { return _bookingDiscountType; }
			set { _bookingDiscountType = value; }
		}
	}
}
