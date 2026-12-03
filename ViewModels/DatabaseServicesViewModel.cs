using BookingCalc.Commands;
using BookingCalc.DataBase.Services;
using BookingCalc.Models;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using System.Collections.ObjectModel;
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


        /// <summary>Путь к выбранной папке</summary>
        private String _selectedPath = String.Empty;
        /// <summary>Путь к выбранной папке</summary>
        public String SelectedPath
        {
            get => _selectedPath;            
            set => Set(ref _selectedPath, value);
        }

        /// <summary>Коллекция информации о файлах (в выбранной папке)</summary>
        private ObservableCollection<FileItem> _files = new ObservableCollection<FileItem>();
        /// <summary>Коллекция информации о файлах (в выбранной папке)</summary>
        public ObservableCollection<FileItem> Files
        {
            get => _files;          
            set => Set(ref _files, value);
        }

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
