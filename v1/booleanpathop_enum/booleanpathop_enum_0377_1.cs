using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Rendering;    // Contains BooleanPathOp

namespace BooleanPathOpDemo
{
    class Program
    {
        static void Main()
        {
            // Choose a boolean operation – here we use Intersection
            BooleanPathOp op = BooleanPathOp.Intersection;

            // Show the selected operation and its underlying integer value
            Console.WriteLine($"Selected operation: {op}");
            Console.WriteLine($"Numeric value      : {(int)op}");

            // In a real rendering scenario you would pass 'op' to a method
            // that combines two paths, e.g.:
            //   var combinedPath = renderer.CombinePaths(pathA, pathB, op);
            // The above line is illustrative – the actual method name depends
            // on the specific rendering API you are using.
        }
    }
}
