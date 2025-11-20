using System;
using Aspose.Svg.Builder;   // Namespace that contains VerticalEdge

class Program
{
    static void Main()
    {
        // Choose the edge that will be used as the reference point.
        VerticalEdge referenceEdge = VerticalEdge.Top;   // or VerticalEdge.Bottom

        // Show the selected value – in real code this enum would be passed to
        // positioning APIs (e.g., when building a rectangle, text block, etc.).
        Console.WriteLine($"Vertical reference edge: {referenceEdge}");
    }
}
