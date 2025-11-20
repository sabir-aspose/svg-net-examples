using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any simple SVG will do)
        SvgDocument svgDoc = new SvgDocument("sample.svg");

        // 2. Create a fragment that will hold a copy of the <g> element
        DocumentFragment fragment = svgDoc.CreateDocumentFragment();

        // 3. Clone the first <g> element from the original document
        //    (the selector works on the whole document first)
        Element group = svgDoc.RootElement.QuerySelector("g");
        fragment.AppendChild(group.CloneNode(true));

        // 4. Now use QuerySelector on the fragment itself.
        //    Find the first <rect> inside the copied <g>.
        Element firstRect = fragment.QuerySelector("rect");

        if (firstRect != null)
        {
            Console.WriteLine("Found a <rect> with id = " + firstRect.GetAttribute("id"));
            // Example modification: change its fill colour
            firstRect.SetAttribute("fill", "#ff0000");
        }

        // 5. Insert the modified fragment back into the document (optional)
        svgDoc.RootElement.AppendChild(fragment);

        // 6. Save the result
        svgDoc.Save("output.svg");
    }
}
