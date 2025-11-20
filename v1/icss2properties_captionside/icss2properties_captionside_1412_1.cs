using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a <foreignObject> that will hold an HTML <table> with a caption.
        //    (Aspose.SVG can render HTML inside foreignObject.)
        var foreign = doc.CreateElement("foreignObject");
        foreign.SetAttribute("width", "200");
        foreign.SetAttribute("height", "100");
        doc.RootElement.AppendChild(foreign);

        // 3. Add a simple HTML table with a caption.
        foreign.InnerHTML = @"
            <table border='1'>
                <caption id='myCaption'>Sample caption</caption>
                <tr><td>Cell 1</td></tr>
            </table>";

        // 4. Locate the caption element inside the foreignObject.
        var caption = foreign.GetElementById("myCaption");

        // 5. The Style object implements ICSS2Properties – set caption-side.
        if (caption?.Style is ICSS2Properties cssProps)
        {
            // Move the caption to the bottom of the table.
            cssProps.CaptionSide = "bottom";
        }

        // 6. Save the SVG so you can view the result.
        doc.Save("CaptionSideExample.svg");
        Console.WriteLine("SVG saved – caption-side set to 'bottom'.");
    }
}
