using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a plain list of numbers (e.g. 5 10 15)
        var baseList = new SVGNumberList();
        baseList.AppendItem(new SVGNumber(5));
        baseList.AppendItem(new SVGNumber(10));
        baseList.AppendItem(new SVGNumber(15));

        // 2️⃣ Create the animated wrapper and assign the base value
        var animatedNumberList = new SVGAnimatedNumberList();
        animatedNumberList.BaseVal = baseList;   // set the static value

        // 3️⃣ Read the current animated value (no animation → same as BaseVal)
        SVGNumberList current = animatedNumberList.AnimVal;

        // 4️⃣ Show the values
        Console.WriteLine("BaseVal : " + animatedNumberList.BaseVal);   // prints the list
        Console.WriteLine("AnimVal : " + animatedNumberList.AnimVal);   // same as BaseVal here
        Console.WriteLine("ToString(): " + animatedNumberList.ToString());

        // 5️⃣ Release unmanaged resources
        animatedNumberList.Dispose();
    }
}
