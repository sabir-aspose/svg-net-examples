using Aspose.Svg;
using Aspose.Svg.Filters;

class BlendScreenDemo
{
    static void Main()
    {
        // Load an existing SVG that already contains a <filter> with an <feBlend> element.
        // (You can also create the filter from scratch – the same steps apply.)
        var doc = new SVGDocument("input.svg");

        // Find the first <feBlend> element in the document.
        var feBlend = (SVGFEBlendElement)doc.GetElementsByTagName("feBlend")[0];

        // Set the blend mode to “screen”.
        // The Mode property is an SVGAnimatedEnumeration; its BaseVal holds the actual enum value.
        feBlend.Mode.BaseVal = SVGFEBlendElement.SVG_FEBLEND_MODE_SCREEN;

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
