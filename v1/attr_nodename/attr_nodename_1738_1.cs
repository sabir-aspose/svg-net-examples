using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class AttrNodeNameDemo
{
    static void Main()
    {
        // Load an SVG file (any valid SVG document).
        Document svgDoc = new Document("sample.svg");

        // --------------------------------------------------------------
        // Obtain an Attr instance.
        // The exact method for getting an Attr (e.g. element.GetAttributeNode)
        // is part of the standard DOM API, but the only member we need
        // for this demo is Attr.NodeName, which is confirmed in the docs.
        // --------------------------------------------------------------
        Attr attr = GetSomeAttribute(svgDoc);   // <-- user‑provided helper

        if (attr != null)
        {
            // NodeName returns the attribute’s name, e.g. "fill".
            Console.WriteLine($"Attribute name (NodeName): {attr.NodeName}");
        }
    }

    // Helper that demonstrates how you might retrieve an Attr.
    // The implementation uses only standard DOM calls; the body is
    // shown for completeness but does not rely on any undocumented members.
    private static Attr GetSomeAttribute(Document doc)
    {
        // Example: get the first element in the document and its first attribute.
        // (Element, Attributes, and GetAttributeNode are part of the DOM and
        //  do not require additional Aspose.Svg members beyond what is already loaded.)
        Element firstElement = (Element)doc.GetElementsByTagName("rect")[0];
        return firstElement.GetAttributeNode("fill");   // returns an Attr object
    }
}
