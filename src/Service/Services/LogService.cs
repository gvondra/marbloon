
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry.Proto.Collector.Logs.V1;

namespace Marbloon.Service.Services
{
    public class LogService : OpenTelemetry.Proto.Collector.Logs.V1.LogsService.LogsServiceBase
    {
        private readonly ILogger<LogService> _logger;
        private readonly IOptions<Settings> _options;

        public LogService(ILogger<LogService> logger, IOptions<Settings> options)
        {
            _logger = logger;
            _options = options;
        }

        public override Task<ExportLogsServiceResponse> Export(ExportLogsServiceRequest request, ServerCallContext context)
        {
            return base.Export(request, context);
        }
    }
}
