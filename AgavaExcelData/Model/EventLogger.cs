using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace AgavaExcelData.Model
{
    public class EventLogger : INotifyPropertyChanged
    {
        #region Переменные

        private static readonly NLog.Logger NLogger = NLog.LogManager.GetCurrentClassLogger();

        private string _text;
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Поля класса

        public string Text
        {
            get => _text;
            private set
            {
                _text = value;
                OnPropertyChanged("Text");
            }
        }

        #endregion

        /// <summary>
        /// Логирование событий
        /// </summary>
        public EventLogger()
        {
            // Проверка существования папки для логирования
            if (!File.Exists(Directory.GetCurrentDirectory() + "\\logs"))
                Directory.CreateDirectory(Directory.GetCurrentDirectory() + "\\logs");

            _text = "";
        }

        #region Методы

        /// <summary>
        /// Добавить запись
        /// </summary>
        /// <param name="text">Сообщение</param>
        public void Write(string text)
        {
            string currentTime = DateTime.Now.ToString("dd/MM/yyy HH:mm:ss:fff");
            Text += $"[{currentTime}] \t {text} \r\n";
        }

        /// <summary>
        /// Добавить запись с логированием ошибки
        /// </summary>
        /// <param name="text">Сообщение</param>
        /// <param name="exception">Ошибка</param>
        public void Write(string text, Exception exception)
        {
            NLogger.Error(exception, text);

            string currentTime = DateTime.Now.ToString("dd/MM/yyy HH:mm:ss:fff");
            Text += $"[{currentTime}] \t {text} \r\n";
        }

        /// <summary>
        /// Добавить запись ошибки в .log-файл
        /// </summary>
        /// <param name="text">Описание ошибки</param>
        /// <param name="exception">Ошибка</param>
        public void WriteException(string text, Exception exception)
        {
            NLogger.Error(exception, text);
        }

        /// <summary>
        /// Очистить содержимое
        /// </summary>
        public void Clear()
        {
            Text = string.Empty;
            OnPropertyChanged("Text");
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}