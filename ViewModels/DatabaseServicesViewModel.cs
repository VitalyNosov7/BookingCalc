
using BookingCalc.Commands;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using System.IO;
using System.Windows;

namespace BookingCalc.ViewModels
{
    public class DatabaseServicesViewModel : ViewModelBase
    {
        public DatabaseServicesViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
        }

        private readonly IDialogService _dialogService;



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

                      try
                      {
                          var source = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "databaseBC.db");
                          var backupDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MyApp", "Backups");
                          Directory.CreateDirectory(backupDir);

                          var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                          var backupPath = Path.Combine(backupDir, $"data_{timestamp}.db");

                          MessageBox.Show($"Команда бэкапа БД была запущена.");
                      }
                      catch (Exception ex)
                      {
                         MessageBox.Show($"Ошибка бэкапа: {ex.Message}");
                      }

                  }));
            }
        }


    }
}
