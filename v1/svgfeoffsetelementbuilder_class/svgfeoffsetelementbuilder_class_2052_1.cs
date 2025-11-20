using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();

        // 2. Create a <filter> element that will hold the primitive.
        var filter = new SVGFilterElementBuilder()
                         .Attribute("id", "myOffset")
                         .Build(doc);

        // 3. Build the <feOffset> primitive.
        var offset = new SVGFEOffsetElementBuilder()
                         // set the required attributes
                         .Attribute("in", "SourceGraphic")
                         .Attribute("dx", "20")   // shift 20 px to the right
                         .Attribute("dy", "10")   // shift 10 px down
                         .Attribute("result", "offsetResult")
                         // optional: attach a tiny script (demonstrates AddScript)
                         .AddScript(scriptBuilder =>
                         {
                             scriptBuilder
                                 .Attribute("type", "application/ecmascript")
                                 .Build(doc)   // creates the <script> element
                                 .AppendChild(doc.CreateTextNode("/* no‑op script */"));
                         })
                         .Build(doc);   // materialise the element

        // 4. Assemble the filter.
        filter.AppendChild(offset);
        doc.RootElement.AppendChild(filter);

        // 5. Save the SVG (for demonstration).
        doc.Save("offset-example.svg");
    }
}
