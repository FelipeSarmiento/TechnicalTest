using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest_Backend.Domain.Models;

namespace TechnicalTest_Backend.Controllers;

[Authorize]
[Route("/sensor")]
public class SensorController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<SensorDto>> GetSensor()
    {
        SensorDto sensor = new SensorDto
        {
            Id = 1,
            Name = "Sensor 1",
            Config = new Config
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

    [HttpGet("{id:int}")]
    public IActionResult Get(int id)
    {
        return Ok();
    }
    
    [HttpPost]
    public IActionResult Post()
    {
        return Ok();
    }
}