namespace BookingCalc.Models
{
    /// <summary>В этом классе хранится информация о файле</summary>
    public class FileItem
    {

        /// <summary>Имя файла</summary>
        private String _fileName = String.Empty;
        /// <summary>Имя файла</summary>
        public String FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }

        /// <summary>Размер файла</summary>
        private long _fileSizeBytes = default;
        /// <summary>Размер файла</summary>
        public long FileSizeBytes
        {
            get { return _fileSizeBytes; }
            set { _fileSizeBytes = value; }
        }

        /// <summary>Время последней записи файла</summary>
        private DateTime _fileLastWriteTime = default;
        /// <summary>Время последней записи файла</summary>
        public DateTime FileLastWriteTime
        {
            get { return _fileLastWriteTime; }
            set { _fileLastWriteTime = value; }
        }
    }
}
