using Microsoft.AspNetCore.Mvc;
using PracticeCleanApi.Application.Interfaces;

namespace PracticeCleanApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var data = _weatherService.GetAll();
        return Ok(data);
    }
}
