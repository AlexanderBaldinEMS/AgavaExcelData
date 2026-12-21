namespace AgavaExcelData.Data
{
    /// <summary>
    /// Настройки для подключения к ПЛК
    /// </summary>
    public class ModbusConnection
    {
        /// <summary>
        /// Адрес контроллера
        /// </summary>
        public string IpAddress { get; set; }

        /// <summary>
        /// Порт контроллера
        /// </summary>
        public int Port { get; set; }
    }
}