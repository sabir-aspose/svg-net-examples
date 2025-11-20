using System;
using Aspose.Svg.Drawing;          // IColorComponents, Color, ColorModel

// Simple implementation of IColorComponents for demonstration
class MyColorComponents : IColorComponents
{
    public float Alpha { get; }
    public float[] Components { get; }
    public ColorModel Model { get; }

    public MyColorComponents(float alpha, float[] comps, ColorModel model)
    {
        Alpha = alpha;
        Components = comps;
        Model = model;
    }

    // Build an Aspose.Svg.Drawing.Color from the stored components
    public Color ToColor() => new Color(Components[0], Components[1], Components[2], Alpha);

    // Textual representation of the colour
    public string ToString(bool includeAlpha, bool asDecimal, int digits)
    {
        return ((IColorComponents)this).ToString(includeAlpha, asDecimal, digits);
    }
}

class Program
{
    static void Main()
    {
        // RGB colour: red=0.2, green=0.6, blue=0.9, 70 % opaque
        var comps = new MyColorComponents(0.7f, new[] { 0.2f, 0.6f, 0.9f }, ColorModel.Rgb);

        // Convert to Aspose.Svg.Drawing.Color
        Color clr = comps.ToColor();

        // Print different string forms
        Console.WriteLine("Default: " + comps.ToString(true, false, 2));   // as percent, include alpha
        Console.WriteLine("Decimal: " + comps.ToString(true, true, 3));   // as decimal, include alpha
        Console.WriteLine($"Alpha={comps.Alpha}, Model={comps.Model}");
    }
}
