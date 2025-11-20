using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Input SVG (any simple file will do)
        const string inputPath  = "input.svg";
        const string outputPath = "output.svg";

        // Load the SVG document
        using (var doc = new SVGDocument(inputPath))
        {
            // The root <svg> element
            SVGSVGElement root = doc.RootElement;

            // Get the preserveAspectRatio object for the element
            SVGPreserveAspectRatio par = root.PreserveAspectRatio;

            // 1️⃣ Align the graphic to the centre (xMidYMid)
            par.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMIDYMID;

            // 2️⃣ Choose the scaling behaviour – “meet” keeps the whole viewBox visible
            par.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

            // Optional: see the resulting attribute value
            Console.WriteLine("preserveAspectRatio = " + par.ToString());

            // Save the modified SVG
            doc.Save(outputPath);
        }
    }
}
