namespace AgavaExcelData.Data
{
    /// <summary>
    /// Представление данных в Excel-таблице
    /// </summary>
    public class ExcelDataTable
    {
        /// <summary>
        /// Номер измерения
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// Дата дозирования
        /// </summary>
        public string DateDose { get; set; }

        /// <summary>
        /// Старт дозирования
        /// </summary>
        public string TimeStartDose {  get; set; }

        /// <summary>
        /// Завершение дозирования
        /// </summary>
        public string TimeEndDose { get; set; }

        /// <summary>
        /// Вес, нетто
        /// </summary>
        public string Weight { get; set; }
    }
}