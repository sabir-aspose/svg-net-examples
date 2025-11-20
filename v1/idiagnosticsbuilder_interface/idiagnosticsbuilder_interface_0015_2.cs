using System;
using Aspose.Svg.Diagnostics;

// 1. Very simple ILogger implementation
public class SimpleConsoleLogger : ILogger
{
    public void Log(string message) => Console.WriteLine("[Log] " + message);
}

// 2. Example usage
class Program
{
    static void Main()
    {
        // Assume DiagnosticsBuilder is the concrete class that implements IDiagnosticsBuilder
        IDiagnosticsBuilder builder = new DiagnosticsBuilder();

        // 3. Enable logging, metrics and tracing
        builder.AddLogging(new SimpleConsoleLogger())
               .AddMetrics()
               .AddTracing();

        Console.WriteLine("Diagnostics have been configured.");
    }
}
