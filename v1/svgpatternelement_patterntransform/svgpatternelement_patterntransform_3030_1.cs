using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ <defs> container for reusable objects
        var defs = doc.CreateElement("defs");
        doc.Root.AppendChild(defs);

        // 3️⃣ Build a <pattern> element
        var pattern = new SVGPatternElementBuilder()
            // patternUnits = objectBoundingBox (pattern size is relative to the shape)
            .PatternUnits(CoordinateUnits.ObjectBoundingBox)
            // patternContentUnits = userSpaceOnUse (content uses the document’s user space)
            .PatternContentUnits(CoordinateUnits.UserSpaceOnUse)
            // Apply a simple transform: scale 2× and translate (10,20)
            .PatternTransform(t => t.Scale(2).Translate(10, 20))
            .Build(doc);                     // ← creates the SVGPatternElement

        // 4️⃣ Give the pattern an id so it can be referenced
        pattern.Id = "myPattern";
        defs.AppendChild(pattern);

        // 5️⃣ Add a simple rectangle that uses the pattern as its fill
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "url(#myPattern)");
        doc.Root.AppendChild(rect);

        // 6️⃣ Save the SVG
        doc.Save("PatternTransformExample.svg");
    }
}
