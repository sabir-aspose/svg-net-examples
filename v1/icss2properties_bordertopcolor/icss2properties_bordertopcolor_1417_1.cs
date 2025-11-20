using System;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

// A tiny class that implements the ICSS2Properties interface.
// In a real scenario you would work with an existing SVG element
// (e.g., SvgRect, SvgPath) that already implements this interface.
class SimpleBox : ICSS2Properties
{
    // Only the BorderTopColor member is shown – the other members of the
    // interface are omitted for brevity because they are not needed for this demo.
    public string BorderTopColor { get; set; }

    // Stub implementations for the remaining interface members.
    // (In production code these would be fully implemented or you would
    // use a concrete SVG element provided by Aspose.SVG.)
    public string BorderTop { get => null; set { } }
    public string BorderTopStyle { get => null; set { } }
    public string BorderTopWidth { get => null; set { } }
    // … (other ICSS2Properties members would go here)
}

class Program
{
    static void Main()
    {
        // Create an instance of the element that supports CSS2 properties.
        var box = new SimpleBox();

        // Set the top‑border colour using any valid CSS colour syntax.
        box.BorderTopColor = "#1E90FF";   // DodgerBlue

        // Verify that the value was stored.
        Console.WriteLine($"Top border colour = {box.BorderTopColor}");
    }
}
