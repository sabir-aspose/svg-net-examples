using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that already contains a <filter> with a <feGaussianBlur> element.
        var doc = new SVGDocument("input.svg");

        // Locate the first <feGaussianBlur> element.
        // GetElementsByTagName returns a NodeList; we cast the first node to the concrete type.
        var blur = (SVGFEGaussianBlurElement)doc.GetElementsByTagName("feGaussianBlur")[0];

        // Change the blur radii: 5 units horizontally, 2 units vertically.
        blur.SetStdDeviation(5.0f, 2.0f);

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
