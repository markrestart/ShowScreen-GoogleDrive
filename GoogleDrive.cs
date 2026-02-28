using Microsoft.Extensions.Logging;
using ShowScreen.Module.SDK;

namespace ShowScreen.GoogleDrive
{
    public class TemplateModule : IModule
    {
        public ModuleMetadata Metadata { get; } = new("show.screen.template", "Template Module", "0.1.0");

        public string Name => Metadata.Id;

        private IModuleHost? _host;
        private ILogger? _logger;

        public void Initialize(IModuleHost host)
        {
            _host = host;
            _logger = host.Logger;
            _logger.LogInformation("GoogleDrive module initialized");
        }

        public Task StartAsync(CancellationToken ct = default)
        {
            _logger?.LogInformation("GoogleDrive module starting");
            // register routes or scheduled tasks via host APIs
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken ct = default)
        {
            _logger?.LogInformation("GoogleDrive module stopping");
            return Task.CompletedTask;
        }

        public Task<string?> InvokeAsync(string method, Dictionary<string, object?> parameters)
        {
            throw new NotImplementedException();
        }

        public Task<string?> InvokeAsync(string method, Dictionary<string, object?> parameters, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
