using BookingCalc.Views.Interfaces;
using BookingCalc.Views.Windows;

namespace BookingCalc.Commands
{
    // В этом классе хранятся команды для открытия дополнительных окон в единственном экземпляре.
    public class OpenWindowsCommands
    {
        public OpenWindowsCommands(IWindowManager windowManager)
        {
            _windowManager = windowManager;
        }

        // Взаимодействие с дополнительными окнами
        private readonly IWindowManager _windowManager;

        // Окно для работы с данными PriceBooking из базы данных 
        private RelayCommand? openPriceBookingWindomCommand;
        public RelayCommand OpenPriceBookingWindomCommand
        {
            get
            {
                return openPriceBookingWindomCommand ??
                  (openPriceBookingWindomCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<PriceBookingWindow>();
                  }));
            }
        }

        // Окно для работы с данными Sanatorium из базы данных 
        private RelayCommand? openSanatoriumWindomCommand;
        public RelayCommand OpenSanatoriumWindomCommand
        {
            get
            {
                return openSanatoriumWindomCommand ??
                  (openSanatoriumWindomCommand = new RelayCommand((o) =>
                  {
                      // App.OpenSingleInstancePersonWindow();
                      _windowManager.ShowOrActivate<SanatoriumWindow>();
                  }));
            }
        }

        // Окно для работы с данными RoomCategory из базы данных  
        private RelayCommand? _openRoomCategoryWindowCommand;
        public RelayCommand OpenRoomCategoryWindowCommand
        {
            get
            {
                return _openRoomCategoryWindowCommand ??
                  (_openRoomCategoryWindowCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<RoomCategoryWindow>();
                  }));
            }
        }

        // Окно для работы с данными AccommodationType из базы данных  
        private RelayCommand? _openAccommodationTypeWindowCommand;
        public RelayCommand OpenAccommodationTypeWindowCommand
        {
            get
            {
                return _openAccommodationTypeWindowCommand ??
                  (_openAccommodationTypeWindowCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<AccommodationTypeWindow>();
                  }));
            }
        }

        // Окно для работы с данными TarifCategory из базы данных  
        private RelayCommand? _openTarifCategoryWindowCommand;
        public RelayCommand OpenTarifCategoryWindowCommand
        {
            get
            {
                return _openTarifCategoryWindowCommand ??
                  (_openTarifCategoryWindowCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<TarifCategoryWindow>();
                  }));
            }
        }

        // Окно для работы с данными PriceTargetCategory из базы данных  
        private RelayCommand? _openPriceTargetCategoryWindowCommand;
        public RelayCommand OpenPriceTargetCategoryWindowCommand
        {
            get
            {
                return _openPriceTargetCategoryWindowCommand ??
                  (_openPriceTargetCategoryWindowCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<PriceTargetCategoryWindow>();
                  }));
            }
        }

        // Окно для работы с базой данных  
        private RelayCommand? _openDatabaseServicesWindowCommand;
        public RelayCommand OpenDatabaseServicesWindowCommand
        {
            get
            {
                return _openDatabaseServicesWindowCommand ??
                  (_openDatabaseServicesWindowCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<DatabaseServicesWindow>();
                  }));
            }
        }

        // Окно для работы с данными Product из базы данных  
        private RelayCommand? _openProductWindowCommand;
        public RelayCommand OpenProductWindowCommand
        {
            get
            {
                return _openProductWindowCommand ??
                  (_openProductWindowCommand = new RelayCommand((o) =>
                  {
                      _windowManager.ShowOrActivate<ProductWindow>();
                  }));
            }
        }
    }
}
