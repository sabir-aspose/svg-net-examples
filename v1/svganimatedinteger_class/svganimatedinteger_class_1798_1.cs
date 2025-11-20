using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVGAnimatedInteger instance
        SVGAnimatedInteger animatedInt = new SVGAnimatedInteger();

        // 2️⃣ Set the static (base) integer value
        animatedInt.BaseVal = 42;
        Console.WriteLine($"BaseVal : {animatedInt.BaseVal}");

        // 3️⃣ Read the current animated value (no animation → equals BaseVal)
        Console.WriteLine($"AnimVal : {animatedInt.AnimVal}");

        // 4️⃣ Use ToString() – it returns a string representation of the object
        Console.WriteLine($"ToString(): {animatedInt.ToString()}");

        // 5️⃣ Clean up unmanaged resources
        animatedInt.Dispose();
    }
}
