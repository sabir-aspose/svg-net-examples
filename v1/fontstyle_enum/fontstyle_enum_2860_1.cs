using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Builder;       // Contains the FontStyle enum

class Program
{
    static void Main()
    {
        // 1️⃣ Choose a font style using the enum
        FontStyle chosenStyle = FontStyle.Italic;

        // 2️⃣ Create a new SVG document
        var svgDoc = new SvgDocument();

        // 3️⃣ Create a <text> element
        var text = new SvgTextElement("Hello Aspose.SVG!");

        // 4️⃣ Apply the selected style.
        //    The enum value is converted to the SVG‑compatible string
        //    ("normal", "italic", or "oblique").
        text.SetAttribute("font-style", chosenStyle.ToString().ToLower());

        // 5️⃣ Add the text element to the document root
        svgDoc.RootElement.AppendChild(text);

        // 6️⃣ Save the SVG file
        svgDoc.Save("example.svg");
    }
}
