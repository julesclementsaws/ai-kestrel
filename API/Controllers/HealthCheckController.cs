using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace API.Controllers
{
    [ApiController]
    [Route("health-check")]
    public class HealthCheckController : ControllerBase
    {
        private const string ManifestFile = "manifest.txt";
        private const string BuildNumberKey = "BUILDNUMBER";

        private readonly ILogger<HealthCheckController> _logger;

        public HealthCheckController(ILogger<HealthCheckController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public HealthCheck Get()
        {
            if (!System.IO.File.Exists(ManifestFile))
            {
                _logger.LogWarning("{ManifestFile} does not exist", ManifestFile);
                return new HealthCheck { Version = "manifest.txt not found" };
            }

            var props = System.IO.File.ReadLines(ManifestFile)
                .Where(line => line.Contains('='))
                .Select(line => line.Split('=', 2))
                .ToDictionary(parts => parts[0], parts => parts[1].Trim());

            var buildNumber = props.TryGetValue(BuildNumberKey, out var bn) ? bn : "BUILDNUMBER not set";
            var artifactPrefix = props.TryGetValue("artifactPrefix", out var ap) ? ap : string.Empty;
            var version = string.IsNullOrEmpty(artifactPrefix) ? buildNumber : $"{artifactPrefix}.{buildNumber}";

            return new HealthCheck { Version = version };
        }
    }
}
