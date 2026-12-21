using System;
using System.IO;
using System.Text.Json;
using AgavaExcelData.Data;

namespace AgavaExcelData.Model
{
    public class AppSettings
    {

        #region Переменные

        private static readonly NLog.Logger NLogger = NLog.LogManager.GetCurrentClassLogger();

        #endregion

        #region Поля класса

        public ModbusConnection ModbusConnection { get; set; }
        public ExcelConnection ExcelConnection { get; set; }

        #endregion

        /// <summary>
        /// Считавание данных из конфигурационного файла - appsettings.json
        /// </summary>
        /// <returns></returns>
        public static AppSettings Extract()
        {
            string appsettingPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");

            if (!File.Exists(appsettingPath))
            {
                NLogger.Error("Не удалось найти файл конфигурации приложения: appsettings.json");
                Environment.Exit(-1);
            }

            try
            {
                string jsonString = File.ReadAllText("appsettings.json");
                return JsonSerializer.Deserialize<AppSettings>(jsonString);
            }
            catch (JsonException ex)
            {
                NLogger.Error(ex, "Ошибка десериализации JSON в файле: appsettings.json");
                Environment.Exit(-1);
            }
            catch (Exception ex)
            {
                NLogger.Error(ex, "Ошибка при чтении конфигурационного файла: appsettings.json");
                Environment.Exit(-1);
            }

            return null;
        }
    }
}