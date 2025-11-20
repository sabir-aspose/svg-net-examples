using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <marker> that will be used as an arrow head
        var markerBuilder = new SVGMarkerElementBuilder()
            .Attribute("id", "arrow")               // give it an id
            .Attribute("markerWidth", "10")         // size of the marker
            .Attribute("markerHeight", "10")
            .Attribute("refX", "0")                 // reference point inside the marker
            .Attribute("refY", "5")
            .Attribute("orient", "auto");

        // 3. Create the marker element and add it to <defs>
        var marker = markerBuilder.Build(doc);
        var defs = doc.Root.GetElementsByTagName("defs").Count > 0
            ? (SVGDefsElement)doc.Root.GetElementsByTagName("defs")[0]
            : new SVGDefsElement(doc);
        if (defs.ParentNode == null)               // add <defs> only once
            doc.Root.AppendChild(defs);
        defs.AppendChild(marker);

        // 4. Save the SVG – you now have a file that contains a reusable marker
        doc.Save("marker.svg");
    }
}
