using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (the constructor overload that accepts a file path is typical)
        SvgDocument svgDoc = new SvgDocument("example.svg");

        // 2. Get the root <svg> element – it derives from Node
        Node rootNode = svgDoc.DocumentElement;

        // 3. Obtain the string representation of that node
        string nodeText = rootNode.ToString();

        // 4. Write it to the console (or use it elsewhere)
        Console.WriteLine("Root node as string:");
        Console.WriteLine(nodeText);
    }
}
