using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a <text> element with a dx attribute
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
            <text x='10' y='30' dx='5 10 15'>ABC</text>
        </svg>";

        // Parse the SVG string
        using (var document = new SVGDocument())
        {
            document.LoadSvg(svgContent);

            // Get the first <text> element (it implements SVGTextPositioningElement)
            SVGTextElement text = (SVGTextElement)document.RootElement.GetElementsByTagName("text")[0];

            // Access the Dx property – it is an SVGAnimatedLengthList
            SVGAnimatedLengthList dxList = text.Dx;

            // The list may contain several values; enumerate them
            Console.WriteLine("dx values for the <text> element:");
            for (int i = 0; i < dxList.NumberOfItems; i++)
            {
                // Each item is an SVGLength; we read its value in user units (pixels)
                var length = dxList.GetItem(i);
                Console.WriteLine($"  item {i}: {length.Value} {length.UnitType}");
            }
        }
    }
}
