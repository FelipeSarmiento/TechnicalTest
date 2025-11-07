namespace TechnicalTest_Backend.Domain.Models;

public class Sensor
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public Config Config { get; set; }
    public ICollection<Alert> Alerts { get; set; }
    public ICollection<ConfigHistory> ConfigsHistory { get; set; }
    public string CurrentStatus { get; set; }
    public DateTime UpdatedAt { get; set; }
}
public class SensorDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ConfigDto Config { get; set; }
    public string CurrentStatus { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class CreateSensorDto
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public double TempMax { get; set; }
    public double HumidityMax { get; set; }
}