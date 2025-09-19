namespace Temperature.Services.Interface
{
    public interface ISerialPortService
    {
        void Open();
        void Close();
        void Write(string data);
        string ReadLine();
        bool IsOpen { get; }
        event Action<string> DataReceived;

    }
}
