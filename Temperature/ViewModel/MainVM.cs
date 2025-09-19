using System.ComponentModel;
using System.Windows;
using Temperature.Services.Interface;

namespace Temperature.ViewModel
{
    public class MainVM : INotifyPropertyChanged
    {

        private readonly ISerialPortService _connectionService;
        private readonly ICRCService _crcService;
        public MainVM(ISerialPortService serialPort, ICRCService crcService)
        {
            _connectionService = serialPort;
            _crcService = crcService;
            _connectionService.DataReceived += OnDataReceived;
            _connectionService.Open();
            string request = "010300120002";
            string crc = _crcService.CalculateCRC(request);
            _connectionService.Write(request + crc);
        }
        #region Command

        #endregion
        private string _lastData;
        public string LastData
        {
            get => _lastData;
            set
            {
                _lastData = value;
                OnPropertyChanged();
            }
        }
        private void OnDataReceived(string data)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                LastData = data;
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
