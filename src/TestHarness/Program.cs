using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Marbloon.TestHarness
{
    public static class Program
    {
        public static Task<int> Main(string[] args)
        {
            using (ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddOpenTelemetry(logging =>
                {
                    logging.AddConsoleExporter();
                    logging.AddOtlpExporter(otlpConfig =>
                    {
                        otlpConfig.Endpoint = new Uri(@"https://localhost:5115");
                    });
                });
            }))
            {
                ILogger logger = loggerFactory.CreateLogger("Program");
                logger.LogInformation("Test logging");

                TestMetrics(logger);
                TestTraces(logger);
            }

            return Task.FromResult(0);
        }

        private static void TestTraces(ILogger logger)
        {
            logger.LogInformation("Running TestTraces");
            ActivitySource testActivitySource = new ActivitySource("Marbloon.TestHarness");

            using (TracerProvider traceProvider = Sdk.CreateTracerProviderBuilder()
                .AddSource("Marbloon.TestHarness")
                .AddConsoleExporter()
                .Build())
            {
                using (Activity activity = testActivitySource.StartActivity("TestActivity"))
                {
                    activity.SetStatus(ActivityStatusCode.Ok, "complete");
                }
            }
        }

        private static void TestMetrics(ILogger logger)
        {
            logger.LogInformation("Running TestMetrics");
            Meter testMeter = new Meter("Marbloon.TestHarness", "1.0");
            Counter<int> testCounter = testMeter.CreateCounter<int>("TestCounter");

            using (MeterProvider meterProvider = Sdk.CreateMeterProviderBuilder()
                .AddMeter("Marbloon.TestHarness")
                .AddConsoleExporter()
                .Build())
            {
                testCounter.Add(
                    1,
                    new KeyValuePair<string, object>("Name", "TestName"),
                    new KeyValuePair<string, object>("Color", "Brown"));
                testCounter.Add(
                    3,
                    new KeyValuePair<string, object>("Name", "TestName"),
                    new KeyValuePair<string, object>("Color", "Brown"));
                testCounter.Add(
                    5,
                    new KeyValuePair<string, object>("Name", "TestName"),
                    new KeyValuePair<string, object>("Color", "Brown"));
                testCounter.Add(
                    1,
                    new KeyValuePair<string, object>("Name", "TestName"),
                    new KeyValuePair<string, object>("Color", "Brown"));
            }
        }
    }
}
