namespace BookingCalc.DataBase.Interfaces
{
    public interface IDatabaseBackupService
    {
        Task BackupAsync(string sourceDbPath, string backupDbPath);
    }
}
