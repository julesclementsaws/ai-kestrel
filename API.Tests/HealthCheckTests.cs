using Xunit;
using API;

namespace API.Tests
{
    public class HealthCheckTests
    {
        [Fact]
        public void HealthCheck_CanSetVersion()
        {
            // Arrange
            var healthCheck = new HealthCheck();

            // Act
            healthCheck.Version = "10.0.139";

            // Assert
            Assert.Equal("10.0.139", healthCheck.Version);
        }

        [Fact]
        public void HealthCheck_DefaultVersionIsNull()
        {
            // Arrange & Act
            var healthCheck = new HealthCheck();

            // Assert
            Assert.Null(healthCheck.Version);
        }
    }
}
