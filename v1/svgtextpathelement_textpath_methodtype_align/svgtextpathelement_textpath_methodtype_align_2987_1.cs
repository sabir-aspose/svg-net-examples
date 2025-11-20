using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create an empty SVG document
using var doc = new SVGDocument();

// 2. Add a simple path that the text will follow
var path = doc.CreateElement<SVGPathElement>();
path.SetAttribute("d", "M 20 80 C 40 10, 80 10, 100 80"); // a cubic‑bezier curve
doc.RootElement.AppendChild(path);

// 3. Build a <textPath> that uses method="align"
var textPathBuilder = new SVGTextPathElementBuilder()
    .Method(TextPathMethod.Align)                 // ← uses the “align” method
    .AddTSpan(t => t.Text("Hello, Aspose.SVG!")); // text content

// 4. Attach the <textPath> to a <text> element and reference the path
var text = doc.CreateElement<SVGTextElement>();
text.SetAttribute("font-size", "16");
text.SetAttribute("fill", "darkblue");

// The required href attribute points to the previously created path (by its id)
path.SetAttribute("id", "myPath");
text.SetAttribute("href", "#myPath");

// Append the built <textPath> as a child of <text>
text.AppendChild(textPathBuilder.Build());

// 5. Add the <text> element to the SVG root
doc.RootElement.AppendChild(text);

// 6. Save the result (optional – just to see the output)
doc.Save("TextPathAlign.svg");
