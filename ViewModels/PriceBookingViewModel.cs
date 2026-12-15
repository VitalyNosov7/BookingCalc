using BookingCalc.Commands;
using BookingCalc.DataBase;
using BookingCalc.Models;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using BookingCalc.Views.Services;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookingCalc.ViewModels
{
    /// <summary>Модель-Представление Прайс бронирования</summary>
    public class PriceBookingViewModel : ViewModelBase
    {

        public PriceBookingViewModel(IDialogService dialogService)
        {
            ExtractDataPriceBookingFromDBCommand.Execute(null!);
            _dialogService = dialogService;
            LoadingListsFromDatabase();
        }

        // Взаимодействие с диалоговыми окнами
        private readonly IDialogService _dialogService;

        private OpenWindowsCommands _openWindowsCommands = new OpenWindowsCommands(new WindowManager());

        public OpenWindowsCommands OpenWindowsCommands
        {
            get { return _openWindowsCommands; }
            set { _openWindowsCommands = value; }
        }

        #region ПРАЙС БРОНИРОВАНИЯ





        /// <summary>Список прайсов бронирования</summary>
        private ObservableCollection<PriceBooking> _priceBookingList = new ObservableCollection<PriceBooking>();
        /// <summary>Список прайсов бронирования</summary>
        public ObservableCollection<PriceBooking> PriceBookingList
        {
            get { return _priceBookingList; }
            set => Set(ref _priceBookingList, value);
        }

        /// <summary>Выбранный прайс бронирования</summary>
        private PriceBooking _selectedPriceBooking = null!;
        /// <summary>Выбранный прайс бронирования</summary>
        public PriceBooking SelectedPriceBooking
        {
            get { return _selectedPriceBooking!; }
            set
            {
                Set(ref _selectedPriceBooking, value);
                FillPropertyPriceBooking();
            }
        }

        /// <summary>Заполнить свойства категории номеров</summary>
        private void FillPropertyPriceBooking()
        {
            if (SelectedPriceBooking != null)
            {
                PriceBookingID = SelectedPriceBooking.PriceBookingID;
                SanatoriumID = SelectedPriceBooking.SanatoriumID;
                SelectedSanatorium = GetObjectFromListByID(SelectedPriceBooking.SanatoriumID, new Sanatorium(), SanatoriumList, "SanatoriumID");
                SelectedAccommodationType = GetObjectFromListByID(SelectedPriceBooking.AccommodationTypeID, new AccommodationType(), AccommodationTypeList, "AccommodationTypeID");
                SelectedRoomCategory = GetObjectFromListByID(SelectedPriceBooking.RoomCategoryID, new RoomCategory(), RoomCategoryList, "RoomCategoryID");
                SelectedTarifCategory = GetObjectFromListByID(SelectedPriceBooking.TarifCategoryID, new TarifCategory(), TarifCategoryList, "TarifCategoryID");
                SelectedPriceTargetCategory = GetObjectFromListByID(SelectedPriceBooking.PriceTargetCategoryID, new PriceTargetCategory(), PriceTargetCategoryList, "PriceTargetCategoryID");
                PriceEffectiveDate = SelectedPriceBooking.PriceEffectiveDate;
                StartDatePeriodPrice = SelectedPriceBooking.StartDatePeriodPrice;
                EndDatePeriodPrice = SelectedPriceBooking.EndDatePeriodPrice;
                PricePeriodDay = SelectedPriceBooking.PricePeriodDay;

            }
            else
            {
                return;
            }

        }

        /// <summary>Получить объект из списка по ID</summary>
        /// <param name="usedIDToSearchForAnObject">Идентификатор</param>
        /// <returns>Объект</returns>
        private T GetObjectFromListByID<T>(Int32 usedIDToSearchForAnObject, T objectBeingSought, ObservableCollection<T> listObject, String propertyName)
        {
            T? result;

            objectBeingSought = listObject.FirstOrDefault(a => Equals(GetPropertyValue(a, propertyName), usedIDToSearchForAnObject));
            result = objectBeingSought!;

            return result;
        }


        /// <summary>Возвращает свойство объекта</summary>
        /// <param name="targetObject"></param>
        /// <param name="propertyName"></param>
        /// <returns>Свойство объекта</returns>
        private Object? GetPropertyValue(Object targetObject, String propertyName)
        {
            return targetObject.GetType().GetProperty(propertyName)?.GetValue(targetObject);
        }

        /// <summary>Идентификатор стоимости бронирования</summary>
        private Int32 _priceBookingID = default;
        /// <summary>Идентификатор стоимости бронирования</summary>
        public Int32 PriceBookingID
        {
            get { return _priceBookingID; }
            set => Set(ref _priceBookingID, value);
        }

        /// <summary>Дата вступления цены в силу</summary>
        private DateTime _priceEffectiveDate = DateTime.Now;
        /// <summary>Дата вступления цены в силу</summary>
        public DateTime PriceEffectiveDate
        {
            get { return _priceEffectiveDate; }
            set => Set(ref _priceEffectiveDate, value);
        }

        /// <summary>Дата начала периода стоимости бронирования</summary>
        private DateTime _startDatePeriodPrice = DateTime.Now;
        /// <summary>Дата начала периода стоимости бронирования</summary>
        public DateTime StartDatePeriodPrice
        {
            get { return _startDatePeriodPrice; }
            set => Set(ref _startDatePeriodPrice, value);
        }

        /// <summary>Дата окончания периода стоимости бронирования</summary>
        private DateTime _endDatePeriodPrice = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1).AddDays(-1);
        /// <summary>Дата окончания периода стоимости бронирования</summary>
        public DateTime EndDatePeriodPrice
        {
            get { return _endDatePeriodPrice; }
            set => Set(ref _endDatePeriodPrice, value);
        }

        /// <summary>Стоимость 1 дня(ночи) бронирования</summary>
        private Decimal _pricePeriodDay = default;
        /// <summary>Стоимость 1 дня(ночи) бронирования</summary>
        public Decimal PricePeriodDay
        {
            get { return _pricePeriodDay; }
            set => Set(ref _pricePeriodDay, value);
        }


        #endregion ПРАЙС БРОНИРОВАНИЯ

        // ================================================================================

        #region САНАТОРИЙ

        /// <summary>Список санаториев</summary>
        private ObservableCollection<Sanatorium> _sanatoriumList = new ObservableCollection<Sanatorium>();
        /// <summary>Список санаториев</summary>
        public ObservableCollection<Sanatorium> SanatoriumList
        {
            get { return _sanatoriumList; }
            set => Set(ref _sanatoriumList, value);
        }

        /// <summary>Выбранный санаторий</summary>
        private Sanatorium _selectedSanatorium = new Sanatorium();
        /// <summary>Выбранный санаторий</summary>
        public Sanatorium SelectedSanatorium
        {
            get { return _selectedSanatorium!; }
            set
            {
                Set(ref _selectedSanatorium, value);
                if (SelectedSanatorium != null)
                {
                    SanatoriumID = SelectedSanatorium.SanatoriumID;
                    LoadRoomCategoryList();
                    LoadAccommodationTypeList();
                    LoadTarifCategoryList();
                    LoadPriceTargetCategoryList();
                }
                else { return; }

            }
        }

        /// <summary>Идентификатор санатория</summary>
        private Int32 _sanatoriumID = default;
        /// <summary>Идентификатор санатория</summary>
        public Int32 SanatoriumID
        {
            get { return _sanatoriumID; }
            set => Set(ref _sanatoriumID, value);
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
                      SanatoriumList.Clear();
                      RoomCategoryList.Clear();
                      AccommodationTypeList.Clear();
                      TarifCategoryList.Clear();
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



        #endregion САНАТОРИЙ

        // ================================================================================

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


        /// <summary>Идентификатор категории номера</summary>
        private Int32 _roomCategoryID = default;
        /// <summary>Идентификатор категории номера</summary>
        public Int32 RoomCategoryID
        {
            get { return _roomCategoryID; }
            set => Set(ref _roomCategoryID, value);
        }


        // Загрузка списка категорий номеров из базы данных
        private RelayCommand? _loadingRoomCategoryListFromDatabaseCommand;
        public RelayCommand LoadingRoomCategoryListFromDatabaseCommand
        {
            get
            {
                return _loadingRoomCategoryListFromDatabaseCommand ??
                  (_loadingRoomCategoryListFromDatabaseCommand = new RelayCommand(obj =>
                  {
                      LoadRoomCategoryFullList();
                      LoadRoomCategoryList();
                  }));
            }
        }
        #endregion КАТЕГОРИЯ НОМЕРА

        // ================================================================================

        #region ВИД РАЗМЕЩЕНИЯ

        /// <summary>Весь список вида размещения из базы данных</summary>
        private List<AccommodationType> _accommodationTypeFullList = new List<AccommodationType>();
        /// <summary>Весь список вида размещения из базы данных</summary>
        private List<AccommodationType> AccommodationTypeFullList
        {
            get { return _accommodationTypeFullList; }
            set { _accommodationTypeFullList = value; }
        }

        /// <summary>Список вида размещения</summary>
        private ObservableCollection<AccommodationType> _accommodationTypeList = new ObservableCollection<AccommodationType>();
        /// <summary>Список вида размещения</summary>
        public ObservableCollection<AccommodationType> AccommodationTypeList
        {
            get { return _accommodationTypeList; }
            set => Set(ref _accommodationTypeList, value);
        }

        /// <summary>Выбранный вида размещения</summary>
        private AccommodationType _selectedAccommodationType = null!;
        /// <summary>Выбранный вида размещения</summary>
        public AccommodationType SelectedAccommodationType
        {
            get { return _selectedAccommodationType; }

            set => Set(ref _selectedAccommodationType, value);
        }

        /// <summary>Идентификатор вида размещения</summary>
        private Int32 _accommodationTypeID = default;
        /// <summary>Идентификатор вида размещения</summary>
        public Int32 AccommodationTypeID
        {
            get { return _accommodationTypeID; }
            set => Set(ref _accommodationTypeID, value);
        }


        /// <summary>Загрузка полного списка видов размещения</summary>
        private void LoadAccommodationTypeFullList()
        {

            /// <summary>Загрузка полного списка видов размещения</summary>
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

        // Загрузка списка видах размещения из базы данных
        private RelayCommand? _loadingAccommodationTypeListFromDatabaseCommand;
        public RelayCommand LoadingAccommodationTypeListFromDatabaseCommand
        {
            get
            {
                return _loadingAccommodationTypeListFromDatabaseCommand ??
                  (_loadingAccommodationTypeListFromDatabaseCommand = new RelayCommand(obj =>
                  {
                      LoadAccommodationTypeFullList();
                      LoadAccommodationTypeList();
                  }));
            }
        }

        #endregion ВИД РАЗМЕЩЕНИЯ

        // ================================================================================

        #region ТАРИФ

        /// <summary>Весь список тарифов из базы данных</summary>
        private List<TarifCategory> _tarifCategoryFullList = new List<TarifCategory>();
        /// <summary>Весь список тарифов из базы данных</summary>
        private List<TarifCategory> TarifCategoryFullList
        {
            get { return _tarifCategoryFullList; }
            set { _tarifCategoryFullList = value; }
        }

        /// <summary>Список тарифов</summary>
        private ObservableCollection<TarifCategory> _tarifCategoryList = new ObservableCollection<TarifCategory>();
        /// <summary>Список тарифов</summary>
        public ObservableCollection<TarifCategory> TarifCategoryList
        {
            get { return _tarifCategoryList; }
            set => Set(ref _tarifCategoryList, value);
        }

        /// <summary>Выбранный тариф</summary>
        private TarifCategory _selectedTarifCategory = null!;
        /// <summary>Выбранный тариф</summary>
        public TarifCategory SelectedTarifCategory
        {
            get { return _selectedTarifCategory; }

            set => Set(ref _selectedTarifCategory, value);
        }

        /// <summary>Идентификатор категории тарифа</summary>
        private Int32 _tarifCategoryID = default;
        /// <summary>Идентификатор категории тарифа</summary>
        public Int32 TarifCategoryID
        {
            get { return _tarifCategoryID; }
            set => Set(ref _tarifCategoryID, value);
        }


        /// <summary>Загрузка полного списка тарифов</summary>
        private void LoadTarifCategoryFullList()
        {

            /// <summary>Загрузка полного списка видов размещения</summary>
            using (ApplicationContext db = new ApplicationContext())
            {
                TarifCategoryFullList = db.TarifCategories.ToList();
            }
        }

        /// <summary>Загрузка списка тарифов в зависимости от того какой санаторий был выбран</summary>
        private void LoadTarifCategoryList()
        {
            if (SelectedSanatorium != null)
            {
                var filteredTarifCategory = TarifCategoryFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();
                TarifCategoryList = new ObservableCollection<TarifCategory>(filteredTarifCategory);
            }
            else { return; }
        }

        // Загрузка списка категория тарифа из базы данных
        private RelayCommand? _loadingTarifCategoryListFromDatabaseCommand;
        public RelayCommand LoadingTarifCategoryListFromDatabaseCommand
        {
            get
            {
                return _loadingTarifCategoryListFromDatabaseCommand ??
                  (_loadingTarifCategoryListFromDatabaseCommand = new RelayCommand(obj =>
                  {
                      LoadTarifCategoryFullList();
                      LoadTarifCategoryList();
                  }));
            }
        }


        // Загрузка списка целевых категорий прайса из базы данных
        private RelayCommand? _loadingPriceTargetCategoryListFromDatabaseCommand;
        public RelayCommand LoadingPriceTargetCategoryListFromDatabaseCommand
        {
            get
            {
                return _loadingPriceTargetCategoryListFromDatabaseCommand ??
                  (_loadingPriceTargetCategoryListFromDatabaseCommand = new RelayCommand(obj =>
                  {
                      LoadPriceTargetCategoryFullList();
                      LoadPriceTargetCategoryList();
                  }));
            }
        }

        #endregion ТАРИФ

        #region ЦЕЛЕВАЯ КАТЕГОРИЯ ПРАЙСА

        /// <summary>Весь список целевых категорий прайсов из базы данных</summary>
        private List<PriceTargetCategory> _priceTargetCategoryFullList = new List<PriceTargetCategory>();
        /// <summary>Весь список целевых категорий прайсов из базы данных</summary>
        private List<PriceTargetCategory> PriceTargetCategoryFullList
        {
            get { return _priceTargetCategoryFullList; }
            set { _priceTargetCategoryFullList = value; }
        }


        /// <summary>Список целевых категорий прайсов</summary>
        private ObservableCollection<PriceTargetCategory> _priceTargetCategoryList = new ObservableCollection<PriceTargetCategory>();
        /// <summary>Список целевых категорий прайсов</summary>
        public ObservableCollection<PriceTargetCategory> PriceTargetCategoryList
        {
            get { return _priceTargetCategoryList; }
            set => Set(ref _priceTargetCategoryList, value);
        }

        /// <summary>Выбранная целевая категория прайсов</summary>
        private PriceTargetCategory _selectedPriceTargetCategory = null!;
        /// <summary>Выбранная целевая категория прайсов</summary>
        public PriceTargetCategory SelectedPriceTargetCategory
        {
            get { return _selectedPriceTargetCategory; }

            set => Set(ref _selectedPriceTargetCategory, value);
        }


        /// <summary>Идентификатор целевой категории стоимости бронирования</summary>
        private Int32 _priceTargetCategoryID = default;
        /// <summary>Идентификатор целевой категории стоимости бронирования</summary>
        public Int32 PriceTargetCategoryID
        {
            get { return _priceTargetCategoryID; }
            set => Set(ref _priceTargetCategoryID, value);
        }

        /// <summary>Целевая категория стоимости бронирования</summary>
        private PriceTargetCategory _currentPriceTargetCategory = null!;
        /// <summary>Целевая категория стоимости бронирования</summary>
        public PriceTargetCategory CurrentPriceTargetCategory
        {
            get { return _currentPriceTargetCategory; }
            set => Set(ref _currentPriceTargetCategory, value);
        }

        /// <summary>Загрузка полного списка целевых категорий стоимости бронирования</summary>
        private void LoadPriceTargetCategoryFullList()
        {

            /// <summary>Загрузка полного списка видов размещения</summary>
            using (ApplicationContext db = new ApplicationContext())
            {
                PriceTargetCategoryFullList = db.PriceTargetCategories.ToList();
            }
        }

        /// <summary>Загрузка списка целевых категорий стоимости бронирования в зависимости от того какой санаторий был выбран</summary>
        private void LoadPriceTargetCategoryList()
        {
            if (SelectedSanatorium != null)
            {
                // var filteredPriceTargetCategory = PriceTargetCategoryFullList.Where(x => x.SanatoriumID == SelectedSanatorium.SanatoriumID).ToList();
                var filteredPriceTargetCategory = PriceTargetCategoryFullList.ToList();
                PriceTargetCategoryList = new ObservableCollection<PriceTargetCategory>(filteredPriceTargetCategory);
            }
            else { return; }
        }

        #endregion ЦЕЛЕВАЯ КАТЕГОРИЯ ПРАЙСА

        // ================================================================================

        #region КОМАНДЫ

        // Получение данных о прайсе бронирования из базы данных
        private RelayCommand? _extractDataPriceBookingFromDBCommand;
        // Получение данных о прайсе бронирования из базы данных
        public RelayCommand ExtractDataPriceBookingFromDBCommand
        {
            get
            {
                return _extractDataPriceBookingFromDBCommand ??
                  (_extractDataPriceBookingFromDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          List<PriceBooking> priceBookingList = db.PriceBookings.ToList();
                          PriceBookingList.Clear();
                          foreach (PriceBooking priceBooking in priceBookingList)
                          {

                              // Находим объект Sanatorium по ID. Найденный объект помещаем в свойство PriceBooking.CurrentSanatorium
                              Sanatorium? foundSanatorium = db.Sanatoriums.Find(priceBooking.SanatoriumID);
                              // Находим объект RoomCategory по ID. Найденный объект помещаем в свойство PriceBooking.CurrentSanatorium
                              RoomCategory? foundRoomCategory = db.RoomCategories.Find(priceBooking.RoomCategoryID);
                              // Находим объект AccommodationType по ID. Найденный объект помещаем в свойство PriceBooking.CurrentAccommodationType
                              AccommodationType? foundAccommodationType = db.AccommodationTypes.Find(priceBooking.AccommodationTypeID);
                              // Находим объект PriceTargetCategory по ID. Найденный объект помещаем в свойство PriceTargetCategory.CurrentPriceTargetCategory
                              PriceTargetCategory? foundPriceTargetCategory = db.PriceTargetCategories.Find(priceBooking.PriceTargetCategoryID);
                              if (foundSanatorium != null && foundRoomCategory != null && foundAccommodationType != null && foundPriceTargetCategory != null)
                              {
                                  Sanatorium createdNewSanatorium = new Sanatorium
                                  {
                                      SanatoriumID = foundSanatorium.SanatoriumID,
                                      SanatoriumName = foundSanatorium.SanatoriumName
                                  };
                                  priceBooking.CurrentSanatorium = createdNewSanatorium;

                                  RoomCategory createdNewRoomCategory = new RoomCategory
                                  {
                                      RoomCategoryID = foundRoomCategory.RoomCategoryID,
                                      RoomCategoryName = foundRoomCategory.RoomCategoryName
                                  };
                                  priceBooking.CurrentRoomCategory = createdNewRoomCategory;

                                  AccommodationType createdAccommodationType = new AccommodationType
                                  {
                                      AccommodationTypeID = foundAccommodationType.AccommodationTypeID,
                                      AccommodationTypeName = foundAccommodationType.AccommodationTypeName
                                  };
                                  priceBooking.CurrentAccommodationType = createdAccommodationType;

                                  PriceTargetCategory createdNewPriceTargetCategory = new PriceTargetCategory
                                  {
                                      PriceTargetCategoryID = foundPriceTargetCategory.PriceTargetCategoryID,
                                      PriceTargetCategoryName = foundPriceTargetCategory.PriceTargetCategoryName
                                  };
                                  priceBooking.CurrentPriceTargetCategory = createdNewPriceTargetCategory;

                                  PriceBookingList.Add(priceBooking);
                              }
                              else
                              {
                                  MessageBox.Show("Данные  не найдены в базе данных!");
                                  return;
                              }

                          }

                          SelectedPriceBooking = null!;
                          //ExtractDataSanatoriumFromDBCommand.Execute(null!);
                          ClearPropertyPriceBooking();
                      }

                  }));
            }
        }

        // Загрузка списков из базы данных
        private RelayCommand? _loadingListsFromDatabaseCommand;
        public RelayCommand LoadingListsFromDatabaseCommand
        {
            get
            {
                return _loadingListsFromDatabaseCommand ??
                  (_loadingListsFromDatabaseCommand = new RelayCommand(obj =>
                  {
                      LoadingListsFromDatabase();
                  }));
            }
        }



        // Добавление данных о прайсе бронирования в базу данных
        private RelayCommand? _addPriceBookingFromDBCommand;
        // Добавление данных о прайсе бронирования в базу данных
        public RelayCommand AddPriceBookingFromDBCommand
        {
            get
            {
                return _addPriceBookingFromDBCommand ??
                  (_addPriceBookingFromDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          PriceBooking newPriceBooking = CreateNewPriceBooking();
                          if (newPriceBooking != null)
                          {
                              db.PriceBookings.Add(newPriceBooking);
                              db.SaveChanges();

                              // TODO: Подумать как еще можно обновлять данные
                              ExtractDataPriceBookingFromDBCommand.Execute(null!);
                          }
                          else
                          {
                              return;
                          }
                      }

                  }));
            }
        }

        // Редактирование данных о прайсе бронирования в базе данных
        private RelayCommand? _editPriceBookingToDBCommand;
        // Редактирование данных о прайсе бронирования в базе данных
        public RelayCommand EditPriceBookingToDBCommand
        {
            get
            {
                return _editPriceBookingToDBCommand ??
                  (_editPriceBookingToDBCommand = new RelayCommand(obj =>
                  {
                      if (SelectedSanatorium != null && SelectedAccommodationType != null && SelectedPriceTargetCategory != null && SelectedRoomCategory != null && SelectedTarifCategory != null && PricePeriodDay > 0)
                      {
                          using (ApplicationContext db = new ApplicationContext())
                          {

                              PriceBooking? selectedPriceBooking = SelectedPriceBooking;
                              PriceBooking editedPriceBooking = CreateNewPriceBooking();
                              PriceBooking? foundEditedPriceBooking = db.PriceBookings.Find(selectedPriceBooking.PriceBookingID);

                              if (foundEditedPriceBooking != null)
                              {
                                  bool? confirmed = _dialogService.Confirm("Подтверждение редактирования", $"Вы действительно хотите редактировать дынне прайса c ID «{foundEditedPriceBooking.PriceBookingID}» ?");

                                  if (confirmed == true) // Если подтверждаем редактирования
                                  {
                                      // TODO: Подумать как можно сдклать валидатор                                      

                                      if (foundEditedPriceBooking.SanatoriumID != editedPriceBooking.SanatoriumID)
                                      { foundEditedPriceBooking.SanatoriumID = editedPriceBooking.SanatoriumID; }

                                      if (foundEditedPriceBooking.AccommodationTypeID != editedPriceBooking.AccommodationTypeID)
                                      { foundEditedPriceBooking.AccommodationTypeID = editedPriceBooking.AccommodationTypeID; }

                                      if (foundEditedPriceBooking.PriceTargetCategoryID != editedPriceBooking.PriceTargetCategoryID)
                                      { foundEditedPriceBooking.PriceTargetCategoryID = editedPriceBooking.PriceTargetCategoryID; }

                                      if (foundEditedPriceBooking.RoomCategoryID != editedPriceBooking.RoomCategoryID)
                                      { foundEditedPriceBooking.RoomCategoryID = editedPriceBooking.RoomCategoryID; }

                                      if (foundEditedPriceBooking.TarifCategoryID != editedPriceBooking.TarifCategoryID)
                                      { foundEditedPriceBooking.TarifCategoryID = editedPriceBooking.TarifCategoryID; }

                                      if (foundEditedPriceBooking.PricePeriodDay != editedPriceBooking.PricePeriodDay)
                                      { foundEditedPriceBooking.PricePeriodDay = editedPriceBooking.PricePeriodDay; }

                                      db.SaveChanges();

                                      // TODO: Подумать как еще можно обновлять данные
                                      ExtractDataPriceBookingFromDBCommand.Execute(null!);
                                  }
                                  else { return; } // Если не подтверждаем редактирования
                              }

                          }
                      }
                      else
                      {
                          MessageBox.Show("Необходимо выбрать прайс из списка");
                          return;
                      }
                  }));
            }
        }

        private PriceBooking CreateNewPriceBooking()
        {
            PriceBooking createdNewPriceBooking = null!;

            if (SelectedSanatorium != null && SelectedAccommodationType != null && SelectedPriceTargetCategory != null && SelectedRoomCategory != null && SelectedTarifCategory != null && PricePeriodDay > 0)
            {
                createdNewPriceBooking = new PriceBooking()
                {
                    SanatoriumID = SelectedSanatorium!.SanatoriumID,
                    PriceEffectiveDate = PriceEffectiveDate,
                    StartDatePeriodPrice = StartDatePeriodPrice,
                    EndDatePeriodPrice = EndDatePeriodPrice,
                    AccommodationTypeID = SelectedAccommodationType!.AccommodationTypeID,
                    PriceTargetCategoryID = SelectedPriceTargetCategory!.PriceTargetCategoryID,
                    RoomCategoryID = SelectedRoomCategory!.RoomCategoryID,
                    TarifCategoryID = SelectedTarifCategory!.TarifCategoryID,
                    PricePeriodDay = PricePeriodDay
                };

                return createdNewPriceBooking;
            }
            else
            {
                MessageBox.Show("Необходимо заполнить поля параметров! (выход из CreateNewPriceBooking())");
                return createdNewPriceBooking; // Тут возвращает null
            }

        }

        // Удаление прайса из базы данных
        private RelayCommand? _deletePriceBookingToDBCommand;
        // Удаление прайса из базы данных
        public RelayCommand DeletePriceBookingToDBCommand
        {
            get
            {
                return _deletePriceBookingToDBCommand ??
                  (_deletePriceBookingToDBCommand = new RelayCommand(obj =>
                  {
                      using (ApplicationContext db = new ApplicationContext())
                      {
                          if (SelectedPriceBooking != null)
                          {
                              PriceBooking selectedPriceBooking = SelectedPriceBooking;
                              PriceBooking? foundDeletedPriceBooking = db.PriceBookings.Find(selectedPriceBooking.PriceBookingID);
                              if (foundDeletedPriceBooking != null)
                              {
                                  bool? confirmed = _dialogService.Confirm("Подтверждение удаления", $"Вы действительно хотите удалить прайс c ID «{foundDeletedPriceBooking.PriceBookingID}»?");

                                  if (confirmed == true) // Если подтверждаем удаление
                                  {
                                      db.PriceBookings.Remove(foundDeletedPriceBooking!);
                                      db.SaveChanges();

                                      // TODO: Подумать как еще можно обновлять данные
                                      ExtractDataPriceBookingFromDBCommand.Execute(null!);
                                  }
                                  else { return; } // Если не подтверждаем удаление

                              }

                          }
                          else
                          {
                              MessageBox.Show("Необходимо выбрать прайс из списка");
                              return;
                          }

                      }

                  }));
            }
        }

        // Снять выделение прайса
        private RelayCommand? _deselectPriceBookingCommand;
        // Снять выделение прайса
        public RelayCommand DeselectPriceBookingCommand
        {
            get
            {
                return _deselectPriceBookingCommand ??
                  (_deselectPriceBookingCommand = new RelayCommand(obj =>
                  {

                      SelectedPriceBooking = null!;
                      ClearPropertyPriceBooking();

                  }));
            }
        }

        // Обновление данных о прайсах из базы данных
        private RelayCommand? _updateDataPriceBookingFromDBCommand;
        // Обновление данных о прайсах из базы данных
        public RelayCommand UpdateDataPriceBookingFromDBCommand
        {
            get
            {
                return _updateDataPriceBookingFromDBCommand ??
                  (_updateDataPriceBookingFromDBCommand = new RelayCommand(obj =>
                  {
                      ExtractDataPriceBookingFromDBCommand.Execute(null!);
                  }));
            }
        }

        #endregion КОМАНДЫ\

        // ================================================================================

        #region МЕТОДЫ

        /// <summary>Очистить свойства прайса бронирования</summary>
        private void ClearPropertyPriceBooking()
        {
            PriceBookingID = default;
            SanatoriumID = default;
            SelectedSanatorium = null!;
            SelectedTarifCategory = null!;
            SelectedRoomCategory = null!;
            SelectedAccommodationType = null!;
            SelectedPriceTargetCategory = null!;
            PriceEffectiveDate = DateTime.Now;
            StartDatePeriodPrice = DateTime.Now;
            EndDatePeriodPrice = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1).AddDays(-1);
            PricePeriodDay = default!;
        }

        /// <summary>Загрузка списков из базы данных</summary>
        private void LoadingListsFromDatabase()
        {
            LoadSanatoriumList(); // Загрузка всех санаториев
            LoadRoomCategoryFullList(); // Загрузка всех категорий номеров
            LoadAccommodationTypeFullList();  // Загрузка всех видов размещения
            LoadTarifCategoryFullList(); // Загрузка тарифов
            LoadPriceTargetCategoryFullList(); // Загрузка целевых категорий прайсов
        }

        #endregion МЕТОДЫ

        // ================================================================================

    }
}
