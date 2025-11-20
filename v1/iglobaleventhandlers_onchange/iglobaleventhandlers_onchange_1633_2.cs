using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains an <input> element (or any element that supports OnChange)
        var doc = new SVGDocument("sample.svg");

        // Find the element that implements IGlobalEventHandlers (e.g., by id)
        var input = doc.GetElementById("myInput") as IGlobalEventHandlers;
        if (input == null) return;

        // Subscribe to the OnChange event
        input.OnChange += (sender, args) =>
        {
            Console.WriteLine("OnChange fired for element id = " + ((SvgElement)sender).Id);
        };

        // Simulate a change – modify an attribute that triggers the event
        // (In a real scenario the event would be raised by the SVG engine when the document is rendered
        //  and the user interacts with it.)
        ((SvgElement)input).SetAttribute("value", "new value");

        // Save the modified SVG (optional)
        doc.Save("output.svg");
    }
}
