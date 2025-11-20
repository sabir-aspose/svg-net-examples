using System;
using Aspose.Svg;
using Aspose.Svg.Diagnostics;

class Program
{
    static void Main()
    {
        // Assume we have a diagnostics builder from the Aspose.SVG API.
        // For illustration we treat it as an IDiagnosticsBuilder variable.
        IDiagnosticsBuilder diagnostics = GetDiagnosticsBuilder();

        // Enable tracing and metrics (methods are chainable).
        diagnostics
            .AddTracing()
            .AddMetrics();

        // Continue with normal SVG processing – e.g., load and render an SVG.
        // The diagnostics infrastructure will now collect traces and metrics.
        Console.WriteLine("Diagnostics have been enabled (tracing + metrics).");
    }

    // Placeholder – replace with the real way to obtain a builder from Aspose.SVG.
    private static IDiagnosticsBuilder GetDiagnosticsBuilder()
    {
        // In real code you might get it from SvgDocument.Options.Diagnostics
        // or another Aspose.SVG entry point. Here we just throw to indicate
        // that the actual implementation is library‑provided.
        throw new NotImplementedException(
            "Replace this stub with the actual Aspose.SVG call that returns IDiagnosticsBuilder.");
    }
}
