
using Grpc.Core;
using OpenTelemetry.Proto.Collector.Logs.V1;

namespace Marbloon.Service.Services
{
    public class LogService : OpenTelemetry.Proto.Collector.Logs.V1.LogsService.LogsServiceBase
    {
        public override Task<ExportLogsServiceResponse> Export(ExportLogsServiceRequest request, ServerCallContext context)
        {
            return base.Export(request, context);
        }
    }
}
