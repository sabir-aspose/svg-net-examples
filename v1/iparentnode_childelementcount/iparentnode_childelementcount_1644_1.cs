using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace the path with your own file)
        Document svgDoc = new Document("sample.svg");

        // 2. The Document implements IParentNode, so we can read ChildElementCount
        int elementChildren = svgDoc.ChildElementCount;

        Console.WriteLine($"The SVG document has {elementChildren} direct element child(ren).");

        // 3. (Optional) enumerate those children using the IParentNode.Children collection
        foreach (Element child in svgDoc.Children)
        {
            Console.WriteLine($"- <{child.TagName}>");
        }
    }
}
