using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;

namespace API.Tests.Integration
{
    public class StartupIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public StartupIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetHealthCheck_ReturnsSuccessStatusCode()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/health-check");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetHealthCheck_ReturnsJsonContent()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/health-check");

            // Assert
            Assert.NotNull(response.Content.Headers.ContentType);
            Assert.Contains("application/json", response.Content.Headers.ContentType.ToString());
        }

        [Fact]
        public async Task GetHealthCheck_ReturnsVersion()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/health-check");
            var content = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.NotNull(content);
            Assert.Contains("version", content, System.StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Application_StartsSuccessfully()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/health-check");

            // Assert
            Assert.True(response.IsSuccessStatusCode);
        }
    }
}
