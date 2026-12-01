using BookingCalc.DataBase.Interfaces;
using Microsoft.Data.Sqlite;
using System.IO;

namespace BookingCalc.DataBase.Services
{
    public class DatabaseBackupService : IDatabaseBackupService
    {
        public Task BackupAsync(String sourceDbPath, String backupDbPath) => Task.Run(() => BackupDatabase(sourceDbPath, backupDbPath));

        private static void BackupDatabase(String sourcePath, String backupPath)
        {
            if (File.Exists(backupPath)) File.Delete(backupPath);
            using var source = new SqliteConnection($"Data Source={sourcePath};Mode=ReadOnly");
            using var target = new SqliteConnection($"Data Source={backupPath};Mode=ReadWrite");
            source.Open();
            target.Open();
            source.BackupDatabase(target);
        }
    }
}
