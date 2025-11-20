using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains SpreadMethod enum

class Program
{
    static void Main()
    {
        // Choose how the gradient should behave outside its limits
        SpreadMethod method = SpreadMethod.Reflect;

        // Example: just printing the chosen value – in real code you would
        // pass this enum to a gradient builder (e.g., LinearGradientBuilder).
        Console.WriteLine($"Selected SpreadMethod: {method}");

        // -------------------------------------------------------------
        // If you were creating a gradient, the code would look similar to:
        // var gradient = new LinearGradientBuilder()
        //                   .SetStart(0, 0)
        //                   .SetEnd(200, 0)
        //                   .AddStop(0.0, Color.Red)
        //                   .AddStop(1.0, Color.Blue)
        //                   .SetSpreadMethod(method)   // <-- uses SpreadMethod
        //                   .Build();
        // -------------------------------------------------------------
    }
}
