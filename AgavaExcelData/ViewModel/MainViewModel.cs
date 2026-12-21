using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AgavaExcelData.Model;

namespace AgavaExcelData.ViewModel
{

    internal class MainViewModel : INotifyPropertyChanged
    {

        #region Переменные

        private EventLogger _eventLogger;
        private ModbusWorker _modbusWorker;
        private ExcelWorker _excelWorker;

        private bool _isDosing = false;
        private bool _oldStartDosing = false;
        private bool _oldProcessDosing = false;

        private ICommand _connectPLC, _disconnectPLC;
        private ICommand _updateDataTable, _updateDataTableSortByDate;

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Поля класса

        public EventLogger EventLogger
        {
            get => _eventLogger;
        }

        public ModbusWorker ModbusWorker
        {
            get => _modbusWorker;
        }

        public ExcelWorker ExcelWorker
        {
            get => _excelWorker;
            set
            {
                _excelWorker = value;
                OnPropertyChanged("ExcelWorker");
            }
        }

        #endregion

        #region Команды

        /// <summary>
        /// Действие кнопки - Подклчиться к ПЛК
        /// </summary>
        public ICommand ConnectPLC
        {
            get
            {
                if (_connectPLC == null)
                {
                    _connectPLC = new DelegateCommand(o => _modbusWorker.Connect(), (o) => !_modbusWorker.Connected);
                }
                return _connectPLC;
            }
        }

        /// <summary>
        /// Действие кнопки - Отключиться от ПЛК
        /// </summary>
        public ICommand DisconnectPLC
        {
            get
            {
                if (_disconnectPLC == null)
                {
                    _disconnectPLC = new DelegateCommand(o => _modbusWorker.Disconnect(), (o) => !_modbusWorker.ProcessDosing);
                }
                return _disconnectPLC;
            }
        }

        /// <summary>
        /// Действие кнопки - Обновить таблицу данных
        /// </summary>
        public ICommand UpdateDataTable
        {
            get
            {
                if (_updateDataTable == null)
                {
                    _updateDataTable = new DelegateCommand(o => _excelWorker.UpdateDataTable());
                }
                return _updateDataTable;
            }
        }

        /// <summary>
        /// Действие кнопки - Обновить таблицу с сортировкой
        /// </summary>
        public ICommand UpdateDataTableSortByDate
        {
            get
            {
                if (_updateDataTableSortByDate == null)
                {
                    _updateDataTableSortByDate = new DelegateCommand(o => _excelWorker.UpdateDataTableSortByDate());
                }
                return _updateDataTableSortByDate;
            }
        }

        #endregion

        public MainViewModel() 
        {
            _eventLogger = new EventLogger();
            _eventLogger.Write("Инициализация...");

            _modbusWorker = new ModbusWorker(_eventLogger);
            _modbusWorker.DataUpdated += OnModbusDataUpdated;
            _modbusWorker.Connect();

            _excelWorker = new ExcelWorker(_eventLogger);
            _excelWorker.UpdateDataTable();

            _eventLogger.Write("Инициализация завершена.");
        }

        #region Методы

        /// <summary>
        /// Событие для формирования записей в Exel-таблицу
        /// </summary>
        private void OnModbusDataUpdated(object sender, EventArgs e)
        {
            if (_modbusWorker.Connected)
            {
                // Добавить запись - Старт дозирования [по фроту] -> [StartDosing]
                if (_modbusWorker.StartDosing && !_oldStartDosing)
                {
                    _isDosing = true;
                    _excelWorker.AddStartingDose();
                }

                // Добавить запись - Дозирование завершено [по обратному фронту] -> [ProcessDosing]
                if (!_modbusWorker.ProcessDosing && _oldProcessDosing && _isDosing)
                {
                    _isDosing = false;
                    _excelWorker.AddFinishDose(_modbusWorker.Weight);
                }
            }
            else
            {
                // Если был разрыв соединения и процесс дозирования - записать последнее значение веса -> [LastWeight]
                if (!_modbusWorker.ProcessDosing && _oldProcessDosing && _isDosing)
                {
                    _isDosing = false;
                    _excelWorker.AddFinishDose(_modbusWorker.LastWeight);
                }
            }

            _oldStartDosing = _modbusWorker.StartDosing;
            _oldProcessDosing = _modbusWorker.ProcessDosing;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

    }
}
