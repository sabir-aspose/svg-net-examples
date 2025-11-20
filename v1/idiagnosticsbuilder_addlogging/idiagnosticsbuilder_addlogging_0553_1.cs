using System;
using Aspose.Svg.Diagnostics;          // IDiagnosticsBuilder, ILogger
// using Aspose.Svg;                    // (if you need SvgDocument, etc.)

// 1️⃣  Simple ILogger implementation that writes to the console
class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[Aspose.SVG] {message}");
    }
}

class Program
{
    static void Main()
    {
        // 2️⃣  Obtain a diagnostics builder from the library.
        //     The exact way to get it depends on the API you are using
        //     (e.g., SvgDocument.CreateDiagnosticsBuilder()).
        //     Here we assume a concrete builder type exists.
        IDiagnosticsBuilder diagnostics = new DiagnosticsBuilder()
            .AddLogging(new ConsoleLogger())   // enable logging
            .AddMetrics()                      // optional: enable metrics
            .AddTracing();                     // optional: enable tracing

        // 3️⃣  Use the diagnostics object with your SVG processing code.
        //     For demonstration we just write a confirmation line.
        Console.WriteLine("Aspose.SVG diagnostics logging is now active.");
    }
}
