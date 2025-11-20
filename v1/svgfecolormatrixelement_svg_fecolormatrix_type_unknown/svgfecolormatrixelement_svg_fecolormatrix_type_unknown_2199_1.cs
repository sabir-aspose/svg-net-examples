using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feColorMatrix element
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AddFeColorMatrix(
                // set a known operation (matrix) with 20 values (identity matrix)
                b => b.TypeAndValues(
                        ColorMatrixOperation.Matrix,
                        1, 0, 0, 0, 0,
                        0, 1, 0, 0, 0,
                        0, 0, 1, 0, 0,
                        0, 0, 0, 1, 0));

        // 3. Append the filter to the document
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 4. Retrieve the feColorMatrix element we just created
        var feColorMatrix = (SVGFEColorMatrixElement)doc
            .GetElementsByTagName("feColorMatrix")[0];

        // 5. Read its type (SVGAnimatedEnumeration) and compare with UNKNOWN
        ushort currentType = feColorMatrix.Type.BaseVal;   // BaseVal holds the ushort value
        if (currentType == SVGFEColorMatrixElement.SVG_FECOLORMATRIX_TYPE_UNKNOWN)
        {
            Console.WriteLine("The feColorMatrix type is UNKNOWN (invalid).");
        }
        else
        {
            Console.WriteLine($"The feColorMatrix type is valid: {currentType}");
        }

        // (optional) Save the SVG to verify the filter is present
        doc.Save("output.svg");
    }
}
