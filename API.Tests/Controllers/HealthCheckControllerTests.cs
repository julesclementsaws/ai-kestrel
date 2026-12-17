using System.IO;
using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using API.Controllers;

namespace API.Tests.Controllers
{
    public class HealthCheckControllerTests
    {
        private readonly Mock<ILogger<HealthCheckController>> _mockLogger;
        private readonly HealthCheckController _controller;

        public HealthCheckControllerTests()
        {
            _mockLogger = new Mock<ILogger<HealthCheckController>>();
            _controller = new HealthCheckController(_mockLogger.Object);
        }

        [Fact]
        public void Get_ReturnsManifestNotFoundWhenFileAbsent()
        {
            // Ensure manifest.txt does not exist in cwd during this test
            var manifest = "manifest.txt";
            var existed = File.Exists(manifest);
            if (existed) File.Move(manifest, manifest + ".bak");

            try
            {
                // Act
                var result = _controller.Get();

                // Assert
                Assert.NotNull(result);
                Assert.Equal("manifest.txt not found", result.Version);
            }
            finally
            {
                if (existed) File.Move(manifest + ".bak", manifest);
            }
        }

        [Fact]
        public void Get_ReturnsVersionFromManifest()
        {
            // Arrange
            var manifest = "manifest.txt";
            File.WriteAllLines(manifest, new[] { "SOLUTION=kestrel", "BUILDNUMBER=139", "artifactPrefix=10.0", "REVISION=main" });

            try
            {
                // Act
                var result = _controller.Get();

                // Assert
                Assert.NotNull(result);
                Assert.Equal("10.0.139", result.Version);
            }
            finally
            {
                File.Delete(manifest);
            }
        }

        [Fact]
        public void Get_ReturnsFallbackWhenBuildNumberKeyMissing()
        {
            // Arrange
            var manifest = "manifest.txt";
            File.WriteAllLines(manifest, new[] { "SOLUTION=kestrel", "REVISION=main" });

            try
            {
                // Act
                var result = _controller.Get();

                // Assert
                Assert.NotNull(result);
                Assert.Equal("BUILDNUMBER not set", result.Version);
            }
            finally
            {
                File.Delete(manifest);
            }
        }
    }
}
