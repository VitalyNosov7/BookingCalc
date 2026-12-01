
using BookingCalc.Commands;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;

namespace BookingCalc.ViewModels
{
    public class DatabaseServicesViewModel : ViewModelBase
    {
        public DatabaseServicesViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        private readonly IDialogService _dialogService;



        //// Бэкап базы данных
        //private RelayCommand?_backupDBCommand;
        //// Бэкап базы данных
        //public RelayCommand BackupDBCommand
        //{
        //    get
        //    {
        //        return _backupDBCommand ??
        //          (_backupDBCommand = new RelayCommand(obj =>
        //          {
                      
        //                  try
        //                  {
        //                      var path =  _backupService.BackupAsync();
        //                      StatusText = $"Бэкап создан: {path}";
        //                  }
        //                  catch (Exception ex)
        //                  {
        //                      StatusText = $"Ошибка бэкапа: {ex.Message}";
        //                  }
                      
        //          }));
        //    }
        //}


    }
}
