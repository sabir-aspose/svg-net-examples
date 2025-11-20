using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create the builder
        var mask = new MaskBuilder()
            // 2. Identify the <mask> element defined elsewhere in the SVG
            .MaskSourceId("myMask")
            // 3. Position the mask 20 px from the left and 10 px from the top
            .Position(horizontal: 20, vertical: 10, type: LengthType.Px)
            // 4. (optional) set the mask size – here 50 % of the element size
            .BackgroundSize(width: 50, height: 50, type: LengthType.Percent);

        // 5. Build the CSS mask string
        string cssMask = mask.Build();

        // Example: apply the mask to an SVG element programmatically
        var doc = new SVGDocument("input.svg");
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];
        rect.SetAttribute("style", $"mask: {cssMask};");

        doc.Save("output.svg");
    }
}
