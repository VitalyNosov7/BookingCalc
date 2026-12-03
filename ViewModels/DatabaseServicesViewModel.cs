using BookingCalc.Commands;
using BookingCalc.DataBase.Services;
using BookingCalc.Models;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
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


        /// <summary>Путь к выбранной папке</summary>
       // private String _selectedPath = @"C:\\Users\\User\\Projects\\BookingCalc\\bin\\Debug\\net10.0-windows\\Backups";
        private String _selectedPath = Path.Combine(AppContext.BaseDirectory, "Backups");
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


        // Выбор папки с бэкапом
        private RelayCommand? _selectFolderCommand;
        // Выбор папки с бэкапом
        public RelayCommand SelectFolderCommand
        {
            get
            {
                return _selectFolderCommand ??
                  (_selectFolderCommand = new RelayCommand(obj =>
                  {

                      SelectFolder();

                  }));
            }
        }

        // Загрузка файлов из выбранного каталога
        private RelayCommand? _refreshFilesCommand;
        // Загрузка файлов из выбранного каталога
        public RelayCommand RefreshFilesCommand
        {
            get
            {
                return _refreshFilesCommand ??
                  (_refreshFilesCommand = new RelayCommand(obj =>
                  {

                      LoadFiles();

                  }));
            }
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

                      String appFolder = AppContext.BaseDirectory;
                      String backupFolder = Path.Combine(appFolder, "Backups");
                      Directory.CreateDirectory(backupFolder); // создаст, если нет

                      _backupService.BackupDatabase("databaseBC.db", backupFolder);

                      LoadFiles();

                  }));
            }
        }

        private void SelectFolder()
        {
             var dialog = new Microsoft.Win32.OpenFolderDialog
             {
                 Title = "Выберите папку для отображения файлов",
                 InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                 Multiselect = false
                 //Description = "Выберите папку для отображения файлов",
                 //RootFolder = Environment.SpecialFolder.Desktop,
                 //ShowNewFolderButton = false
             };

            // OWNER — это окно (Window), передайте его из View или получите так:
            if (dialog.ShowDialog(Application.Current?.MainWindow) == true)
            {
                SelectedPath = dialog.FolderName;
                LoadFiles();
            }

            //if (dialog.ShowDialog() == DialogResult.OK)
            //{
            //    SelectedPath = dialog.SelectedPath;
            //    LoadFiles();
            //}
        }

        private void LoadFiles()
        {
            if (string.IsNullOrWhiteSpace(SelectedPath) || !Directory.Exists(SelectedPath))
            {
                Files = new ObservableCollection<FileItem>();
                return;
            }

            var items = Directory.GetFiles(SelectedPath)
                .Select(path => new FileInfo(path))
                .Select(fi => new FileItem
                {
                    FileName = fi.Name,
                    FileSizeBytes = fi.Length,
                    FileLastWriteTime = fi.LastWriteTime
                })
                .OrderBy(fi => fi.FileName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            Files = new ObservableCollection<FileItem>(items);
        }




}
}
