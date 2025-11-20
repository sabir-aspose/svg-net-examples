using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Create a <rect> element in the SVG namespace.
        var rect = doc.CreateElementNS(
            "http://www.w3.org/2000/svg",   // namespace URI
            "rect");                       // qualified name

        // 3. Create an attribute node also in the SVG namespace.
        var fillAttr = doc.CreateAttributeNS(
            "http://www.w3.org/2000/svg",   // namespace URI
            "fill");                       // qualified name

        // 4. Set the attribute value.
        fillAttr.Value = "red";

        // 5. Attach the attribute to the element using SetAttributeNodeNS.
        //    If a "fill" attribute already existed, it would be replaced.
        rect.SetAttributeNodeNS(fillAttr);

        // 6. Add the rectangle to the document root.
        doc.AppendChild(rect);

        // 7. Save the SVG file (optional – just to see the result).
        doc.Save("example.svg");
    }
}
