using PracticeCleanApi.Application.DTOs;

namespace PracticeCleanApi.Application.Interfaces;

public interface IWeatherService
{
    IEnumerable<WeatherDto> GetAll();
}