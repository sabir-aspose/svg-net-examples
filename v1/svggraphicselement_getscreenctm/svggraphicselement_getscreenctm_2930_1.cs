using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file.
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Obtain a graphics element.
        //    Here we pick the first <rect> element – any element that derives from SVGGraphicsElement works.
        var rectElement = (SVGGraphicsElement)svgDoc.GetElementsByTagName("rect")[0];

        // 3. Get the screen‑CTM matrix.
        SVGMatrix screenCtm = rectElement.GetScreenCTM();

        // 4. The matrix can be inspected – the six components (a‑f) correspond to the standard 2‑D affine matrix.
        if (screenCtm != null)
        {
            Console.WriteLine("Screen CTM:");
            Console.WriteLine($" a = {screenCtm.A}");
            Console.WriteLine($" b = {screenCtm.B}");
            Console.WriteLine($" c = {screenCtm.C}");
            Console.WriteLine($" d = {screenCtm.D}");
            Console.WriteLine($" e = {screenCtm.E}");
            Console.WriteLine($" f = {screenCtm.F}");
        }
        else
        {
            Console.WriteLine("Element is not part of the document tree – GetScreenCTM returned null.");
        }
    }
}
