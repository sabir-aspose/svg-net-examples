using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <feColorMatrix> element – here we use a saturation
        //    operation (type = "saturate") with a single value (0.5).
        var cmBuilder = new SVGFEColorMatrixElementBuilder()
                            .TypeAndValues(ColorMatrixOperation.Saturate, 0.5);

        // 3. Create a <filter> element and add the built <feColorMatrix>.
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(cmBuilder.Element);

        // 4. Append the filter to the document’s <defs> section.
        var defs = new SVGDefsElement(doc);
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Access the Type property of the created <feColorMatrix>.
        var feColorMatrix = (SVGFEColorMatrixElement)cmBuilder.Element;
        // The property returns SVGAnimatedEnumeration.
        // Its BaseVal holds the numeric constant of the enumeration.
        int typeValue = feColorMatrix.Type.BaseVal;

        Console.WriteLine($"feColorMatrix type constant = {typeValue}");
        // For a saturation matrix this prints the value that corresponds to
        // SVG_FECOLORMATRIX_TYPE_SATURATE (usually 2).

        // (Optional) Save the SVG to see the generated markup.
        doc.Save("output.svg");
    }
}
