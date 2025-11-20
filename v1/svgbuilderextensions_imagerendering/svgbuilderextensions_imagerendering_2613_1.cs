using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder interfaces
using Aspose.Svg.Rendering.Image; // ImageDevice & ImageRenderingOptions

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add an <image> element and obtain its builder
        //    (the concrete builder type implements IAttributeSetter &
        //     IPresentationAttributeSetter – required by the extension)
        var imgBuilder = doc.Root()
                           .AddImage("sample.jpg");   // source raster image

        // 3. Set the image‑rendering attribute – here we ask for the highest
        //    quality (no pixelation) when the image is scaled.
        imgBuilder.ImageRendering(ImageRendering.CrispEdges);

        // 4. Prepare raster‑output options (PNG is the default)
        var renderOpts = new ImageRenderingOptions
        {
            // optional: change resolution, background, etc.
            // HorizontalResolution = 300,
            // BackgroundColor = Color.White
        };

        // 5. Render the SVG to a PNG file
        using (var device = new ImageDevice(renderOpts, "output.png"))
        {
            device.Render(doc);
        }

        Console.WriteLine("SVG rendered to output.png with image‑rendering=CrispEdges");
    }
}
