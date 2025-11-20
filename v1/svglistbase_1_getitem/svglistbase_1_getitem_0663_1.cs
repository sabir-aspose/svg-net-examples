using System;
using Aspose.Svg;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own file)
        var doc = new SvgDocument("sample.svg");

        // Most SVG elements expose list‑type properties that inherit from SVGListBase<T>.
        // Here we use the root element’s Transform list as an example.
        // The Transform property returns an SVGTransformList which derives from SVGListBase<SVGTransform>.
        SVGListBase<SVGTransform> transforms = doc.RootElement.Transform;

        // Ensure the list is not empty
        if (transforms.NumberOfItems > 0)
        {
            // Get the first transform (index 0)
            SVGTransform first = transforms.GetItem(0);

            // Show some information about the retrieved item
            Console.WriteLine($"First transform type: {first.Type}");
        }
        else
        {
            Console.WriteLine("The transform list is empty.");
        }
    }
}
