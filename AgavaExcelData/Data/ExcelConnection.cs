namespace AgavaExcelData.Data
{
    /// <summary>
    /// Настройки для данных Excel-таблицы
    /// </summary>
    public class ExcelConnection
    {
        /// <summary>
        /// Имя Excel-файла
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Путь к Excel-файлу
        /// </summary>
        public string FilePath { get; set; }
    }
}