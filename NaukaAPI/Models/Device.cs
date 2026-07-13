namespace NaukaAPI.Models
{
    public class Device
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // np. Laptop, Drukarka, Monitor
        public bool IsWorking { get; set; } = true;
    }
}