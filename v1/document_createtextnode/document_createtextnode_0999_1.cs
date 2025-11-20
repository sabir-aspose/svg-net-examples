using System;
using Aspose.Svg;               // Root namespace
using Aspose.Svg.Dom;           // DOM classes (Document, Element, Text)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create the root <svg> element
        Element svgRoot = doc.CreateElement("svg");
        // (optional) set a size attribute
        svgRoot.SetAttribute("width", "200");
        svgRoot.SetAttribute("height", "100");

        // 3. Create a <text> element that will hold the actual text
        Element textElem = doc.CreateElement("text");
        textElem.SetAttribute("x", "10");
        textElem.SetAttribute("y", "50");
        textElem.SetAttribute("font-size", "24");

        // 4. Create a Text node with the desired string
        Text txtNode = doc.CreateTextNode("Hello, Aspose.SVG!");

        // 5. Build the DOM tree
        textElem.AppendChild(txtNode);   // <text> → Text node
        svgRoot.AppendChild(textElem);   // <svg> → <text>
        doc.AppendChild(svgRoot);        // Document → <svg>

        // 6. (Optional) Save the SVG to a file
        doc.Save("hello.svg");
    }
}
