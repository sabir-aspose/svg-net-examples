using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.SvgFilters;   // namespace that contains SVGFEColorMatrixElement

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (the container for the filter)
        var doc = new Document();

        // 2. Build the <feColorMatrix> element.
        //    Here we use the "saturate" operation with a single value (0.5 = 50% saturation).
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
                                .TypeAndValues(ColorMatrixOperation.Saturate, 0.5)   // set type & matrix values
                                .Build(doc);                                        // create the element

        // 3. (Optional) Add a simple script to the element – just to show the AddScript API.
        feColorMatrix.AddScript(scriptBuilder =>
        {
            scriptBuilder.Attribute("type", "application/ecmascript")
                         .Attribute("id", "script1")
                         .Attribute("xlink:href", "#");   // placeholder script
        });

        // 4. Append the built element to a <filter> element and then to the document.
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(feColorMatrix);
        doc.RootElement.AppendChild(filter);

        // 5. Save the SVG (or use it further in your pipeline)
        doc.Save("feColorMatrix_example.svg");
    }
}
