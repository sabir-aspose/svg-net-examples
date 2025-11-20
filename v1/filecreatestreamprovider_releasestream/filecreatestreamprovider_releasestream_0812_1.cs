using System;
using System.IO;
using Aspose.Svg;               // core SVG types
using Aspose.Svg.IO;            // FileCreateStreamProvider

class Program
{
    static void Main()
    {
        // 1. Create a provider that will write files into a folder.
        var provider = new FileCreateStreamProvider(@"C:\Temp", "output");

        // 2. Ask the provider for a stream where the rendered image will be saved.
        //    Here we request a PNG file (extension ".png").
        using (Stream outStream = provider.GetStream("page1", ".png"))
        {
            // 3. Load an SVG document (any SVG you have) and render it to the stream.
            var svgDoc = new SvgDocument(@"C:\Temp\sample.svg");
            var renderer = new Aspose.Svg.Rendering.Image.SvgImageRenderer(svgDoc);
            renderer.RenderToStream(outStream, new Aspose.Svg.Rendering.Image.SvgImageRenderingOptions());

            // 4. The stream is still open – let the provider release it.
            provider.ReleaseStream(outStream);
        }

        // 5. When you are finished with the provider, dispose it.
        provider.Dispose();
    }
}
