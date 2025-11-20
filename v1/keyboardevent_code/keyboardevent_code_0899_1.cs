using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (root element is required for a valid DOM)
        SvgDocument svgDoc = new SvgDocument();
        SvgSvgElement root = svgDoc.RootElement;   // just to have a DOM tree

        // 2. Initialise a keyboard event – the dictionary can contain the "code" entry
        var initDict = new Dictionary<string, object>
        {
            // Physical key identifier (e.g., the "A" key on the keyboard)
            { "code", "KeyA" }
        };
        KeyboardEvent keyEvent = new KeyboardEvent("keydown", initDict);

        // 3. Retrieve the physical‑key code
        string physicalKey = keyEvent.Code;   // returns "KeyA"

        Console.WriteLine($"Physical key pressed: {physicalKey}");
    }
}
