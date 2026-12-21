using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EasyModbus;

namespace AgavaExcelData.Model
{
    public class ModbusWorker : INotifyPropertyChanged
    {

        #region Переменные

        private EventLogger _eventLogger;
        private readonly AppSettings _appSettings;

        private bool _connected;
        private string _address;

        private bool _startDosing, _processDosing;
        private float _weight, _lastWeight;

        ModbusClient _modbusClient = new ModbusClient();
        private bool[] _readCoil = new bool[1];

        private CancellationTokenSource cts;

        public event EventHandler DataUpdated;
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Поля класса

        /// <summary>
        /// Статус подключения к ПЛК Agava
        /// </summary>
        public bool Connected
        {
            get => _connected;
            private set
            {
                _connected = value;
                OnPropertyChanged("Connected");
            }
        }

        /// <summary>
        /// IP-адрес ПЛК
        /// </summary>
        public string Address
        {
            get => _address;
        }

        /// <summary>
        /// Сигнал - Начало дозирования
        /// </summary>
        public bool StartDosing
        {
            get => _startDosing;
            private set
            {
                _startDosing = value;
                OnPropertyChanged("StartDosing");
            }
        }

        /// <summary>
        /// Сигнал - процесс дозирования
        /// </summary>
        public bool ProcessDosing
        {
            get => _processDosing;
            private set
            {
                _processDosing = value;
                OnPropertyChanged("ProcessDosing");
            }
        }

        /// <summary>
        /// Текущий вес
        /// </summary>
        public float Weight
        {
            get => (float)Math.Round(_weight, 1);
            private set
            {
                _weight = value;
                OnPropertyChanged("Weight");
            }
        }

        /// <summary>
        /// Последние значение веса
        /// </summary>
        public float LastWeight
        {
            get => (float)Math.Round(_lastWeight, 1);
            private set
            {
                _lastWeight = value;
                OnPropertyChanged("LastWeight");
            }
        }

        #endregion

        public ModbusWorker(EventLogger eventLogger)
        {
            _eventLogger = eventLogger;
            _appSettings = AppSettings.Extract();
        }

        /// <summary>
        /// Подкючение к ПЛК
        /// </summary>
        public void Connect()
        {
            try
            {
                if (!_modbusClient.Connected)
                {
                    _modbusClient.IPAddress = _appSettings.ModbusConnection.IpAddress;
                    _modbusClient.Port = _appSettings.ModbusConnection.Port;

                    _address = _modbusClient.IPAddress;
                    _modbusClient.ConnectionTimeout = 5000;

                    _eventLogger.Write("Подключение к ПЛК...");
                    _eventLogger.Write("Адрес: " + _modbusClient.IPAddress + " Порт: " + _modbusClient.Port);

                    _modbusClient.Connect();
                    Connected = _modbusClient.Connected;

                    if (_modbusClient.Connected)
                    {
                        _eventLogger.Write("Подключение к ПЛК: Подключенно");

                        cts = new CancellationTokenSource();
                        Task.Run(ReadData, cts.Token);
                    }
                    else
                    {
                        throw new Exception("Подключение не удалось.");
                    }
                }
            }
            catch (Exception ex)
            {
                _eventLogger.Write("Ошибка подключения к ПЛК: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Отключения от ПЛК
        /// </summary>
        public void Disconnect()
        {
            try
            {
                if (_modbusClient.Connected)
                {
                    cts.Cancel();
                    cts?.Dispose();

                    _modbusClient.Disconnect();
                    Connected = _modbusClient.Connected;

                    ResetData();

                    _eventLogger.Write("Подключение к ПЛК: Отключен");
                }
            }
            catch (Exception ex)
            {
                _eventLogger.Write("Ошибка отключения от ПЛК: " + ex.Message, ex);
            }
        }


        /// <summary>
        /// Чтение данных с ПЛК
        /// </summary>
        private void ReadData()
        {
            while (!cts.IsCancellationRequested)
            {
                try
                {
                    // Чтение текущего веса
                    var rawWeight = _modbusClient.ReadHoldingRegisters(0, 2);
                    Weight = ModbusClient.ConvertRegistersToFloat(rawWeight);

                    // Чтение двух bool-регистров
                    _readCoil = _modbusClient.ReadCoils(0, 2);

                    // [0] - Сигнал о старте дозирования, [1] - Сигнал процесс дозирования
                    StartDosing = _readCoil[0];
                    ProcessDosing = _readCoil[1];

                    DataUpdated?.Invoke(this, EventArgs.Empty);
                }
                catch (IOException ex) when (ex.HResult == -2146232800)
                {
                    Disconnect();
                    break;
                }
                catch (Exception ex)
                {
                    _eventLogger.Write("Ошибка чтения данных от ПЛК: " + ex.Message, ex);
                    Disconnect();
                    break;
                }
            }

            cts?.Dispose();
        }

        /// <summary>
        /// Сброс данных при отключении
        /// </summary>
        private void ResetData()
        {
            StartDosing = false;
            ProcessDosing = false;
            LastWeight = Weight;
            Weight = 0.0f;

            DataUpdated?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}