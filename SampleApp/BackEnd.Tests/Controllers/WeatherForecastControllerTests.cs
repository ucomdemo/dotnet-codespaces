using BackEnd.Controllers;
using BackEnd.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BackEnd.Tests.Controllers;

/// <summary>
/// Unit tests for the WeatherForecastController class.
/// Tests weather forecast generation and API responses.
/// </summary>
public class WeatherForecastControllerTests
{
    private readonly Mock<ILogger<WeatherForecastController>> _mockLogger;
    private readonly WeatherForecastController _controller;

    public WeatherForecastControllerTests()
    {
        _mockLogger = new Mock<ILogger<WeatherForecastController>>();
        _controller = new WeatherForecastController(_mockLogger.Object);
    }

    [Fact]
    public void GetWeatherForecast_ShouldReturnOkWithFiveDayForecast()
    {
        // Act
        var result = _controller.GetWeatherForecast();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(okResult.Value);
        Assert.Equal(5, forecasts.Count());
    }

    [Fact]
    public void GetWeatherForecast_ShouldHaveValidTemperatureRange()
    {
        // Act
        var result = _controller.GetWeatherForecast();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(okResult.Value);

        foreach (var forecast in forecasts)
        {
            Assert.InRange(forecast.TemperatureC, -20, 55);
        }
    }

    [Fact]
    public void GetWeatherForecast_ShouldHaveValidSummary()
    {
        // Arrange
        var validSummaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        // Act
        var result = _controller.GetWeatherForecast();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(okResult.Value);

        foreach (var forecast in forecasts)
        {
            Assert.Contains(forecast.Summary, validSummaries);
        }
    }

    [Fact]
    public void GetWeatherForecast_WithStartDate_ShouldStartFromSpecifiedDate()
    {
        // Arrange
        var startDate = new DateTime(2025, 1, 1);

        // Act
        var result = _controller.GetWeatherForecast(startDate);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(okResult.Value).ToList();

        // First forecast should be for the day after start date
        Assert.Equal(DateOnly.FromDateTime(startDate.AddDays(1)), forecasts[0].Date);
        Assert.Equal(DateOnly.FromDateTime(startDate.AddDays(5)), forecasts[4].Date);
    }

    [Fact]
    public void GetWeatherForecast_ShouldCalculateFahrenheitCorrectly()
    {
        // Act
        var result = _controller.GetWeatherForecast();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(okResult.Value);

        foreach (var forecast in forecasts)
        {
            int expectedF = 32 + (int)(forecast.TemperatureC / 0.5556);
            Assert.Equal(expectedF, forecast.TemperatureF);
        }
    }

    [Fact]
    public void GetWeatherForecast_ShouldHaveSequentialDates()
    {
        // Act
        var result = _controller.GetWeatherForecast();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var forecasts = Assert.IsAssignableFrom<IEnumerable<WeatherForecast>>(okResult.Value).ToList();

        for (int i = 0; i < forecasts.Count - 1; i++)
        {
            var currentDate = forecasts[i].Date;
            var nextDate = forecasts[i + 1].Date;
            Assert.Equal(1, nextDate.DayNumber - currentDate.DayNumber);
        }
    }
}
