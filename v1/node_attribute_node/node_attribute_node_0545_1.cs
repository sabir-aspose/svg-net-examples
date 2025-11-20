using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");   // <-- replace with your file
        var root = doc.RootElement;                // <svg> element

        // Get an attribute node (e.g., the "width" attribute)
        Attr widthAttr = root.GetAttributeNode("width");
        if (widthAttr != null)
        {
            // Verify that the node we received is really an attribute node
            if (widthAttr.NodeType == Node.ATTRIBUTE_NODE)
            {
                Console.WriteLine($"Attribute '{widthAttr.Name}' = '{widthAttr.Value}'");
            }
        }

        // Optional: save the (unchanged) document
        doc.Save("out.svg");
    }
}
