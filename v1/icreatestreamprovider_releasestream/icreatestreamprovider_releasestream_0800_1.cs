using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.IO;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Prepare a stream provider that creates files in the "output" folder.
        var provider = new FileCreateStreamProvider(@"output");

        // Optional: set a custom base name for the files.
        provider.Name = "myImage";

        // 2. Convert an SVG file to PNG using the provider.
        //    The converter will call provider.GetStream("myImage", "png") internally.
        var options = new ImageSaveOptions(SvgImageFormat.Png);
        Converter.ConvertSVG(
            sourcePath: @"sample.svg",   // your SVG file
            options:    options,
            provider:   provider);

        // 3. If you need to work with the stream yourself (e.g., to read the file),
        //    you can request it again and then release it explicitly.
        using (Stream outStream = provider.GetStream("myImage", "png"))
        {
            // Do something with the stream – e.g., read the generated PNG.
            // ...

            // 4. Tell the provider that the stream is no longer needed.
            provider.ReleaseStream(outStream);
        }

        // Provider implements IDisposable – clean up any internal resources.
        provider.Dispose();
        Console.WriteLine("SVG has been rendered and the stream released.");
    }
}
