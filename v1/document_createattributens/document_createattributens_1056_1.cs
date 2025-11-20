using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2. Create a <rect> element (no namespace needed for SVG elements)
        Element rect = doc.CreateElement("rect");
        rect.SetAttribute("width",  "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill",   "lightblue");

        // 3. Create a namespaced attribute: xml:space="preserve"
        //    Namespace URI for the XML namespace is "http://www.w3.org/XML/1998/namespace"
        Attr xmlSpace = doc.CreateAttributeNS(
            "http://www.w3.org/XML/1998/namespace", // namespace URI
            "xml:space");                          // qualified name (prefix:localName)

        // 4. Set the attribute value
        xmlSpace.Value = "preserve";

        // 5. Attach the attribute to the <rect> element
        rect.SetAttributeNodeNS(xmlSpace);

        // 6. Add the element to the document root (<svg>)
        doc.DocumentElement.AppendChild(rect);

        // 7. Save the SVG file
        doc.Save("output.svg");
    }
}
