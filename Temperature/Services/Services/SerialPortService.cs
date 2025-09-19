using System.IO.Ports;
using Temperature.Services.Interface;

namespace Temperature.Services.Services
{
    public class SerialPortService : ISerialPortService
    {
        private readonly SerialPort _serialPort;
        public event Action<string> DataReceived;
        public SerialPortService()
        {
            _serialPort = new SerialPort("COM3", 9600) // có thể lấy từ config sau
            {
                ReadTimeout = 500,
                WriteTimeout = 500
            };
            _serialPort.DataReceived += OnDataReceived;
        }
        public bool IsOpen => _serialPort.IsOpen;


        public void Close()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }

        public void Open()
        {
            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();
                Console.WriteLine("thành công");
            }
        }



        public string ReadLine()
        {
            return _serialPort.ReadLine();
        }

        public void Write(string data)
        {
            _serialPort.Write(data);
        }
        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = _serialPort.ReadLine();
                DataReceived?.Invoke(data); // bắn event ra ngoài cho VM
            }
            catch (TimeoutException) { }
        }
    }
}
