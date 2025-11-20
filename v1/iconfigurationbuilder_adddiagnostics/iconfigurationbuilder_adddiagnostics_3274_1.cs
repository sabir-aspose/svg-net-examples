using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Builder;        // Contains IDiagnosticsBuilder

class Program
{
    static void Main()
    {
        // Create a Configuration object and enable diagnostics
        Configuration cfg = Configuration.Create(builder =>
        {
            // Enable diagnostics – the delegate can be used to set options
            // (here we just enable the default diagnostics without extra settings)
            builder.AddDiagnostics(diag =>
            {
                // Example of possible settings (methods are part of IDiagnosticsBuilder
                // in the real library – they are omitted here because the API surface
                // is not listed in the provided context).
                // diag.EnableLogging();   // <-- would turn on logging, if such method exists
            });
        });

        // Use the configuration when loading an SVG document
        using (var document = new SvgDocument(cfg))
        {
            document.Load("sample.svg");
            // ... render, manipulate, etc.
        }

        // Dispose the configuration when finished
        cfg.Dispose();
    }
}
