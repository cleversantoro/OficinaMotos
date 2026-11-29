using Serilog.Core;
using Serilog.Events;
using System.Diagnostics;

namespace OficinaMotos.API.Observability
{
    public sealed class ActivityEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var activity = Activity.Current;
            if (activity is null) return;

            var traceId = activity.TraceId.ToString();
            var spanId = activity.SpanId.ToString();

            if (!string.IsNullOrEmpty(traceId))
            {
                logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("TraceId", traceId));
            }

            if (!string.IsNullOrEmpty(spanId))
            {
                logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("SpanId", spanId));
            }
        }
    }
}
