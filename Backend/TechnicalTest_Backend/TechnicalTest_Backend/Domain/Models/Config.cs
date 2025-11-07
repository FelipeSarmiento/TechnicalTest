namespace TechnicalTest_Backend.Domain.Models;

public class Config
{
    public int Id { get; set; }
    public double TempMax { get; set; }
    public double HumidityMax { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int SensorId { get; set; }
    public Sensor Sensor { get; set; } = default!;
}

public class ConfigDto
{
    public int Id { get; set; }
    public double TempMax { get; set; }
    public double HumidityMax { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class ConfigHistory
{
    public int Id { get; set; }
    public double TempMax { get; set; }
    public double HumidityMax { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int SensorId { get; set; }  
    public Sensor Sensor { get; set; }
}