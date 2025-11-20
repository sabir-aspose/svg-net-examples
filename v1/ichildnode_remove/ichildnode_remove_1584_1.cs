using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the first <rect> element in the document
        // QuerySelector returns an Element that also implements IChildNode
        Element rect = doc.RootElement.QuerySelector("rect");

        if (rect != null)
        {
            // Remove the <rect> element from its parent (<svg>)
            rect.Remove();          // <-- IChildNode.Remove()
            Console.WriteLine("<rect> element removed.");
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
