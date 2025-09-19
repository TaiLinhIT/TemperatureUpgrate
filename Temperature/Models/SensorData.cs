namespace Temperature.Models
{
    public class SensorData
    {
        public int logid { get; set; }
        public int devid { get; set; }
        public int codeid { get; set; }
        public float value { get; set; }
        public DateTime day { get; set; }
    }
}
