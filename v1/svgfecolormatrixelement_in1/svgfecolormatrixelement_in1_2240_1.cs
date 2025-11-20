using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load (or create) an SVG document
        var doc = new SVGDocument();

        // Create a <filter> element and add it to the <defs> section
        var defs = doc.RootElement.GetElementsByTagName("defs")[0] ??
                   doc.CreateElement("defs");
        doc.RootElement.AppendChild(defs);

        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        defs.AppendChild(filter);

        // Build an <feColorMatrix> primitive
        var colorMatrixBuilder = new SVGFEColorMatrixElementBuilder(filter);
        // Set the operation (e.g., matrix) and its 20 values
        colorMatrixBuilder
            .TypeAndValues(
                ColorMatrixOperation.Matrix,
                // identity matrix (5 rows × 4 columns)
                1,0,0,0,0,
                0,1,0,0,0,
                0,0,1,0,0,
                0,0,0,1,0)
            .Result("cmResult");   // name of the output of this primitive

        // The builder creates the underlying SVGFEColorMatrixElement
        var feColorMatrix = (SVGFEColorMatrixElement)filter.LastChild;

        // Read the 'in' attribute – by default it is "SourceGraphic"
        SVGAnimatedString inAttr = feColorMatrix.In1;
        Console.WriteLine($"feColorMatrix 'in' attribute = {inAttr.BaseVal}");

        // (Optional) use the filter on a rectangle
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // Save the SVG
        doc.Save("output.svg");
    }
}
