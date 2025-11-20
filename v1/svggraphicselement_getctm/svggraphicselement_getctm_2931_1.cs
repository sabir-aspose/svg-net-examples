using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.DataTypes;      // Contains SVGMatrix

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // Get a graphics element – for example the first <rect> in the document.
        // The cast to SVGGraphicsElement is safe because <rect>, <circle>, <path>, etc.
        // all implement this interface.
        var graphicsElement = doc.GetElementsByTagName("rect")[0] as SVGGraphicsElement;

        if (graphicsElement != null)
        {
            // Obtain the current transformation matrix
            SVGMatrix ctm = graphicsElement.GetCTM();

            // Print the matrix – SVGMatrix overrides ToString()
            Console.WriteLine("CTM for the element: " + ctm.ToString());
        }
        else
        {
            Console.WriteLine("No graphics element found.");
        }
    }
}
