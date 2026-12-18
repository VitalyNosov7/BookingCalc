namespace BookingCalc.Models
{
    // Клас содержит информацию о товаре, услуге, сервисе 
    public class Product
    {
		/// <summary>Идентификатор товара</summary>
		private Int32 _productID;
        /// <summary>Идентификатор товара</summary>
        public Int32 ProductID
        {
			get { return _productID; }
			set { _productID = value; }
		}

        /// <summary>Наименование товара</summary>
        private String _productName = String.Empty;
        /// <summary>Наименование товара</summary>
        public String ProductName
        {
			get { return _productName; }
			set { _productName = value; }
		}

        /// <summary>Стоимость товара</summary>
        private Decimal _productPrice;
        /// <summary>Стоимость товара</summary>
		public Decimal ProductPrice
        {
			get { return _productPrice; }
			set { _productPrice = value; }
		}

        /// <summary>Дата начала периода стоимости товара</summary>
        private DateTime _startDatePeriodPrice = default;
        /// <summary>Дата начала периода стоимости товара</summary>
        public DateTime StartDatePeriodPrice
        {
            get { return _startDatePeriodPrice; }
            set { _startDatePeriodPrice = value; }
        }

        /// <summary>Дата окончания периода стоимости товара</summary>
        private DateTime _endDatePeriodPrice = default;
        /// <summary>Дата окончания периода стоимости товара</summary>
        public DateTime EndDatePeriodPrice
        {
            get { return _endDatePeriodPrice; }
            set { _endDatePeriodPrice = value; }
        }

        /// <summary>Дата вступления цены в силу</summary>
        private DateTime _priceEffectiveDate = DateTime.Now;
        /// <summary>Дата вступления цены в силу</summary>
        public DateTime PriceEffectiveDate
        {
            get { return _priceEffectiveDate; }
            set { _priceEffectiveDate = value; }
        }
    }
}
