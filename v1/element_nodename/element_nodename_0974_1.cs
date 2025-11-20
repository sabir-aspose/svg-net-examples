using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace the path with your own file)
        SvgDocument doc = new SvgDocument("sample.svg");

        // 1️⃣ Get the root <svg> element and print its name
        Element root = doc.RootElement;
        Console.WriteLine($"Root element name: {root.NodeName}");   // → "svg"

        // 2️⃣ Find a specific element by id and show its node name
        Element rect = doc.GetElementById("myRect");
        if (rect != null)
            Console.WriteLine($"Element with id='myRect' is a <{rect.NodeName}>");

        // 3️⃣ Iterate over all <circle> elements and output their names
        var circles = doc.GetElementsByTagName("circle");
        foreach (Element circle in circles)
        {
            Console.WriteLine($"Found a <{circle.NodeName}> element");
        }
    }
}
