using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (the file can contain any element with a transform attribute)
        using (var document = new SVGDocument("sample.svg"))
        {
            // Get the root <svg> element – its Transform property is an SVGAnimatedTransformList
            var root = document.RootElement;

            // Obtain the animated transform list
            SVGAnimatedTransformList transformList = root.Transform;

            // Convert the list to a readable string
            string text = transformList.ToString();

            Console.WriteLine("Current transform list:");
            Console.WriteLine(text);
        }
    }
}
