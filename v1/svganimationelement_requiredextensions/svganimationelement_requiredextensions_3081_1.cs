using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes (SVGAnimationElement, etc.)

class Program
{
    static void Main()
    {
        // Load an SVG file that contains an <animate> element.
        // (Replace "sample.svg" with the path to your SVG.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the first <animate> element in the document.
        // GetElementsByTagName returns a NodeList; we cast the first item.
        SVGAnimationElement anim = (SVGAnimationElement)
            doc.RootElement.GetElementsByTagName("animate")[0];

        // Retrieve the list of required extensions.
        SVGStringList required = anim.RequiredExtensions;

        // Print the extensions (if any) to the console.
        Console.WriteLine("requiredExtensions for the animation element:");
        foreach (string ext in required)
        {
            Console.WriteLine($"  {ext}");
        }
    }
}
