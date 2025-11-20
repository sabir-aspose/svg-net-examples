using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

// A very small helper that mimics an SVG element exposing CSS2 properties.
// In real code you would obtain an element from an SvgDocument (e.g. a <rect>)
// and cast it to ICSS2Properties – the property works the same way.
class SimpleSvgBox : ICSS2Properties
{
    public string BorderRightStyle { get; set; }
    // Other ICSS2Properties members are omitted for brevity.
    // They would be implemented similarly if needed.
}

class Program
{
    static void Main()
    {
        // Create an instance that represents an SVG element.
        var box = new SimpleSvgBox();

        // Set the right‑border style – this is the only line that uses the API element.
        box.BorderRightStyle = "solid";   // possible values: solid, dotted, dashed, double, none, ...

        // Verify the value (optional).
        Console.WriteLine($"border-right-style = {box.BorderRightStyle}");

        // In a full Aspose.SVG scenario you would now add the element to an
        // SvgDocument and save it, e.g.:
        // var doc = new SvgDocument();
        // doc.RootElement.AppendChild(box as SvgElement);
        // doc.Save("output.svg");
    }
}
