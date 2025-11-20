using System;
using Aspose.Svg;
using Aspose.Svg.Diagnostics;   // contains IDiagnosticsBuilder

class Program
{
    static void Main()
    {
        // 1️⃣ Obtain a diagnostics builder (the concrete way depends on your
        //    Aspose.SVG version – here we just show the variable type).
        IDiagnosticsBuilder diagnosticsBuilder = GetDiagnosticsBuilder();

        // 2️⃣ Enable trace collection (and optionally chain other options).
        diagnosticsBuilder
            .AddTracing()          // <-- enables tracing
            .AddMetrics();         // example of further chaining

        // 3️⃣ Use the builder when loading/rendering an SVG.
        //    (Assuming the library accepts the builder via a constructor or method.)
        var svgDocument = new SvgDocument("sample.svg", diagnosticsBuilder);

        // 4️⃣ Perform a simple operation – render to PNG.
        var pngBytes = svgDocument.RenderToPng();

        // 5️⃣ Save the result and show that tracing was enabled.
        System.IO.File.WriteAllBytes("output.png", pngBytes);
        Console.WriteLine("SVG rendered; tracing data has been collected.");
    }

    // Placeholder – replace with the actual way to get a builder in your version.
    private static IDiagnosticsBuilder GetDiagnosticsBuilder()
    {
        // For example, Aspose.SVG might expose a static factory:
        // return SvgDiagnostics.CreateBuilder();
        throw new NotImplementedException("Replace with real builder acquisition.");
    }
}
