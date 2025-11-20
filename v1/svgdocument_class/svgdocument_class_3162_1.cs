using System;
using Aspose.Svg;                 // SVGDocument lives here
using Aspose.Svg.Dom;             // SVGSVGElement type

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (path can be absolute or relative)
        string svgPath = @"C:\Graphics\sample.svg";
        using (SVGDocument doc = new SVGDocument(svgPath))
        {
            // 2. Get the root <svg> element
            SVGSVGElement root = doc.RootElement;

            // 3. Print some basic information about the root element
            Console.WriteLine("Root element tag: " + root.NodeName);   // <svg>
            Console.WriteLine("Width attribute : " + root.GetAttribute("width"));
            Console.WriteLine("Height attribute: " + root.GetAttribute("height"));
        }   // SVGDocument implements IDisposable – resources are released here
    }
}
