using TechnicalTest_Backend.Application.Contracts.Persistence;
using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Domain.Persistence;

public class SensorDao : ISensorDao
{
    
    private readonly AppDbContext _context;
    
    public Sensor? GetSensorById(int id)
    {
        Sensor? sensor = _context.sensors.Find(id);
        return sensor;
    }
    
    public List<Sensor> GetAllSensors()
    {
        List<Sensor> listSensors = _context.sensors.ToList();
        return listSensors;
    }

    public Sensor CreateSensor(Sensor _sensor)
    {
        Sensor sensor = _context.sensors.Add(_sensor).Entity;
        return sensor;
    }
    
    public Sensor UpdateSensor(Sensor _sensor)
    {
        Sensor sensor = _context.sensors.Update(_sensor).Entity;
        return sensor;
    }

    public void DeleteSensor(int id)
    {
        Sensor? sensor = _context.sensors.Find(id);
        if (sensor != null)
        {
            _context.sensors.Remove(sensor);
        }
    }
    
}