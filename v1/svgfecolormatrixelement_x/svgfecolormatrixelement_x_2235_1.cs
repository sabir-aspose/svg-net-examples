using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <feColorMatrix> filter primitive
        var cmBuilder = new SVGFEColorMatrixElementBuilder()
            // set the operation to "saturate" (value = 0.5 → 50 % saturation)
            .TypeAndValues(ColorMatrixOperation.Saturate, 0.5);

        // 3. Append the built element to the document's <defs> section
        var defs = doc.CreateElementNS(SVGNamespace.SVG, "defs");
        doc.RootElement.AppendChild(defs);
        defs.AppendChild(cmBuilder.Element);

        // 4. Access the created element and read its type
        var feColorMatrix = (SVGFEColorMatrixElement)cmBuilder.Element;
        var typeEnum = (SVG_FECOLORMATRIX_TYPE)feColorMatrix.Type.BaseVal; // BaseVal holds the enum value

        Console.WriteLine($"feColorMatrix type = {typeEnum}");   // prints: Saturate
    }
}
