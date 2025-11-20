using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;   // contains BrushType, IBrush, ISolidBrush, etc.

class Program
{
    static void Main()
    {
        // 1. Create a solid brush (the concrete class implements IBrush)
        //    For the purpose of this example we use the interface directly.
        //    In real code you would obtain the brush from a shape’s Fill property
        //    or instantiate a concrete SolidBrush class.
        IBrush solidBrush = new SolidBrush();   // assumes a concrete SolidBrush exists

        // 2. Get the brush type
        BrushType type = solidBrush.Type;

        // 3. Output the type
        Console.WriteLine($"The brush is of type: {type}");
        // Expected output: The brush is of type: Solid
    }
}

// Dummy concrete class to make the example compile.
// In actual Aspose.SVG code you would use the real SolidBrush implementation.
class SolidBrush : ISolidBrush
{
    public BrushType Type => BrushType.Solid;
    public void Dispose() { }
}
