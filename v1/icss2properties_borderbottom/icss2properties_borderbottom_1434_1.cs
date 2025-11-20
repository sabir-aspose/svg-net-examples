// Example: set the bottom border of an SVG element
using Aspose.Svg;                 // namespace that contains the SVG DOM
using Aspose.Svg.Dom.Css;         // contains ICSS2Properties

// A very small helper that mimics an SVG element’s style object.
// In real code the `Style` property of an `SvgElement` implements ICSS2Properties.
class SimpleStyle : ICSS2Properties
{
    public string BorderBottom { get; set; }

    // The other members of ICSS2Properties are omitted for brevity.
    // They would be implemented in the same way if needed.
    public string Border { get; set; }
    public string BorderTop { get; set; }
    public string BorderColor { get; set; }
    public string BorderBottomColor { get; set; }
    public string BorderTopColor { get; set; }
    public string BorderLeft { get; set; }
    public string BorderCollapse { get; set; }
    // … (other CSS2 properties)
}

class Program
{
    static void Main()
    {
        // Create a style object that implements ICSS2Properties
        SimpleStyle style = new SimpleStyle();

        // Set the border‑bottom value using normal CSS syntax
        style.BorderBottom = "3px solid #ff0000";   // 3‑pixel red solid line

        // Retrieve the value (e.g., to write it into an SVG element)
        string cssValue = style.BorderBottom;
        System.Console.WriteLine($"border-bottom: {cssValue}");
    }
}
