using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.DataTypes;           // SVGNumber, SVGNumberList, etc.

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document – here we just create an empty one.
        var doc = new SVGDocument();

        // 2. Get the root <svg> element.
        SVGSVGElement root = doc.RootElement;

        // 3. Create a stand‑alone SVGNumber (initial value = 0).
        SVGNumber angle = root.CreateSVGNumber();

        // 4. Assign a numeric value.
        angle.Value = 45.0f;               // 45 degrees, for example

        // 5. Use the number – here we simply print its string form.
        Console.WriteLine($"Angle = {angle.Value}  (as string: \"{angle}\" )");

        // 6. (Optional) Clean up unmanaged resources.
        angle.Dispose();
        doc.Dispose();
    }
}
