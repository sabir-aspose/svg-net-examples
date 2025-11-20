using System;
using Aspose.Svg;
using Aspose.Svg.Diagnostics;

class Program
{
    static void Main()
    {
        // 1. Obtain a configuration builder from the library.
        //    (The concrete type depends on the version you use – e.g. SvgConfigurationBuilder.)
        IConfigurationBuilder cfgBuilder = /* get a builder instance */;

        // 2. Enable diagnostics and turn on metrics collection.
        cfgBuilder.AddDiagnostics(diag => diag
                                            .AddMetrics()      // enable metrics
                                            .AddLogging(ConsoleLogger.Instance)); // optional logging

        // 3. Build the configuration (the method name may differ, e.g. Build()).
        var configuration = cfgBuilder.Build();

        // 4. Use the configuration to load an SVG document.
        var document = new SvgDocument(configuration);
        document.Load("sample.svg");

        // 5. Render or process the document as usual.
        document.Save("output.png");

        Console.WriteLine("Metrics collection is enabled – check the diagnostics output.");
    }
}
