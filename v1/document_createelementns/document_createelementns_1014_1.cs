using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        Document doc = new Document();

        // 2. Create the root <svg> element in the SVG namespace.
        const string svgNs = "http://www.w3.org/2000/svg";
        Element svgRoot = doc.CreateElementNS(svgNs, "svg");

        // 3. Insert the root element as the first child of the document.
        //    (InsertBefore is part of the DOM API – it works for any node.)
        doc.InsertBefore(svgRoot, doc.FirstChild);

        // 4. Create a <rect> element, also in the SVG namespace.
        Element rect = doc.CreateElementNS(svgNs, "rect");

        // 5. (Optional) Add a few attributes to the rectangle.
        //    Attributes are created with CreateAttributeNS and then attached.
        Attr xAttr = doc.CreateAttributeNS(null, "x");
        xAttr.Value = "10";
        rect.Attributes.SetNamedItem(xAttr);

        Attr yAttr = doc.CreateAttributeNS(null, "y");
        yAttr.Value = "20";
        rect.Attributes.SetNamedItem(yAttr);

        Attr widthAttr = doc.CreateAttributeNS(null, "width");
        widthAttr.Value = "100";
        rect.Attributes.SetNamedItem(widthAttr);

        Attr heightAttr = doc.CreateAttributeNS(null, "height");
        heightAttr.Value = "50";
        rect.Attributes.SetNamedItem(heightAttr);

        // 6. Append the rectangle to the <svg> root.
        svgRoot.AppendChild(rect);

        // 7. Save the SVG to a file (or stream) – just to see the result.
        doc.Save("output.svg");
    }
}
