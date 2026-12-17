namespace BookingCalc.Models
{
    // Класс содержит информацию о типе скидки(например: Скидка 10%, Скидка 20%, Скидка 5000 руб., Кешбек 20% и т.п.)
    public class DiscountType
    {
        /// <summary>Идентификатор типа скидки бронирования</summary>
        private Int32 _discountTypeID;
        /// <summary>Идентификатор типа скидки бронирования</summary>
        public Int32 DiscountTypeID
        {
			get { return _discountTypeID; }
			set { _discountTypeID = value; }
		}

        /// <summary>Наименование типа скидки бронирования</summary>
		private String _discountTypeName = String.Empty;
        /// <summary>Наименование типа скидки бронирования</summary>
		public String DiscountTypeName
        {
			get { return _discountTypeName; }
			set { _discountTypeName = value; }
		}
	}
}
