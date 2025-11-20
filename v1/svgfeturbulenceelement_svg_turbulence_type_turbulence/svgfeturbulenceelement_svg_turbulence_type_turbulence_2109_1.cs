using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feTurbulence>.
        var filter = new SVGFilterElementBuilder()
            .Id("myFilter")
            .AppendChild(
                new SVGFETurbulenceElementBuilder()
                    .BaseFrequency(0.05)          // optional parameters
                    .NumOctaves(3)
                    .Seed(0.0)
                    .Type(TurbulenceType.Turbulence)   // <-- set to "turbulence"
                    .Build())
            .Build();

        // 3. Add the filter to the document's <defs>.
        doc.RootElement.AppendChild(filter);

        // 4. Retrieve the created SVGFETurbulenceElement to inspect its type.
        var turbulence = (SVGFETurbulenceElement)filter.FirstChild;

        // 5. The Type property is an SVGAnimatedEnumeration.
        //    Its BaseVal holds the ushort constant defined on the element class.
        ushort typeValue = turbulence.Type.BaseVal;

        // 6. Compare with the constant.
        if (typeValue == SVGFETurbulenceElement.SVG_TURBULENCE_TYPE_TURBULENCE)
        {
            System.Console.WriteLine("The filter uses the 'turbulence' type.");
        }

        // (Optional) Save the SVG to see the generated markup.
        doc.Save("turbulence.svg");
    }
}
