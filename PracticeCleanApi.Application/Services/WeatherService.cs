using PracticeCleanApi.Application.DTOs;
using PracticeCleanApi.Application.Interfaces;

namespace PracticeCleanApi.Application.Services;

public class WeatherService : IWeatherService
{
    public IEnumerable<WeatherDto> GetAll()
    {
        return new List<WeatherDto>
        {
            new WeatherDto { City = "Mumbai", Temperature = 32 },
            new WeatherDto { City = "Delhi", Temperature = 28 }
        };
    }
}