using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create a new SVG document
using (var doc = new SVGDocument())
{
    // 2. Add a simple circular path that will be used by <textPath>
    var path = doc.CreateElement("path");
    path.SetAttribute("id", "myPath");
    path.SetAttribute("d", "M 50 150 A 100 100 0 1 1 250 150"); // a half‑circle
    doc.RootElement.AppendChild(path);

    // 3. Create a <text> element that contains a <textPath>
    var text = doc.CreateElement("text");
    doc.RootElement.AppendChild(text);

    // 4. Build the <textPath> element with the desired spacing
    //    (TextPathSpacing.Exact corresponds to the constant TEXTPATH_SPACINGTYPE_EXACT)
    var textPathBuilder = new SVGTextPathElementBuilder()
                              .Href("#myPath")                     // reference the path
                              .Spacing(TextPathSpacing.Exact)      // set spacing="exact"
                              .StartOffset("0%");                  // optional start offset

    // 5. Append the built <textPath> to the <text> element and add some text content
    var textPath = textPathBuilder.Build(doc);
    textPath.TextContent = "Hello, Aspose.SVG!";
    text.AppendChild(textPath);

    // 6. Save the SVG to a file (or stream)
    doc.Save("TextPathSpacingExample.svg");
}
