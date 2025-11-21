using HelloApi.Infrastructure;
using HelloApi.Domain;
using Microsoft.Extensions.Hosting;
using Xunit;
using Microsoft.Extensions.FileProviders;

namespace HelloApi.Tests;

public class VersionServiceTests
{
    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Testing";
        public string ApplicationName { get; set; } = "HelloApi.Tests";
        public string ContentRootPath { get; set; } = Directory.GetCurrentDirectory();
        public IFileProvider ContentRootFileProvider { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    }

    [Fact]
    public void GetVersion_ShouldReturnEnvironmentFromHost()
    {
        // Arrange
        var fakeEnv = new FakeHostEnvironment
        {
            EnvironmentName = "Testing"
        };

        var service = new VersionService(fakeEnv);

        // Act
        VersionDto dto = service.GetVersion();

        // Assert
        Assert.Equal("Testing", dto.Environment);
        Assert.False(string.IsNullOrWhiteSpace(dto.Version));
    }
}
