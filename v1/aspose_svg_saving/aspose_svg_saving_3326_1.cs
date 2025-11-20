using Aspose.Svg;                     // core SVG API
using Aspose.Svg.Saving;               // saving‑options namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Load an existing SVG file.
        var svgDoc = new SvgDocument("input.svg");

        // 2️⃣ Create and configure save options.
        var saveOpts = new SVGSaveOptions
        {
            // Replace <text> elements with outlines – useful for raster‑free output.
            VectorizeText = true,

            // Embed referenced images/fonts directly into the result instead of creating external files.
            ResourceHandlingOptions = { Default = ResourceHandling.Embed }
        };

        // 3️⃣ Save the document as a compressed SVGZ file using the options above.
        svgDoc.Save("output.svgz", saveOpts);
    }
}
