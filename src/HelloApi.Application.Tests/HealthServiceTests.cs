using HelloApi.Infrastructure;
using Xunit;

namespace HelloApi.Tests;

public class HealthServiceTests
{
    [Fact]
    public void GetHealth_ShouldReturnStatusOk()
    {
        // Arrange
        var service = new HealthService();

        // Act
        var result = service.GetHealth();

        // Assert
        Assert.Equal("OK", result.Status);
        Assert.True(result.CheckedAtUtc <= DateTime.UtcNow);
    }
}