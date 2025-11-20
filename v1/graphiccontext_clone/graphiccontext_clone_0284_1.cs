using System;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageDevice if you want to render later

class Program
{
    static void Main()
    {
        // 1. Create a base graphic context and set a few properties
        GraphicContext original = new GraphicContext();
        original.FontSize = 24;                     // set font size
        original.TransformationMatrix = new Matrix(); // identity matrix (default)

        // 2. Clone the context – the clone has the same values as 'original'
        GraphicContext clone = original.Clone();

        // 3. Modify the original to prove the clone is independent
        original.FontSize = 48;                     // change only the original

        // 4. Show the values
        Console.WriteLine($"Original FontSize: {original.FontSize}");
        Console.WriteLine($"Clone    FontSize: {clone.FontSize}");

        // (Optional) Use the clone with a device – e.g., render to PNG
        using (var device = new ImageDevice("output.png"))
        {
            device.SaveGraphicContext();   // push the cloned context onto the stack
            // ... drawing commands would go here ...
            device.RestoreGraphicContext(); // pop the context
        }
    }
}
