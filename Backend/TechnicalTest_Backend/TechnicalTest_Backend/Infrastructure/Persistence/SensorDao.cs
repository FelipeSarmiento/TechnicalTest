using Microsoft.EntityFrameworkCore;
using TechnicalTest_Backend.Application.Contracts.Persistence;
using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Domain.Persistence;

public class SensorDao : ISensorDao
{
    
    private readonly AppDbContext _context;
    
    public SensorDao(AppDbContext context)
    {
        _context = context;
    }
    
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
        _context.SaveChanges();
        return sensor;
    }
    
    public Sensor UpdateSensor(Sensor _sensor)
    {
        var sensor = _context.sensors
            .Include(s => s.Config)
            .First(s => s.Id == _sensor.Id);

        sensor.Name = _sensor.Name;
        sensor.CurrentStatus = _sensor.CurrentStatus;
        sensor.UpdatedAt = DateTime.UtcNow;

        sensor.Config.TempMax = _sensor.Config.TempMax;
        sensor.Config.HumidityMax = _sensor.Config.HumidityMax;
        sensor.Config.UpdatedAt = DateTime.UtcNow;

        _context.SaveChangesAsync();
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