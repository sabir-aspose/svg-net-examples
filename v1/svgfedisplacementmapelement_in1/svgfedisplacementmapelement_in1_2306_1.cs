using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the <defs> section
        var defs = doc.CreateElement("defs");
        doc.RootElement.AppendChild(defs);

        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.Id = "myDisp";
        defs.AppendChild(filter);

        // 3. Build an <feDisplacementMap> primitive
        //    – X, Y and Scale are optional; we set only In2 and Result here.
        var dispBuilder = new SVGFEDisplacementMapElementBuilder()
            .In2(FilterInput.SourceAlpha)   // second input (in2)
            .Result("dispResult");          // result name

        // Build returns the concrete SVGFEDisplacementMapElement instance
        SVGFEDisplacementMapElement disp = dispBuilder.Build(filter);

        // 4. The first input (in) defaults to "SourceGraphic".
        //    Read it through the In1 property.
        string firstInput = disp.In1.BaseVal;   // SVGAnimatedString.BaseVal holds the string
        Console.WriteLine($"feDisplacementMap In1 = \"{firstInput}\"");

        // (optional) Save the SVG to see the generated markup
        doc.Save("displacement.svg");
    }
}
