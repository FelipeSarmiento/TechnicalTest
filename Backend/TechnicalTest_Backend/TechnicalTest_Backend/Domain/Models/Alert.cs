namespace TechnicalTest_Backend.Domain.Models;

public class Alert
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
    public double Threshold { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; }
    public int SensorId { get; set; }
    public Sensor Sensor { get; set; } = default!;
}