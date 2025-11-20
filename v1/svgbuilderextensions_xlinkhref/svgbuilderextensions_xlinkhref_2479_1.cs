using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new, empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add an <a> (hyperlink) element to the root.
        //    Inside the lambda we configure the <a> element.
        svgDoc.Root.AddA(a =>
        {
            // Set the xlink:href attribute – the link target.
            a.XlinkHref("https://www.example.com");

            // (Optional) give the link a title that appears as a tooltip.
            a.XlinkTitle("Visit Example.com");
        });

        // 3. Save the resulting SVG file.
        svgDoc.Save("hyperlink.svg");
    }
}
