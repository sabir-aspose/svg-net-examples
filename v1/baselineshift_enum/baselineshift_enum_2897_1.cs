using System;
using Aspose.Svg.Builder;   // Namespace that contains BaseLineShift

class Program
{
    static void Main()
    {
        // Choose a baseline shift – here we want superscript positioning
        BaseLineShift shift = BaseLineShift.Super;

        // Convert the enum to the SVG attribute value (lower‑case string)
        string baselineShiftValue = shift.ToString().ToLowerInvariant();

        // Example: building the attribute string for a <tspan> element
        string tspan = $"<tspan baseline-shift=\"{baselineShiftValue}\">42</tspan>";

        // Output the generated SVG fragment
        Console.WriteLine("<svg xmlns=\"http://www.w3.org/2000/svg\" " +
                          "font-size=\"24\" >" + tspan + "</svg>");
    }
}
