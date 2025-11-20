using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAnimatedNumberList

class Program
{
    static void Main()
    {
        // 1. Create a new SVGAnimatedNumberList instance.
        //    (The default constructor is available – the list is initially empty.)
        SVGAnimatedNumberList numberList = new SVGAnimatedNumberList();

        // 2. Add a few numbers to the list.
        //    The list implements IList<SVGAnimatedNumber>, so we can use Add().
        numberList.Add(new SVGAnimatedNumber(5));
        numberList.Add(new SVGAnimatedNumber(10));
        numberList.Add(new SVGAnimatedNumber(15));

        // 3. Get the string representation.
        string text = numberList.ToString();

        // 4. Use the string – here we just print it.
        Console.WriteLine("Animated number list: " + text);
        // Expected output: Animated number list: 5 10 15
    }
}
