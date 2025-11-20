using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.DataTypes;    // Contains SVGAnimatedBoolean

class Program
{
    static void Main()
    {
        // 1. Create an SVGAnimatedBoolean instance.
        SVGAnimatedBoolean animatedBool = new SVGAnimatedBoolean();

        // 2. Set the static (base) value.
        animatedBool.BaseVal = true;          // the attribute is “true”

        // 3. Read the current animated value.
        bool currentValue = animatedBool.AnimVal;   // no animation → true

        // 4. Show the values.
        Console.WriteLine($"BaseVal : {animatedBool.BaseVal}");
        Console.WriteLine($"AnimVal : {currentValue}");
        Console.WriteLine($"ToString(): {animatedBool.ToString()}");

        // 5. Clean‑up (optional, follows IDisposable pattern).
        animatedBool.Dispose();
    }
}
