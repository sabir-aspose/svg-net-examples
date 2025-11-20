using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Create a <filter> element and add it to the document.
        var filter = (SVGFilterElement)svgDoc.CreateElement("filter");
        filter.SetAttribute("id", "myFilter");
        svgDoc.RootElement.AppendChild(filter);

        // 3. Build an <feDisplacementMap> primitive.
        var displacement = new SVGFEDisplacementMapElementBuilder()
                               .In2("SourceGraphic")   // second input
                               .Scale(30)              // displacement amount
                               .Build();               // creates the element

        // 4. Give the primitive a result name – this is the value we will read later.
        displacement.SetAttribute("result", "dispMap");

        // 5. Append the primitive to the filter.
        filter.AppendChild(displacement);

        // 6. Read the result name via the Result property.
        string resultName = displacement.Result.ToString();
        Console.WriteLine($"The displacement map result is named: {resultName}");

        // (Optional) Save the SVG to see the filter in the file.
        svgDoc.Save("output.svg");
    }
}
