using BookingCalc.Commands;
using BookingCalc.DataBase.Services;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using System.IO;


namespace BookingCalc.ViewModels
{
    public class DatabaseServicesViewModel : ViewModelBase
    {
        public DatabaseServicesViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        private readonly IDialogService _dialogService;

        DatabaseBackupService _backupService = new DatabaseBackupService();

        // Бэкап базы данных
        private RelayCommand? _backupDBCommand;
        // Бэкап базы данных
        public RelayCommand BackupDBCommand
        {
            get
            {
                return _backupDBCommand ??
                  (_backupDBCommand = new RelayCommand(obj =>
                  {

                      string appFolder = AppContext.BaseDirectory;
                      string backupFolder = Path.Combine(appFolder, "Backups");
                      Directory.CreateDirectory(backupFolder); // создаст, если нет

                      _backupService.BackupDatabase("databaseBC.db", backupFolder);

                  }));
            }
        }


    }
}
