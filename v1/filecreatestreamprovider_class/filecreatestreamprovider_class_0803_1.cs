using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.IO;          // namespace that contains FileCreateStreamProvider

class Program
{
    static void Main()
    {
        // 1. Create the provider – files will be written to "Output" folder
        var provider = new FileCreateStreamProvider(@"Output", "MySvgRender");

        // 2. Ask the provider for a stream for a PNG file (extension includes the dot)
        using (Stream outStream = provider.GetStream(provider.Name, ".png"))
        {
            // 3. Render the SVG into the stream (simplified – actual rendering code omitted)
            //    For example: SvgDocument.Load("sample.svg").Save(outStream, new SvgSaveOptions(SvgSaveFormat.Png));
            //    Here we just write a placeholder text to prove the stream works.
            using (var writer = new StreamWriter(outStream))
            {
                writer.Write("PNG data would be written here");
            }
        }

        // 4. Release the stream (optional – the using‑block already closed it)
        // provider.ReleaseStream(outStream);   // not needed because of using

        // 5. Clean up the provider
        provider.Dispose();
    }
}
