using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Application.Contracts.Services;

public interface ISensorService
{
    /*public Sensor GetSensorById(int id);
    public List<Sensor> GetAllSensors();*/
    public Sensor CreateSensor(Sensor sensor);
    public Sensor UpdateSensor(Sensor sensor);
    /*public void DeleteSensor(int id);*/
}