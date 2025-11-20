using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // -------------------------------------------------
        // 1️⃣ Define a simple horizontal path that the text will follow
        // -------------------------------------------------
        doc.RootElement
            .AppendChild<SVGPathElementBuilder>()
            .Id("myPath")                                 // give the path an id
            .D("M10,50 L300,50")                         // move to (10,50) then line to (300,50)
            .PathLength(290);                            // optional: set the total path length

        // -------------------------------------------------
        // 2️⃣ Add a <textPath> that uses the path above
        // -------------------------------------------------
        doc.RootElement
            .AppendChild<SVGTextPathElementBuilder>()
            .Href("#myPath")                              // reference the path by id
            .Text("Aspose.SVG length‑adjust demo")       // the actual text
            .TextLength(260, LengthType.Px)              // desired length of the text
            .LengthAdjust(LengthAdjust.SpacingAndGlyphs); // <-- the API we are demonstrating

        // -------------------------------------------------
        // 3️⃣ Save the SVG
        // -------------------------------------------------
        doc.Save("LengthAdjustDemo.svg");
    }
}
