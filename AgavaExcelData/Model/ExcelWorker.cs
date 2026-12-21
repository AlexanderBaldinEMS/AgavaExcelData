using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using Spire.Xls;
using System.Runtime.CompilerServices;
using AgavaExcelData.Data;

namespace AgavaExcelData.Model
{
    internal class ExcelWorker : INotifyPropertyChanged
    {

        #region Переменные

        private readonly EventLogger _eventLogger;
        private readonly AppSettings _appSettings;

        private string _excelFilePath;

        private DateTime _startSortTime = DateTime.Today;
        private DateTime _endSortTime = DateTime.Today;

        private ObservableCollection<ExcelDataTable> _excelData = new ObservableCollection<ExcelDataTable>();

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Поля класса

        /// <summary>
        /// Начальная дата для сортировки измерений
        /// </summary>
        public DateTime StartSortTime
        {
            get => _startSortTime;
            set
            {
                _startSortTime = value;
                OnPropertyChanged("StartSortTime");
            }
        }

        /// <summary>
        /// Конечная дата для сортировки измерений
        /// </summary>
        public DateTime EndSortTime
        {
            get => _endSortTime;
            set
            {
                _endSortTime = value;
                OnPropertyChanged("EndSortTime");
            }
        }

        /// <summary>
        /// Коллекция данных в Excel-таблице
        /// </summary>
        public ObservableCollection<ExcelDataTable> ExcelData
        {
            get => _excelData;
            private set
            {
                _excelData = value;
                OnPropertyChanged("ExcelData");
            }
        }

        #endregion

        /// <summary>
        /// Класс работы с Excel-файлом
        /// </summary>
        /// <param name="eventLogger"></param>
        public ExcelWorker(EventLogger eventLogger)
        {
            _eventLogger = eventLogger;
            _appSettings = AppSettings.Extract();

            _excelFilePath = _appSettings.ExcelConnection.FilePath + _appSettings.ExcelConnection.FileName;

            _eventLogger.Write("Путь к файлу: " + _appSettings.ExcelConnection.FilePath);
            _eventLogger.Write("Проверка файла: " + _appSettings.ExcelConnection.FileName);

            if (File.Exists(_excelFilePath))
            {
                _eventLogger.Write("Файл существует.");
            }
            else
            {
                _eventLogger.Write("Файл не существует. Создание...");
                CreateExcelFile();
            }
        }

        #region Методы

        /// <summary>
        /// Создать Excel-файл
        /// </summary>
        private void CreateExcelFile()
        {
            try
            {
                using (var workbook = new Workbook())
                {
                    workbook.Worksheets.Clear();

                    using (var sheet = workbook.Worksheets.Add("Измерения веса"))
                    {
                        sheet.Range["A1"].Value = "№";
                        sheet.Range["B1"].Value = "Дата измерения";
                        sheet.Range["C1"].Value = "Старт дозирования";
                        sheet.Range["D1"].Value = "Дозирование завершено";
                        sheet.Range["E1"].Value = "Вес, нетто";

                        // Форматируем заголовки
                        var headerRange = sheet.Range["A1:E1"];
                        headerRange.Style.Font.IsBold = true;

                        workbook.SaveToFile(_excelFilePath, ExcelVersion.Version97to2003);

                        if (File.Exists(_excelFilePath))
                        {
                            _eventLogger.Write("Файл успешно создан.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _eventLogger.Write("Ошибка создания Excel-файла: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Добавить новую строку с датой и временем начала дозирования
        /// </summary>
        public void AddStartingDose()
        {
            try
            {
                _eventLogger.Write("Добавление в таблицу - Cтарт дозирования.");

                using (var workbook = new Workbook())
                {
                    workbook.LoadFromFile(_excelFilePath);

                    using (var sheet = workbook.Worksheets[0])
                    {
                        CellRange locatedRange = sheet.AllocatedRange;

                        sheet.Range["A" + (locatedRange.RowCount + 1)].Value = locatedRange.RowCount.ToString();
                        sheet.Range["B" + (locatedRange.RowCount)].Text = DateTime.Now.ToString("dd/MM/yyyy");
                        sheet.Range["C" + (locatedRange.RowCount)].Text = DateTime.Now.ToString("HH:mm:ss");

                        workbook.SaveToFile(_excelFilePath, ExcelVersion.Version97to2003);
                    }
                }
            }
            catch(Exception ex)
            {
                _eventLogger.Write("Ошибка добавления старта дозирования: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Добавить в последнюю строчку с временем и весом окончания дозирования
        /// </summary>
        public void AddFinishDose(float weight)
        {
            try
            {
                _eventLogger.Write("Добавление в таблицу - Завершения дозирования.");

                using (var workbook = new Workbook())
                {
                    workbook.LoadFromFile(_excelFilePath);

                    using (var sheet = workbook.Worksheets[0])
                    {
                        CellRange locatedRange = sheet.AllocatedRange;

                        sheet.Range["D" + (locatedRange.RowCount)].Text = DateTime.Now.ToString("HH:mm:ss");
                        sheet.Range["E" + (locatedRange.RowCount)].Value = weight.ToString();

                        workbook.SaveToFile(_excelFilePath, ExcelVersion.Version97to2003);
                    }
                }               
            }
            catch(Exception ex)
            {
                _eventLogger.Write("Ошибка добавления завершения дозирования: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Обновить данные в таблице
        /// </summary>
        public void UpdateDataTable()
        {
            try
            {
                _eventLogger.Write("Чтение данных из Excel-таблицы...");
                _excelData.Clear();

                using (var workbook = new Workbook())
                {
                    workbook.LoadFromFile(_excelFilePath);

                    using (var sheet = workbook.Worksheets[0])
                    {
                        CellRange locatedRange = sheet.AllocatedRange;

                        for (int i = 2; i < locatedRange.Rows.Length + 1; i++)
                        {
                            _excelData.Add(new ExcelDataTable
                            {
                                ID = locatedRange[i, 1].Value.ToString(),
                                DateDose = locatedRange[i, 2].Value.ToString(),
                                TimeStartDose = locatedRange[i, 3].Value.ToString(),
                                TimeEndDose = locatedRange[i, 4].Value.ToString(),
                                Weight = locatedRange[i, 5].Value.ToString()
                            });
                        }

                        OnPropertyChanged("ExcelData");
                        _eventLogger.Write("Таблица обновленна.");
                    }
                }

                //_eventLogger.Write($"Память: {GC.GetTotalMemory(false) / 1024 / 1024} MB");
            }
            catch (Exception ex)
            {
                _excelData?.Clear();
                OnPropertyChanged("ExcelData");

                _eventLogger.Write("Ошибка обновления данных: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Сортировка по выбранному диапозону дат
        /// </summary>
        public void UpdateDataTableSortByDate()
        {
            try
            {
                _eventLogger.Write("Чтение данных из Excel-таблицы...");
                _excelData.Clear();

                using (var workbook = new Workbook())
                {
                    workbook.LoadFromFile(_excelFilePath);

                    using (var sheet = workbook.Worksheets[0])
                    {
                        CellRange locatedRange = sheet.AllocatedRange;

                        for (int i = 2; i < locatedRange.Rows.Length + 1; i++)
                        {
                            _excelData.Add(new ExcelDataTable
                            {
                                ID = locatedRange[i, 1].Value.ToString(),
                                DateDose = locatedRange[i, 2].Value.ToString(),
                                TimeStartDose = locatedRange[i, 3].Value.ToString(),
                                TimeEndDose = locatedRange[i, 4].Value.ToString(),
                                Weight = locatedRange[i, 5].Value.ToString()
                            });
                        }

                        _excelData = new ObservableCollection<ExcelDataTable>(_excelData.Where(x => DateTime.Parse(x.DateDose) >= _startSortTime && DateTime.Parse(x.DateDose) <= _endSortTime));
                        OnPropertyChanged("ExcelData");

                        _eventLogger.Write("Таблица обновленна с сортировокой по дате.");
                    }
                }

                //_eventLogger.Write($"Память: {GC.GetTotalMemory(false) / 1024 / 1024} MB");
            }
            catch (Exception ex)
            {
                _excelData?.Clear();
                OnPropertyChanged("ExcelData");

                _eventLogger.Write("Ошибка обновления данных c сортировкой по дате : " + ex.Message, ex);
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

    }
}