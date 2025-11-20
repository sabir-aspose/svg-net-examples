using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svgDoc = new SVGDocument();

        // Add a <script> element to the root <svg> element
        svgDoc.Root.AddScript(script => script
            // Set the MIME type of the script
            .Type("text/javascript")
            // (optional) reference an external script file
            .Href("myScript.js")
        );

        // Save the resulting SVG file
        svgDoc.Save("output.svg");
    }
}
