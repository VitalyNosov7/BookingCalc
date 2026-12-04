using BookingCalc.Commands;
using BookingCalc.DataBase.Services;
using BookingCalc.Models;
using BookingCalc.ViewModels.Base;
using BookingCalc.Views.Interfaces;
using Microsoft.Data.Sqlite;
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
            GetListFilesFromFolder();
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
        private ObservableCollection<FileItem> _filesCollection = new ObservableCollection<FileItem>();
        /// <summary>Коллекция информации о файлах (в выбранной папке)</summary>
        public ObservableCollection<FileItem> FilesCollection
        {
            get => _filesCollection;          
            set => Set(ref _filesCollection, value);
        }

        /// <summary>Выбранный Файл бэкапа</summary>
        private FileItem _selectedFileBackupDataBase = null!;
        /// <summary>Выбранный Файл бэкапа</summary>
        public FileItem SelectedFileBackupDataBase
        {
            get { return _selectedFileBackupDataBase; }            
            set => Set(ref _selectedFileBackupDataBase, value);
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
                      GetListFilesFromFolder();
                  }));
            }
        }

        DatabaseBackupService backupService = new DatabaseBackupService();

        // Бэкап базы данных
        private RelayCommand? _backupDataBaseCommand;
        // Бэкап базы данных
        public RelayCommand BackupDataBaseCommand
        {
            get
            {
                return _backupDataBaseCommand ??
                  (_backupDataBaseCommand = new RelayCommand(obj =>
                  {

                      String appFolder = AppContext.BaseDirectory;
                      String backupFolder = Path.Combine(appFolder, "Backups");
                      Directory.CreateDirectory(backupFolder); // создаст, если нет

                      backupService.BackupDatabase("databaseBC.db", backupFolder);

                      GetListFilesFromFolder();

                  }));
            }
        }

        // Восстановление базы данных из бэкапа
        private RelayCommand? _restoreDataBaseCommand;
        // Восстановление базы данных из бэкапа
        public RelayCommand RestoreDataBaseCommand
        {
            get
            {
                return _restoreDataBaseCommand ??
                  (_restoreDataBaseCommand = new RelayCommand(async obj =>
                  {
                      if (SelectedFileBackupDataBase != null)
                      {
                          await RestoreFromBackupAsync($@"{SelectedPath}\{SelectedFileBackupDataBase.FileName}");
                         // MessageBox.Show($@"Выбран файл:{SelectedPath}\{SelectedFileBackupDataBase.FileName}");
                      }
                      else 
                      {
                          MessageBox.Show("Необходимо выбрать файл базы данных для восстановления");
                      }                      
                  }));
            }
        }

        // Метод запускает восстановление базы данных из файла
        public async Task RestoreFromBackupAsync(String backupFilePath)
        {
            var result = MessageBox.Show(
                "Текущая база данных будет заменена данными из бэкапа.\n" +
                "Текущее состояние будет сохранено как .before_restore.bak.\n\nПродолжить?",
                "Восстановление БД",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            // Закрыть соединения — важно!
            SqliteConnection.ClearAllPools();
            await Task.Delay(200); // дать ОС освободить файловые хэндлы

            String dbPath = Path.Combine(AppContext.BaseDirectory, "databaseBC.db");

            try
            {
                backupService.RestoreDatabase(dbPath, backupFilePath);
                MessageBox.Show("База данных успешно восстановлена. Приложение будет перезапущено.",
                    "Готово", MessageBoxButton.OK, MessageBoxImage.Information);

                // Перезапуск приложения — самый чистый способ гарантировать,
                // что все DbContext пересоздадутся поверх восстановленной БД
                System.Diagnostics.Process.Start(
                    Environment.ProcessPath!);
                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка восстановления: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SelectFolder()
        {
             var dialog = new Microsoft.Win32.OpenFolderDialog
             {
                 Title = "Выберите папку для отображения файлов",
                 InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                 Multiselect = false
             };

            // OWNER — это окно (Window), передайте его из View или получите так:
            if (dialog.ShowDialog(Application.Current?.MainWindow) == true)
            {
                SelectedPath = dialog.FolderName;
                GetListFilesFromFolder();
            }
        }

        /// <summary>Получение списка файлов из каталога</summary>
        private void GetListFilesFromFolder()
        {
            if (string.IsNullOrWhiteSpace(SelectedPath) || !Directory.Exists(SelectedPath))
            {
                FilesCollection = new ObservableCollection<FileItem>();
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

            FilesCollection = new ObservableCollection<FileItem>(items);
        }




}
}
