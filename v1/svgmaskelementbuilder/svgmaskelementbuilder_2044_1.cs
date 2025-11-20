using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDoc = new SvgDocument();

        // 2. Build a <mask> element
        var maskBuilder = new SVGMaskElementBuilder();

        //   Set the maskContentUnits attribute (e.g. userSpaceOnUse)
        maskBuilder.MaskContentUnits = SVGMaskContentUnits.UserSpaceOnUse;

        //   (You could add child graphics here – e.g. a rectangle – using
        //    other element builders, but the builder itself already creates
        //    a valid empty mask.)

        // 3. Append the mask to the document’s root
        svgDoc.RootElement.AppendChild(maskBuilder.Build());

        // 4. Save the SVG (optional – shows the result)
        svgDoc.Save("mask-example.svg");
    }
}
