using System;
using System.IO;
using Aspose.Svg;          // core namespace
using Aspose.Svg.IO;      // FileCreateStreamProvider lives here

class Program
{
    static void Main()
    {
        // Create a provider that will write files into a temporary folder
        var provider = new FileCreateStreamProvider(
            directory: Path.GetTempPath(),   // where the files will be created
            name: "output.svg");             // base name for the created file

        // Obtain a stream from the provider (the GetStream method is part of the class)
        using (Stream outStream = provider.GetStream())
        using (var writer = new StreamWriter(outStream))
        {
            // Write a very simple SVG document
            writer.WriteLine(@"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>");
            writer.WriteLine(@"  <circle cx='50' cy='50' r='40' fill='orange'/>");
            writer.WriteLine(@"</svg>");
        }

        // If you need to release a stream manually you can call ReleaseStream,
        // but the using‑block above already closed it.

        // Finally free the provider’s unmanaged resources
        provider.Dispose();

        Console.WriteLine("SVG file created in: " + provider.Directory);
    }
}
