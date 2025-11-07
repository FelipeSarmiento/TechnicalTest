using TechnicalTest_Backend.Application.Contracts.Persistence;
using TechnicalTest_Backend.Application.Contracts.Services;
using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Application;

public class SensorService : ISensorService
{
    private readonly ISensorDao _sensorDao;

    public SensorService(ISensorDao _sensorDao)
    {
        this._sensorDao = _sensorDao;
    }
    
    public Sensor CreateSensor(Sensor sensor)
    {
        return _sensorDao.CreateSensor(sensor);
    }

    public Sensor UpdateSensor(Sensor sensor)
    {
        return _sensorDao.UpdateSensor(sensor);
    }
}