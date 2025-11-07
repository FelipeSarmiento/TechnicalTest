using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest_Backend.Application.Contracts.Services;
using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Controllers;

[Authorize]
[Route("/sensor")]
public class SensorController : ControllerBase
{
    private readonly ISensorService _sensorService;

    public SensorController(ISensorService _sensorService)
    {
        this._sensorService = _sensorService;   
    }
    
    [HttpGet("GetSensor")]
    public ActionResult<IEnumerable<SensorDto>> GetSensor()
    {
        SensorDto sensor = new SensorDto
        {
            Id = 1,
            Name = "Sensor 1",
            Config = new ConfigDto
            {
                Id = 1,
                HumidityMax = 20,
                TempMax = 20,
                UpdatedAt = DateTime.Now
            }
        };
        List<SensorDto> listSensor = new List<SensorDto>();
        listSensor.Add(sensor);

        return Ok(listSensor);
    }

    [HttpGet("GetSensorById/{id:int}")]
    public IActionResult GetSensorById(int id)
    {
        return Ok();
    }
    
    [HttpPost("CreateSensor")]
    public IActionResult CreateSensor([FromBody] CreateSensorDto sensor)
    {
        Sensor sensorEntity = new Sensor
        {
            Name = sensor.Name,
            Config = new Config
            {
                HumidityMax = sensor.HumidityMax,
                TempMax = sensor.TempMax,
                UpdatedAt = DateTime.Now
            },
            CurrentStatus = "OK",
            UpdatedAt = DateTime.Now
        };
        var result = _sensorService.CreateSensor(sensorEntity);
        return Ok();
    }
    
    [HttpPost("UpdateSensor")]
    public IActionResult UpdateSensor([FromBody] SensorDto sensor)
    {
        Sensor sensorEntity = new Sensor
        {
            Id = sensor.Id,
            Name = sensor.Name,
            Config = new Config
            {
                HumidityMax = sensor.Config.HumidityMax,
                TempMax = sensor.Config.TempMax,
                UpdatedAt = DateTime.Now
            },
            CurrentStatus = "OK",
            UpdatedAt = DateTime.Now
        };
        var result = _sensorService.UpdateSensor(sensorEntity);
        return Ok(sensor);
    }
    
    [HttpGet("Config/{id:int}")]
    public IActionResult GetConfig(int id)
    {
        return Ok();
    }

    [HttpPost("Config")]
    public IActionResult SetConfig([FromBody] Config config)
    {
        return Ok();
    }
}