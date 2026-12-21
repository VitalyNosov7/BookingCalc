using BookingCalc.Commands;
using BookingCalc.DataBase;
using BookingCalc.Models;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Services;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace BookingCalc.ViewModels
{
    /// <summary>Модель-Представление главного окна</summary>
    public class ApplicationViewModel : ViewModelBase
    {
        public ApplicationViewModel()
        {

            LoadingListsFromDatabase();

            using (var context = new ApplicationContext())
            {
                var connection = context.Database.GetDbConnection();

                // MessageBox.Show(connection.DataSource);
            }
        }

        // Доступ к командам, которые открывают дополнительные окна в единственном экземпляре
        private OpenWindowsCommands _openWindowsCommands = new OpenWindowsCommands(new WindowManager());
        // Доступ к командам, которые открывают дополнительные окна в единственном экземпляре
        public OpenWindowsCommands OpenWindowsCommands
        {
            get { return _openWindowsCommands; }
            set { _openWindowsCommands = value; }
        }

        #region САНАТОРИИ

        /// <summary>Список санаториев</summary>
        private ObservableCollection<Sanatorium> _sanatoriumList = new ObservableCollection<Sanatorium>();
        /// <summary>Список санаториев</summary>
        public ObservableCollection<Sanatorium> SanatoriumList
        {
            get { return _sanatoriumList; }
            set => Set(ref _sanatoriumList, value);
        }

        /// <summary>Выбранный санаторий</summary>
        private Sanatorium _selectedSanatorium = null!;
        /// <summary>Выбранный санаторий</summary>
        public Sanatorium SelectedSanatorium
        {
            get { return _selectedSanatorium; }
            set
            {
                Set(ref _selectedSanatorium, value);
                // CleanFields(); // Очищаем поля	
                LoadPriceBookingList();
                LoadRoomCategoryList();
                LoadAccommodationTypeList();
                LoadTarifCategoryList();
                LoadPriceEffectiveDateList();
                LoadPriceTargetCategoryList();
                //  LoadingListsFromDatabase();
            }
        }

        // Загрузка списка санаториев из базы данных
        private RelayCommand? _loadingSanatoriumListFromDatabaseCommand;
        public RelayCommand LoadingSanatoriumListFromDatabaseCommand
        {
            get
            {
                return _loadingSanatoriumListFromDatabaseCommand ??
                  (_loadingSanatoriumListFromDatabaseCommand = new RelayCommand(obj =>
                  {
                      CleanFields();
                      //PriceBookingList.Clear();
                      //SanatoriumList.Clear();
                      //RoomCategoryList.Clear();
                      //AccommodationTypeList.Clear();
                      //TarifCategoryList.Clear();
                      //PriceEffectiveDateList.Clear();
                      //PriceTargetCategoryList.Clear();

                      LoadSanatoriumList();
                  }));
            }
        }

        /// <summary>Загрузка списка санаториев</summary>
        private void LoadSanatoriumList()
        {

            // Загрузка списка санаториев из базы данных.
            using (ApplicationContext db = new ApplicationContext())
            {
                var sanatoriums = db.Sanatoriums.ToList();
                //	SanatoriumList.Clear();
                foreach (Sanatorium sanatorium in sanatoriums)
                {
                    SanatoriumList.Add(sanatorium);
                }
            }
        }
        #endregion САНАТОРИИ

        #region КАТЕГОРИЯ НОМЕРА

        /// <summary>Весь список категорий номера из базы данных</summary>
        private List<RoomCategory> _roomCategoryFullList = new List<RoomCategory>();
        /// <summary>Весь список категорий номера из базы данных</summary>
        private List<RoomCategory> RoomCategoryFullList
        {
            get { return _roomCategoryFullList; }
            set { _roomCategoryFullList = value; }
        }

        /// <summary>Список категорий номера</summary>
        private ObservableCollection<RoomCategory> _roomCategoryList = new ObservableCollection<RoomCategory>();
        /// <summary>Список категорий номера</summary>
        public ObservableCollection<RoomCategory> RoomCategoryList
        {
            get { return _roomCategoryList; }
            set => Set(ref _roomCategoryList, value);
        }

        /// <summary>Выбранная категория номера</summary>
        private RoomCategory _selectedRoomCategory = null!;
        /// <summary>Выбранная категория номера</summary>
        public RoomCategory SelectedRoomCategory
        {
            get { return _selectedRoomCategory; }
            set => Set(ref _selectedRoomCategory, value);
        }

        /// <summary>Загрузка списка категорий номеров</summary>
        private void LoadRoomCategoryFullList()
        {

            // Загрузка всего списка категорий номеров из базы данных.
            using (ApplicationContext db = new ApplicationContext())
            {
                RoomCategoryFullList = db.RoomCategories.ToList();
            }
        }

        /// <summary>Загрузка списка категорий номеров в зависимости от того какой санаторий был выбран</summary>
        private void LoadRoomCategoryList()
        {
            if (SelectedSanatorium != null)
            {
                var filteredRoomCategory = RoomCategoryFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();
                RoomCategoryList = new ObservableCollection<RoomCategory>(filteredRoomCategory);
            }
            else { return; }
        }
        #endregion КАТЕГОРИЯ НОМЕРА

        #region ВИД РАЗМЕЩЕНИЯ

        /// <summary>Весь список видов размещения из базы данных</summary>
        private List<AccommodationType> _accommodationTypeFullList = new List<AccommodationType>();
        /// <summary>Весь список видов размещения из базы данных</summary>
        private List<AccommodationType> AccommodationTypeFullList
        {
            get { return _accommodationTypeFullList; }
            set { _accommodationTypeFullList = value; }
        }

        /// <summary>Список видов размещения</summary>
        private ObservableCollection<AccommodationType> _accommodationTypeList = new ObservableCollection<AccommodationType>();
        /// <summary>Список видов размещения</summary>
        public ObservableCollection<AccommodationType> AccommodationTypeList
        {
            get { return _accommodationTypeList; }
            set => Set(ref _accommodationTypeList, value);
        }

        /// <summary>Выбранный вид размещения</summary>
        private AccommodationType _selectedAccommodationType = null!;
        /// <summary>Выбранный вид размещения</summary>
        public AccommodationType SelectedAccommodationType
        {
            get { return _selectedAccommodationType; }
            set => Set(ref _selectedAccommodationType, value);
        }

        /// <summary>Загрузка списка видов размещения</summary>
        private void LoadAccommodationTypeFullList()
        {

            // Загрузка всего списка видов размещения из базы данных.
            using (ApplicationContext db = new ApplicationContext())
            {
                AccommodationTypeFullList = db.AccommodationTypes.ToList();
            }
        }


        /// <summary>Загрузка списка видов размещения в зависимости от того какой санаторий был выбран</summary>
        private void LoadAccommodationTypeList()
        {
            if (SelectedSanatorium != null)
            {
                var filteredAccommodationType = AccommodationTypeFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();
                AccommodationTypeList = new ObservableCollection<AccommodationType>(filteredAccommodationType);
            }
            else { return; }
        }

        #endregion ВИД РАЗМЕЩЕНИЯ

        #region КАТЕГОРИЯ ТАРИФА

        /// <summary>Весь список категорий тарифов из базы данных</summary>
        private List<TarifCategory> _tarifCategoryFullList = new List<TarifCategory>();
        /// <summary>Весь список категорий тарифов из базы данных</summary>
        private List<TarifCategory> TarifCategoryFullList
        {
            get { return _tarifCategoryFullList; }
            set { _tarifCategoryFullList = value; }
        }

        /// <summary>Список категорий тарифов</summary>
        private ObservableCollection<TarifCategory> _tarifCategoryList = new ObservableCollection<TarifCategory>();
        /// <summary>Список категорий тарифов</summary>
        public ObservableCollection<TarifCategory> TarifCategoryList
        {
            get { return _tarifCategoryList; }
            set => Set(ref _tarifCategoryList, value);
        }

        /// <summary>Выбранная  категория тарифа</summary>
        private TarifCategory _selectedTarifCategory = null!;
        /// <summary>Выбранная  категория тарифа</summary>
        public TarifCategory SelectedTarifCategory
        {
            get { return _selectedTarifCategory; }
            set => Set(ref _selectedTarifCategory, value);
        }

        /// <summary>Загрузка списка категорий тарифов</summary>
        private void LoadTarifCategoryFullList()
        {

            // Загрузка всего списка категорий тарифов из базы данных.
            using (ApplicationContext db = new ApplicationContext())
            {
                TarifCategoryFullList = db.TarifCategories.ToList();
            }
        }

        /// <summary>Загрузка списка  категорий тарифов в зависимости от того какой санаторий был выбран</summary>
        private void LoadTarifCategoryList()
        {
            if (SelectedSanatorium != null)
            {
                var filteredTarifCategory = TarifCategoryFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();
                TarifCategoryList = new ObservableCollection<TarifCategory>(filteredTarifCategory);
            }
            else { return; }
        }

        #endregion КАТЕГОРИЯ ТАРИФА

        #region АКТУАЛЬНАЯ ДАТА ПРАЙСА

        ///// <summary>Весь список дат актуальности прайсов из базы данных</summary>
        //private List<DateTime> _priceEffectiveDateFullList = new List<DateTime>();
        ///// <summary>Весь список дат актуальности прайсов из базы данных</summary>
        //private List<DateTime> PriceEffectiveDateFullList
        //{
        //    get { return _priceEffectiveDateFullList; }
        //    set { _priceEffectiveDateFullList = value; }
        //}

        /// <summary>Список дат актуальности прайсов из базы данных</summary>
        private ObservableCollection<DateTime> _priceEffectiveDateList = new ObservableCollection<DateTime>();
        /// <summary>Список дат актуальности прайсов из базы данных</summary>
        public ObservableCollection<DateTime> PriceEffectiveDateList
        {
            get { return _priceEffectiveDateList; }
            set => Set(ref _priceEffectiveDateList, value);
        }

        /// <summary>Выбранная  дата актуального прайса</summary>
        private DateTime _selectedPriceEffectiveDate = default!;
        /// <summary>Выбранная  дата актуального прайса</summary>
        public DateTime SelectedPriceEffectiveDate
        {
            get { return _selectedPriceEffectiveDate; }
            set => Set(ref _selectedPriceEffectiveDate, value);
        }

        ///// <summary>Загрузка списка  дат актуальности прайсов</summary>
        //private void LoadPriceBookingFullList()
        //{

        //    // Загрузка всего списка  дат актуальности прайсов из базы данных.
        //    using (ApplicationContext db = new ApplicationContext())
        //    {
        //        //TarifCategoryFullList = db.TarifCategories.ToList();

        //        // TODO: 1 Получить полный список актуальных дат прайсов из таблицы PriceBooking  = ПРОТЕСТИРОВАТЬ!
        //        var priceEffectiveDates = from d in db.PriceBookings select d.PriceEffectiveDate;
        //        PriceEffectiveDateFullList = priceEffectiveDates.ToList();
        //    }
        //}

        /// <summary>Загрузка списка  дат актуальности прайсов в зависимости от того какой санаторий был выбран</summary>
        private void LoadPriceEffectiveDateList()
        {
            if (SelectedSanatorium != null)
            {
                //var filteredTarifCategory = TarifCategoryFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();
                //TarifCategoryList = new ObservableCollection<TarifCategory>(filteredTarifCategory);

                // TODO: 2. Из полного списка полученных дат выбрать  даты для текущего(выбранного) санатория

                if (SelectedSanatorium != null)
                {
                    var priceBookingLists = PriceBookingFullList.ToList();
                    var selectedPriceBookingLists = priceBookingLists.Where(p => p.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();


                    PriceEffectiveDateList = new ObservableCollection<DateTime>(priceBookingLists
                                .Where(p => p.SanatoriumID == SelectedSanatorium.SanatoriumID)          // фильтрация по идентификатору
                                .Select(p => p.PriceEffectiveDate)                                      // выбираем только даты
                                .Distinct()                                                             // убирает повторяющиеся даты
                                .ToList());                                                             // ToList() нужен, чтобы избежать проблем с отложенным выполнением и изменениями коллекции во время итерации      
                }
                else { return; }

            }
            else { return; }
        }

        #endregion АКТУАЛЬНАЯ ДАТА ПРАЙСА

        #region ЦЕЛЕВАЯ КАТЕГОРИЯ ПРАЙСА

        /// <summary>Полный список целевых категорий стоимости бронирования(Прайс для санатория, прайс для гостей)</summary>
        private List<PriceTargetCategory> _priceTargetCategoryFullList = new List<PriceTargetCategory>();
        /// <summary>Полный список целевых категорий стоимости бронирования(Прайс для санатория, прайс для гостей)</summary>
        private List<PriceTargetCategory> PriceTargetCategoryFullList
        {
            get { return _priceTargetCategoryFullList; }
            set { _priceTargetCategoryFullList = value; }
        }

        /// <summary>Список целевых категорий стоимости бронирования(Прайс для санатория, прайс для гостей)</summary>
        private ObservableCollection<PriceTargetCategory> _priceTargetCategoryList = new ObservableCollection<PriceTargetCategory>();
        /// <summary>Список целевых категорий стоимости бронирования(Прайс для санатория, прайс для гостей)</summary>
        public ObservableCollection<PriceTargetCategory> PriceTargetCategoryList
        {
            get { return _priceTargetCategoryList; }
            set => Set(ref _priceTargetCategoryList, value);
        }

        /// <summary>Выбранная  целевая категория стоимости бронирования</summary>
        private PriceTargetCategory _selectedPriceTargetCategory = null!;
        /// <summary>Выбранная  целевая категория стоимости бронирования</summary>
        public PriceTargetCategory SelectedPriceTargetCategory
        {
            get { return _selectedPriceTargetCategory; }
            set => Set(ref _selectedPriceTargetCategory, value);
        }

        /// <summary>Загрузка всего списка целевых категорий стоимости бронирования</summary>
        private void LoadPriceTargetCategoryFullList()
        {

            // Загрузка всего списка целевых категорий стоимости бронирования из базы данных.
            using (ApplicationContext db = new ApplicationContext())
            {
                PriceTargetCategoryFullList = db.PriceTargetCategories.ToList();
            }
        }

        /// <summary>Загрузка списка целевых категорий стоимости бронирования</summary>
        private void LoadPriceTargetCategoryList()
        {
            if (SelectedSanatorium != null)
            {
                PriceTargetCategoryList.Clear();
                var filteredPriceTargetCategory = PriceTargetCategoryFullList.ToList();
                PriceTargetCategoryList = new ObservableCollection<PriceTargetCategory>(filteredPriceTargetCategory);
            }
            else { return; }
        }


        #endregion ЦЕЛЕВАЯ КАТЕГОРИЯ ПРАЙСА

        #region ДАТЫ БРОНИРОВАНИЯ

        /// <summary>Дата начала бронирования</summary>
        private DateTime _startBookingDate = DateTime.Now;
        /// <summary>Дата начала бронирования</summary>
        public DateTime StartBookingDate
        {
            get { return _startBookingDate; }
            set => Set(ref _startBookingDate, value);
        }

        /// <summary>Дата окончания бронирования</summary>
        private DateTime _endBookingDate = DateTime.Now + TimeSpan.FromDays(10);
        /// <summary>Дата окончания бронирования</summary>
        public DateTime EndBookingDate
        {
            get { return _endBookingDate; }
            set => Set(ref _endBookingDate, value);
        }

        /// <summary>Дата окончания цикла бронирования</summary>
        private DateTime _endBookingDateCycle = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)
        .AddMonths(1)
        .AddDays(-1);
        /// <summary>Дата окончания цикла бронирования</summary>
        public DateTime EndBookingDateCycle
        {
            get { return _endBookingDateCycle; }
            set => Set(ref _endBookingDateCycle, value);
        }

        /// <summary>Максимальное число увеличения дней бронирования</summary>
        private Int32 _maxIncreaseNumberDays = default;
        /// <summary>Максимальное число увеличения дней бронирования</summary>
        public Int32 MaxIncreaseNumberDays
        {
            get { return _maxIncreaseNumberDays; }
            set => Set(ref _maxIncreaseNumberDays, value);
        }


        // TODO: Разобраться, почему получаю не тот результат, который ожидал в расчетах! Выдает не то количество расетов.
        // Количество дней, которые нужно перебрать для бронирования
        public Int32 CountDaysCheckBooking => (EndBookingDateCycle - StartBookingDate).Days;

        #endregion ДАТЫ БРОНИРОВАНИЯ

        #region ПРАЙСЫ

        /// <summary>Весь список прайсов из базы данных</summary>
        private List<PriceBooking> _priceBookingFullList = new List<PriceBooking>();
        /// <summary>Весь список прайсов из базы данных</summary>
        private List<PriceBooking> PriceBookingFullList
        {
            get { return _priceBookingFullList; }
            set { _priceBookingFullList = value; }
        }

        /// <summary>Список прайсов из базы данных</summary>
        private ObservableCollection<PriceBooking> _priceBookingList = new ObservableCollection<PriceBooking>();
        /// <summary>Список прайсов из базы данных</summary>
        public ObservableCollection<PriceBooking> PriceBookingList
        {
            get { return _priceBookingList; }
            set => Set(ref _priceBookingList, value);
        }

        /// <summary>Выбранный прайс</summary>
        private PriceBooking _selectedPriceBooking = null!;
        /// <summary>Выбранный прайс</summary>
        public PriceBooking SelectedPriceBooking
        {
            get { return _selectedPriceBooking; }
            set => Set(ref _selectedPriceBooking, value);
        }

        /// <summary>Загрузка всего списка прайсов</summary>
        private void LoadPriceBookingFullList()
        {

            // Загрузка всего списка прайсов из базы данных.
            using (ApplicationContext db = new ApplicationContext())
            {
                PriceBookingFullList = db.PriceBookings.ToList();
            }
        }

        /// <summary>Загрузка прайсов в зависимости от того какой санаторий был выбран</summary>
        private void LoadPriceBookingList()
        {
            if (SelectedSanatorium != null)
            {
                var filteredPriceBooking = PriceBookingFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID /*&& x.PriceEffectiveDate == SelectedPriceEffectiveDate*/).ToList();
                PriceBookingList = new ObservableCollection<PriceBooking>(filteredPriceBooking);
            }
            else { return; }
        }

        #endregion ПРАЙСЫ

        /// <summary>Выбранный расчет бронирования</summary>
        private CalcBookingData _selectedCalcBooking = null!;
        /// <summary>Выбранный расчет бронирования</summary>
        public CalcBookingData SelectedBookingOperation
        {
            get { return _selectedCalcBooking!; }
            set
            {
                Set(ref _selectedCalcBooking, value);
            }
        }

        #region РАСЧЕТ

        /// <summary>Список расчетов бронирования</summary>
        private ObservableCollection<CalcBookingData> _calcBookings = new ObservableCollection<CalcBookingData>();
        /// <summary>Список расчетов бронирования</summary>
        public ObservableCollection<CalcBookingData> CalcBookings
        {
            get { return _calcBookings; }
            set => Set(ref _calcBookings, value);
        }

        // Данные текущего расчета бронирования
        private CalcBookingData _currentCalcBookingData = null!;
        // Данные текущего расчета бронирования
        public CalcBookingData CurrentCalcBookingData
        {
            get { return _currentCalcBookingData; }
            set { _currentCalcBookingData = value; }
        }


        // Получить расчет (выводит расчет в таблицу главного окна приложения)
        private RelayCommand? _getBookingQuoteCommand;
        public RelayCommand GetBookingQuoteCommand
        {
            get
            {
                return _getBookingQuoteCommand ??
                  (_getBookingQuoteCommand = new RelayCommand(obj =>
                  {
                      //MessageBox.Show("Проверка работы команды GetBookingQuoteCommand");
                      // CalcBookings = GetObsCollectCalcBookingDataTestData();
                      GetCalcBooking();
                  }));
            }
        }

        // Список сегментов текущего обрабатываемого бронирования
        private List<BookingSegment> _bookingSegments = null!;
        // Список сегментов текущего обрабатываемого бронирования
        public List<BookingSegment> BookingSegments
        {
            get { return _bookingSegments; }
            set { _bookingSegments = value; }
        }

        // Сумма текущего обрабатываемого бронирования
        private Decimal _totalBookingSum = default;
        // Сумма текущего обрабатываемого бронирования
        public Decimal TotalBookingSum
        {
            get { return _totalBookingSum; }
            set { _totalBookingSum = value; }
        }



        // TODO: Переработать (почистить) метод
        // Получить расчет бронирования(-ий)
        private void GetCalcBooking()
        {


            // Получаем прайс по заданным параметрам из формы главного окна
            // Проверка выбраны ли параметры:
            if (SelectedSanatorium != null && SelectedAccommodationType != null && SelectedPriceTargetCategory != null && SelectedTarifCategory != null && SelectedRoomCategory != null)
            {
                // Изменяемые даты:
                DateTime startBookingDate = StartBookingDate;
                DateTime endBookingDate = EndBookingDate;
                DateTime endBookingDateCycle = EndBookingDateCycle;

                // TODO: Вынести в отдельный метод
                List<PriceBooking> filteredPriceBooking = PriceBookingFullList.Where(x => x.SanatoriumID == SelectedSanatorium!.SanatoriumID && x.PriceEffectiveDate == SelectedPriceEffectiveDate && x.AccommodationTypeID == SelectedAccommodationType!.AccommodationTypeID && x.PriceTargetCategoryID == SelectedPriceTargetCategory!.PriceTargetCategoryID && x.TarifCategoryID == SelectedTarifCategory!.TarifCategoryID && x.RoomCategoryID == SelectedRoomCategory.RoomCategoryID).ToList();

                // Очищаем список
                CalcBookings.Clear();

                // TODO: Добавить проверку вводимых дат. Можно ориентироваться на даты, которые были отобраны в выборке
                BookingRequest request = null!;
                request = new BookingRequest
                {
                    StartDateBookingPeriod = startBookingDate,
                    EndDateBookingPeriod = endBookingDate
                };

                // TODO: Разработать механизм получения ID из БД
                Int32 currentCalcBookingDataID = 1;

                // Заполняем список расчетов бронирования CalcBookings     
                for (Int32 k = 1; k < CountDaysCheckBooking; k++) // Цикл перебора дней в периоде для бронирования
                {
                    // В этом цикле проходим по периоду с StartBookingDate по EndBookingDate, до тех пор пока StartBookingDate не достигнет значения EndDateBookingCycle, и производим расчет по этому периоду.                     

                    if (MaxIncreaseNumberDays == 0)
                    {
                        // TODO: Определить алгоритм по которому будет определяться, по какому прайсу будет вестись расчет(для гостей или санатория)
                        // Расчет по "ночному" правилу
                        // BookingSegments = BookingCalculator.CalculateSegmentsDoNighttimeRule(pricePeriodSegments, request);

                        request = new BookingRequest
                        {
                            StartDateBookingPeriod = startBookingDate,
                            EndDateBookingPeriod = endBookingDate
                        };

                        BookingSegments = BookingCalculator.CalculateSegmentsDoNighttimeRule(filteredPriceBooking, request);

                        //CurrentCalcBookingData = null!;
                        //CurrentCalcBookingData = new CalcBookingData
                        //{
                        //    CalcBookingDataID = currentCalcBookingDataID,
                        //    PriceEffectiveDate = SelectedPriceEffectiveDate,
                        //    StartDate = startBookingDate,
                        //    EndDate = endBookingDate,
                        //    CurrentSanatorium = SelectedSanatorium,
                        //    CurrentRoomCategory = SelectedRoomCategory,
                        //    CurrentAccommodationType = SelectedAccommodationType,
                        //    CurrentTarifCategory = SelectedTarifCategory,
                        //    TotalBookingSum = BookingSegments.Sum(p => p.TotalPrice)
                        //};

                        //CalcBookings.Add(CurrentCalcBookingData);
                        AddCalcBookingData(currentCalcBookingDataID, SelectedPriceEffectiveDate, startBookingDate, endBookingDate, SelectedSanatorium, SelectedRoomCategory, SelectedAccommodationType, SelectedTarifCategory, BookingSegments.Sum(p => p.TotalPrice));
                        return;
                    }

                    for (Int32 i = 1; i < MaxIncreaseNumberDays + 1; i++) // Цикл увеличения количества дней бронирования
                    {

                        //// TODO: Добавить проверку вводимых дат. Можно ориентироваться на даты, которые были отобраны в выборке
                        //BookingRequest request = null!;
                        request = new BookingRequest
                        {
                            StartDateBookingPeriod = startBookingDate,
                            EndDateBookingPeriod = endBookingDate
                        };

                        // TODO: Определить алгоритм по которому будет определяться, по какому прайсу будет вестись расчет(для гостей или санатория)
                        // Расчет по "ночному" правилу
                        // BookingSegments = BookingCalculator.CalculateSegmentsDoNighttimeRule(pricePeriodSegments, request);
                        BookingSegments = BookingCalculator.CalculateSegmentsDoNighttimeRule(filteredPriceBooking, request);

                        //CurrentCalcBookingData = null!;
                        //CurrentCalcBookingData = new CalcBookingData
                        //{
                        //    CalcBookingDataID = currentCalcBookingDataID,
                        //    PriceEffectiveDate = SelectedPriceEffectiveDate,
                        //    StartDate = startBookingDate,
                        //    EndDate = endBookingDate,
                        //    CurrentSanatorium = SelectedSanatorium,
                        //    CurrentRoomCategory = SelectedRoomCategory,
                        //    CurrentAccommodationType = SelectedAccommodationType,
                        //    CurrentTarifCategory = SelectedTarifCategory,
                        //    TotalBookingSum = BookingSegments.Sum(p => p.TotalPrice)
                        //};

                        //CalcBookings.Add(CurrentCalcBookingData);


                        AddCalcBookingData(currentCalcBookingDataID, SelectedPriceEffectiveDate, startBookingDate, endBookingDate, SelectedSanatorium, SelectedRoomCategory, SelectedAccommodationType, SelectedTarifCategory, BookingSegments.Sum(p => p.TotalPrice));
                        // Увеличение значений
                        currentCalcBookingDataID++;
                        endBookingDate = endBookingDate.AddDays(1); // Увеличиваем endBookingDate на 1 день
                    }
                    startBookingDate = startBookingDate.AddDays(1); // Увеличиваем startBookingDate на 1 день
                    endBookingDate = EndBookingDate.AddDays(k); // Увеличиваем EndBookingDate на k дней и обновляем значение переменной endBookingDate
                }

            }
            else
            {
                // TODO: разобраться почему не всегда при не выбранных параметрах не выдает сообщение
                MessageBox.Show("Не все параметры выбраны!");
            }
        }

        private void AddCalcBookingData(Int32 calcBookingID, DateTime priceEffectiveDate, DateTime startDate, DateTime endDate, Sanatorium currentSanatorium, RoomCategory currentRoomCategory, AccommodationType currentAccommodationType, TarifCategory currentTarifCategory, Decimal totalBookingSum)
        {
            CurrentCalcBookingData = null!;
            CurrentCalcBookingData = new CalcBookingData
            {
                CalcBookingDataID = calcBookingID,
                PriceEffectiveDate = priceEffectiveDate,
                StartDate = startDate,
                EndDate = endDate,
                CurrentSanatorium = currentSanatorium,
                CurrentRoomCategory = currentRoomCategory,
                CurrentAccommodationType = currentAccommodationType,
                CurrentTarifCategory = currentTarifCategory,
                TotalBookingSum = totalBookingSum
            };

            CalcBookings.Add(CurrentCalcBookingData);
        }
        #endregion РАСЧЕТ


        #region СОХРАНЕНИЕ В EXCEL

        private Boolean IsFileAvailable(String filePath)
        {
            try
            {
                using var stream = new FileStream(
                    filePath,
                    FileMode.OpenOrCreate,
                    FileAccess.ReadWrite,
                    FileShare.None);

                return true;
            }
            catch (IOException)
            {
                return false;
            }
        }

        private void OpenExcel(string filePath)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть Excel: {ex.Message}");
            }
        }

        // Сохранить в Excel
        private RelayCommand? _saveToExcelCommand;
        public RelayCommand SaveToExcelCommand
        {
            get
            {
                return _saveToExcelCommand ??
                  (_saveToExcelCommand = new RelayCommand(obj =>
                  {

                      if (CalcBookings != null && CalcBookings.Count > 0)
                      {

                          // Создаем рабочую книгу Excel
                          using var workbook = new XSSFWorkbook();
                          var sheet = workbook.CreateSheet("Лист1");

                          // Стили: дата и общий
                          var dateStyle = workbook.CreateCellStyle();
                          dateStyle.DataFormat = (short)workbook.CreateDataFormat().GetFormat("dd.MM.yyyy");

                          // Создаём стиль числового формата
                          var numberStyle = workbook.CreateCellStyle();
                          numberStyle.DataFormat = workbook.CreateDataFormat().GetFormat("0");

                          var headerStyle = workbook.CreateCellStyle();
                          // headerStyle.FillForegroundColor = NPOI.HPSF.HSSFColor.Grey25Percent.Index;
                          // headerStyle.FillPattern = FillPattern.SolidForeground;

                          // Заголовки
                          var headerRow = sheet.CreateRow(0);
                          string[] headers = { "ID", "Санаторий", "Категория номера", "Дата заезда", "Дата выезда", "Продолжительность", "Тип размещения", "Тариф", "Стоимость путевки" };
                          for (Int32 i = 0; i < headers.Length; i++)
                          {
                              var cell = headerRow.CreateCell(i);
                              cell.SetCellValue(headers[i]);
                              cell.CellStyle = headerStyle;
                          }

                          // TODO: заменить тестовые данные на рабочие!
                          // CalcBookingData[] data = GetObsCollectCalcBookingDataTestData().ToArray();
                          CalcBookingData[] data = CalcBookings.ToArray();

                          // Данные
                          for (Int32 i = 0; i < data.Length; i++)
                          {
                              Int32 rowNum = i + 1;
                              var row = sheet.CreateRow(rowNum);

                              row.CreateCell(0).SetCellValue(data[i].CalcBookingDataID); // Выводит ID

                              var sanatoriumNameCell = row.CreateCell(1);
                              sanatoriumNameCell.SetCellValue(data[i].CurrentSanatorium.SanatoriumName); // Название санатория
                              sanatoriumNameCell.CellStyle = dateStyle;

                              var roomCaregoryCell = row.CreateCell(2);
                              roomCaregoryCell.SetCellValue(data[i].CurrentRoomCategory.RoomCategoryName); // Название категории номера
                              roomCaregoryCell.CellStyle = dateStyle;

                              var startDateCell = row.CreateCell(3);
                              startDateCell.SetCellValue(data[i].StartDate); // Дата начала бронирования
                              startDateCell.CellStyle = dateStyle;

                              var endDateCell = row.CreateCell(4);
                              endDateCell.SetCellValue(data[i].EndDate); // Дата окончания  бронирования
                              endDateCell.CellStyle = dateStyle;

                              var countDaysCell = row.CreateCell(5);
                              countDaysCell.SetCellValue(data[i].CountDays); //  Количество дней бронирования CurrentAccommodationType
                              countDaysCell.CellStyle = numberStyle;

                              var accommodationTypeCell = row.CreateCell(6);
                              accommodationTypeCell.SetCellValue(data[i].CurrentAccommodationType.AccommodationTypeName); //  Тип размещения 
                              accommodationTypeCell.CellStyle = dateStyle;

                              var tarifCategoryNameCell = row.CreateCell(7);
                              tarifCategoryNameCell.SetCellValue(data[i].CurrentTarifCategory.TarifCategoryName); //  Тариф
                              tarifCategoryNameCell.CellStyle = dateStyle;


                              var totalBookingSumCell = row.CreateCell(8);
                              totalBookingSumCell.SetCellValue(Convert.ToDouble(data[i].TotalBookingSum));

                              //// Сохранение
                              //using var fs = new FileStream("Result_Calc.xlsx", FileMode.Create, FileAccess.Write);
                              //workbook.Write(fs);
                          }

                          String filePath = "Result_Calc.xlsx";

                          if (!IsFileAvailable(filePath))
                          {
                              MessageBox.Show("Закройте файл Excel перед сохранением.");
                              return;
                          }

                          using var fs = new FileStream(
                              filePath,
                              FileMode.Create,
                              FileAccess.Write);

                          workbook.Write(fs);

                          OpenExcel(filePath);
                      }

                  }));
            }
        }


        #endregion СОХРАНЕНИЕ В EXCEL

        /// <summary>Загрузка списков из базы данных</summary>
        private void LoadingListsFromDatabase()
        {
            CleanFields(); // Очищаем поля	
            LoadPriceBookingFullList(); // Загрузка всех прайсов	
            LoadSanatoriumList(); // Загрузка списка санаториев
            LoadRoomCategoryFullList(); // Загрузка всех категорий номеров
            LoadAccommodationTypeFullList(); // Загрузка всех видов размещения
            LoadTarifCategoryFullList(); // Загрузка всех категорий тарифов
            LoadPriceTargetCategoryFullList();  // Загрузка всех целевых категорий стоимости бронирования

        }

        /// <summary>Очистить поля</summary>
        private void CleanFields()
        {
            SanatoriumList.Clear();
            RoomCategoryList.Clear();
            AccommodationTypeList.Clear();
            TarifCategoryList.Clear();
            PriceTargetCategoryList.Clear();
            PriceBookingList.Clear();
        }
    }
}

