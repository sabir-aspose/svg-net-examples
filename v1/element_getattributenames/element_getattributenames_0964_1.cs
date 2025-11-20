using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document from a string (any source works)
        const string svgXml = @"
        <svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
            <rect id='myRect' x='10' y='20' width='100' height='50' fill='red' stroke='black'/>
        </svg>";

        // Parse the SVG
        var document = new SVGDocument();
        document.LoadSvg(svgXml);

        // Get the first <rect> element
        var rect = (Element)document.GetElementsByTagName("rect")[0];

        // Retrieve all attribute names on the <rect>
        string[] attrNames = rect.GetAttributeNames();

        Console.WriteLine("Attributes on <rect>:");
        foreach (string name in attrNames)
        {
            // Use GetAttribute (also documented) to read the value
            string value = rect.GetAttribute(name);
            Console.WriteLine($"  {name} = \"{value}\"");
        }
    }
}
