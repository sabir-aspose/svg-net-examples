using System;
using System.IO;
using Aspose.Svg;          // core Aspose.SVG namespace
using Aspose.Svg.IO;      // contains FileCreateStreamProvider

class Program
{
    static void Main()
    {
        // 1️⃣ Create the provider – it will write files into the "output" folder.
        var provider = new FileCreateStreamProvider(@"output", "MySvgRender");

        // 2️⃣ Ask the provider for a stream where the first page will be saved as PNG.
        //    The resulting file will be: output\MySvgRender_page1.png
        using (Stream outStream = provider.GetStream("MySvgRender_page1", "png", 1))
        {
            // 3️⃣ Here you would render the SVG into the stream.
            //    For the purpose of the demo we just write a simple text.
            using (var writer = new StreamWriter(outStream))
            {
                writer.WriteLine("This stream would contain the rendered PNG data.");
            }
        }

        // 4️⃣ Release the stream (optional – the using‑block already closed it).
        // provider.ReleaseStream(...);   // not needed here

        // 5️⃣ Clean‑up the provider.
        provider.Dispose();

        Console.WriteLine("File created in ./output folder.");
    }
}
