using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using AdventureWorks.Enterprise.Api.Controllers;

namespace AdventureWorks.Enterprise.Api.Tests.Controllers
{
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
        public void Get_ReturnsWeatherForecasts()
        {
            // Act
            var result = _controller.Get();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.Count());
            Assert.All(result, forecast =>
            {
                Assert.True(forecast.TemperatureC >= -20 && forecast.TemperatureC <= 55);
                Assert.NotNull(forecast.Summary);
                Assert.True(forecast.Date >= DateOnly.FromDateTime(DateTime.Now) && 
                           forecast.Date <= DateOnly.FromDateTime(DateTime.Now.AddDays(5)));
            });
        }

        [Fact]
        public void Get_ReturnsCorrectTemperatureConversion()
        {
            // Act
            var result = _controller.Get();

            // Assert
            Assert.All(result, forecast =>
            {
                var expectedTemperatureF = 32 + (int)(forecast.TemperatureC / 0.5556);
                Assert.Equal(expectedTemperatureF, forecast.TemperatureF);
            });
        }

        [Fact]
        public void Get_ReturnsDifferentDates()
        {
            // Act
            var result = _controller.Get();

            // Assert
            var dates = result.Select(f => f.Date).ToList();
            Assert.Equal(5, dates.Distinct().Count()); // All dates should be different
        }

        [Fact]
        public void Get_ReturnsValidSummaries()
        {
            // Act
            var result = _controller.Get();

            // Assert
            var validSummaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
            Assert.All(result, forecast =>
            {
                Assert.Contains(forecast.Summary, validSummaries);
            });
        }

        [Fact]
        public void Get_CallsLoggerInformation()
        {
            // Act
            var result = _controller.Get();

            // Assert
            _mockLogger.Verify(
                logger => logger.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Getting weather forecast")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }
    }
}