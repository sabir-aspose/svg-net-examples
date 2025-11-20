using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAnimatedNumber lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create an SVGAnimatedNumber instance.
        //    (The default constructor creates an object with an undefined value.)
        SVGAnimatedNumber animatedNumber = new SVGAnimatedNumber();

        // 2️⃣ (Optional) – if you have a concrete value, assign it via the BaseVal property.
        //    The BaseVal property is part of SVGAnimatedNumber in the Aspose.SVG API,
        //    but the exact setter isn’t shown in the extracted docs, so we keep it simple.
        //    animatedNumber.BaseVal = new SVGNumber(12.5);

        // 3️⃣ Convert the object to its string representation.
        string text = animatedNumber.ToString();

        // 4️⃣ Use the string – here we just write it to the console.
        Console.WriteLine($"SVGAnimatedNumber as string: {text}");
    }
}
