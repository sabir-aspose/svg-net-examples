using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains an <image> element
        using (var document = new SVGDocument("sample.svg"))
        {
            // Find the first <image> element in the document
            var imageElement = document.GetElementsByTagName("image")[0] as SVGImageElement;
            if (imageElement == null)
            {
                Console.WriteLine("No <image> element found.");
                return;
            }

            // Access the animated preserveAspectRatio attribute
            SVGAnimatedPreserveAspectRatio animatedPar = imageElement.PreserveAspectRatio;

            // The static (base) value – this is what you would set in the SVG markup
            SVGPreserveAspectRatio basePar = animatedPar.BaseVal;

            // Show the current settings
            Console.WriteLine($"Align      : {basePar.Align}");
            Console.WriteLine($"MeetOrSlice: {basePar.MeetOrSlice}");
        }
    }
}
