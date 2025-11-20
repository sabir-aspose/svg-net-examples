using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGPoint, SVGPointList

class Program
{
    static void Main()
    {
        // Create an empty SVGPointList
        SVGPointList points = new SVGPointList();

        // Add a few points
        points.AppendItem(new SVGPoint(10, 20));
        points.AppendItem(new SVGPoint(30, 40));
        points.AppendItem(new SVGPoint(50, 60));

        // Show basic information
        Console.WriteLine($"Number of items: {points.NumberOfItems}");
        Console.WriteLine($"Length (same as NumberOfItems): {points.Length}");

        // Use ToString() – this gives a readable representation of the list
        string listAsString = points.ToString();
        Console.WriteLine("SVGPointList as string:");
        Console.WriteLine(listAsString);
    }
}
