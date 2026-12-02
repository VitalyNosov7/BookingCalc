using Microsoft.Data.Sqlite;
using System.IO;

namespace BookingCalc.DataBase.Services
{
    /// <summary>В этом классе находятся методы резерного копирования и восстановления базы данных</summary>
    public class DatabaseBackupService 
    {
        /// <summary>Резервное копирование базы данных</summary>
        /// <param name="sourceDbPath">Путь к рабочей базе данных</param>
        /// <param name="backupFolder">Путь к папке, в которой храняться резервные копии</param>
        public void BackupDatabase(string sourceDbPath, string backupFolder)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string backupPath = Path.Combine(backupFolder, $"databaseBC_backup_{timestamp}.db");

            using var sourceConn = new SqliteConnection($"Data Source={sourceDbPath}");
            using var destConn = new SqliteConnection($"Data Source={backupPath}");

            sourceConn.Open();
            destConn.Open();
            sourceConn.BackupDatabase(destConn);
        }

        /// <summary>Восстановление базы данных из резервной копии файла БД</summary>
        /// <param name="sourceDbPath">Путь к рабочей базе данных</param>
        /// <param name="backupFilePath">Путь к папке, в которой храняться резервные копии</param>
        /// <exception cref="FileNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void RestoreDatabase(string sourceDbPath, string backupFilePath)
        {
            if (!File.Exists(backupFilePath))
                throw new FileNotFoundException("Файл бэкапа не найден.", backupFilePath);

            // 1. Проверка целостности бэкапа ДО восстановления
            using (var checkConn = new SqliteConnection($"Data Source={backupFilePath};Mode=ReadOnly"))
            {
                checkConn.Open();
                using var cmd = checkConn.CreateCommand();
                cmd.CommandText = "PRAGMA integrity_check;";
                var result = cmd.ExecuteScalar()?.ToString();
                if (result != "ok")
                    throw new InvalidOperationException($"Бэкап повреждён: {result}");
            }

            // 2. Страховочная копия текущей БД
            string safetyCopy = sourceDbPath + ".before_restore.bak";
            if (File.Exists(sourceDbPath))
                File.Copy(sourceDbPath, safetyCopy, overwrite: true);

            // 3. Восстановление через BackupDatabase (backup -> live)
            using (var sourceConn = new SqliteConnection($"Data Source={backupFilePath};Mode=ReadOnly"))
            using (var destConn = new SqliteConnection($"Data Source={sourceDbPath}"))
            {
                sourceConn.Open();
                destConn.Open();
                sourceConn.BackupDatabase(destConn); // копируем из бэкапа в рабочую БД
            }
        }
    }
}
