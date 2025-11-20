using System;
using Aspose.Svg;                 // General Aspose.SVG namespace
using Aspose.Svg.DataTypes;      // SVGPoint lives here

class Program
{
    static void Main()
    {
        // 1. Create a point and set its coordinates
        SVGPoint pt = new SVGPoint();
        pt.X = 150.5;
        pt.Y = 75.25;

        // 2. Get the string representation
        string txt = pt.ToString();

        // 3. Write it to the console (or any log)
        Console.WriteLine("The SVG point is: " + txt);
    }
}
