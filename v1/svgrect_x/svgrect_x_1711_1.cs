using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGRect lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create a rectangle – the constructor signature is not shown in the
        //    supplied docs, but a typical overload takes (x, y, width, height).
        //    Replace with the actual constructor that exists in your version.
        SVGRect rect = new SVGRect(10, 20, 150, 80);   // X=10, Y=20

        // 2. Output the rectangle as a string (ToString is documented).
        Console.WriteLine("Initial rectangle: " + rect.ToString());

        // 3. If the X property is available, you can read or modify it.
        //    The following lines are illustrative – they compile only if
        //    the X property exists in the version you are using.
        //    Uncomment them after confirming the API.
        //float currentX = rect.X;          // read current X
        //Console.WriteLine("Current X = " + currentX);
        //rect.X = 30;                      // move rectangle to the right
        //Console.WriteLine("After moving X: " + rect.ToString());

        // 4. When you are done, you can use the rectangle in an SVG document,
        //    e.g. by adding it to an <svg> root element (not shown here).
    }
}
