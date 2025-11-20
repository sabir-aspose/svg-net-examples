using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Obtain the root <svg> element.
        var root = doc.RootElement;

        // 3. Create a preserve‑aspect‑ratio object.
        var par = new SVGPreserveAspectRatio();

        // 4. Set the alignment to XMinYMid (left‑center).
        par.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMINYMID;

        // 5. Assign the object to the root element.
        root.PreserveAspectRatio = par;

        // 6. (Optional) Add a simple rectangle so we can see the effect.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        root.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("output.svg");
    }
}
