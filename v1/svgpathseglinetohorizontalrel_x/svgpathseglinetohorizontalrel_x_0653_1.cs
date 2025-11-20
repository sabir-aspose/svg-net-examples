using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element and add it to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Create a relative horizontal‑lineto segment (h 40)
        //    The constructor argument sets the initial X offset.
        SVGPathSegLinetoHorizontalRel hSeg = 
            path.CreateSVGPathSegLinetoHorizontalRel(40f);

        // 4. You can read or modify the offset through the X property
        float currentOffset = hSeg.X;   // = 40
        hSeg.X = 80f;                   // now the segment will move 80 units right

        // 5. Add the segment to the path’s segment list
        path.PathSegList.AppendItem(hSeg);

        // 6. Save the SVG file
        doc.Save("horizontal_rel.svg");
    }
}
