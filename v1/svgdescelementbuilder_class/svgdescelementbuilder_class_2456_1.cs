using Aspose.Svg;               // Core SVG types (Document, etc.)
using Aspose.Svg.Builder;       // Builder classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new empty SVG document.
        var doc = new Document();               // <svg …/>

        // 2️⃣ Build a <desc> element that describes the whole SVG.
        var descBuilder = new SVGDescElementBuilder()
                              .SetText("Sample SVG created with Aspose.SVG"); // ITextContentSetter

        // 3️⃣ Build the element and attach it to the root <svg>.
        var descElement = descBuilder.Build(doc);   // returns SVGDescElement
        doc.RootElement.AppendChild(descElement);

        // 4️⃣ Save the result.
        doc.Save("output.svg");
    }
}
