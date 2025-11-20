using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGPreserveAspectRatio
using Aspose.Svg.Builder;     // AspectRatioAlign enum

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // The root <svg> element exposes the PreserveAspectRatio object
        // (the property name is PreserveAspectRatio in the DOM model)
        var preserve = doc.RootElement.PreserveAspectRatio;

        // Set the alignment to “XMidYMid” – centre the viewBox in the viewport
        preserve.Align = (ushort)AspectRatioAlign.XMidYMid;

        // (optional) you can also change the meet‑or‑slice mode here:
        // preserve.MeetOrSlice = (ushort)SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

        // Save the modified SVG
        doc.Save("output.svg");

        // For demonstration, print the resulting attribute value
        System.Console.WriteLine(preserve.ToString());   // e.g. "xMidYMid meet"
    }
}
