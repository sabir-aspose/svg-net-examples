using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGValueType lives here

class Program
{
    static void Main()
    {
        // Create a simple SVG document (the actual content is not important for the demo)
        var doc = new SvgDocument();
        doc.LoadSvg("<svg width='100' height='100'></svg>");

        // Obtain a value from the document – for example, the width attribute of the root <svg> element.
        // The attribute value is returned as an SVGValueType.
        SVGValueType widthValue = doc.RootElement.GetAttribute("width");

        // Use the value (here we just print its string representation)
        Console.WriteLine($"SVG width attribute: {widthValue}");

        // Explicitly release resources held by the SVGValueType instance.
        widthValue.Dispose();

        // Clean up the document as well (good practice)
        doc.Dispose();
    }
}
