using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load a simple SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element
        var root = doc.RootElement;               // type: SvgSvgElement

        // The attribute collection of the element (NamedNodeMap)
        NamedNodeMap attrs = root.Attributes;

        // Retrieve the existing "width" attribute that lives in the SVG namespace
        // (namespace URI for SVG elements is "http://www.w3.org/2000/svg")
        Attr widthAttr = attrs.GetNamedItemNS(
            "http://www.w3.org/2000/svg", "width");

        // Change its value (the Attr class has a Value property in Aspose.SVG)
        widthAttr.Value = "500";

        // Put the modified attribute back – this replaces the old one
        attrs.SetNamedItemNS(widthAttr);

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
