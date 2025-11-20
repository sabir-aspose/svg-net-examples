using System;
using Aspose.Svg.Dom.Css;          // ICSS2Properties lives here

// A very small class that implements only the members we need.
// In a real scenario the style object of an SVG element already implements
// ICSS2Properties, so you would cast that object instead of creating a new one.
class SimpleStyle : ICSS2Properties
{
    // --- Only the Elevation property is used in this demo ---
    public string Elevation { get; set; }

    // The rest of the interface members are required by the compiler.
    // They are left unimplemented because they are not needed for this example.
    public string Azimuth { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Background { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Cue { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string CueAfter { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string CueBefore { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Direction { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Display { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Height { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Left { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Top { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Visibility { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    public string Width { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    // … (other ICSS2Properties members omitted for brevity) …
}

class Program
{
    static void Main()
    {
        // Create a style object that implements ICSS2Properties
        ICSS2Properties style = new SimpleStyle();

        // Set the CSS “elevation” value
        style.Elevation = "10deg";

        // Read it back – you could now assign this style to an SVG element
        Console.WriteLine($"elevation = {style.Elevation}");
    }
}
