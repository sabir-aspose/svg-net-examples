using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element
        SVGSVGElement rootSvg = (SVGSVGElement)doc.RootElement;

        // ----- Read existing 'x' and 'y' attributes (if any) -----
        string xValue = rootSvg.GetAttribute("x");
        string yValue = rootSvg.GetAttribute("y");
        Console.WriteLine($"Original position: x = {xValue}, y = {yValue}");

        // ----- Set new position -----
        rootSvg.SetAttribute("x", "50");   // 50 user units from the left
        rootSvg.SetAttribute("y", "100");  // 100 user units from the top

        // Verify the change
        Console.WriteLine($"Updated position: x = {rootSvg.GetAttribute("x")}, y = {rootSvg.GetAttribute("y")}");

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
