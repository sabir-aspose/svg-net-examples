using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Build the <feOffset> element.
        var offsetBuilder = new SVGFEOffsetElementBuilder()
            .Attribute("dx", "20")               // horizontal offset
            .Attribute("dy", "10")               // vertical offset
            .Attribute("in", "SourceGraphic")    // input to the primitive
            .Attribute("result", "offseted");    // name of the output

        // Optional: attach a script that runs when the filter is processed.
        offsetBuilder.AddScript(script => script
            .Attribute("type", "application/ecmascript")
            .AddCData("console.log('feOffset executed');"));

        // 3. Create the element inside the document.
        SVGFEOffsetElement offsetElement = offsetBuilder.Build(doc);

        // 4. (Illustrative) The element can now be inserted into a <filter> element
        //    and the filter applied to graphics.  The insertion code is omitted
        //    because only the builder‑related members are required for this demo.

        // 5. Save the SVG – the document now contains the <feOffset> element.
        doc.Save("feOffsetExample.svg");
    }
}
