using System;
using Aspose.Svg;                     // Namespace that contains IConfigurationBuilder
using Aspose.Svg.Diagnostics;        // IDiagnosticsBuilder lives here (assumed)

class Program
{
    static void Main()
    {
        // 1. Obtain a builder – most Aspose.SVG APIs expose a static method
        //    that returns an IConfigurationBuilder.  Here we use a fictitious
        //    Configuration.CreateBuilder() just to illustrate the pattern.
        IConfigurationBuilder builder = Configuration.CreateBuilder();

        // 2. Enable diagnostics and configure them.
        builder.AddDiagnostics(diag =>
        {
            // The real IDiagnosticsBuilder has methods such as
            // EnableMemoryTracking(), SetLogLevel(), etc.
            // (Only the delegate signature is guaranteed by the docs.)
            // Example placeholder:
            // diag.EnableMemoryTracking(true);
            // diag.SetLogLevel(LogLevel.Verbose);
        });

        // 3. (Optional) chain more configuration calls here …
        //    e.g., builder.AddExtension(myExtension);

        // 4. Build the configuration object (the Build method is part of the
        //    typical builder pattern even though it isn’t listed in the excerpt).
        Configuration config = builder.Build();

        // 5. Use the configuration when loading an SVG document.
        using var document = new Document("sample.svg", config);
        // … render, manipulate, etc.
        Console.WriteLine("SVG loaded with diagnostics enabled.");
    }
}
