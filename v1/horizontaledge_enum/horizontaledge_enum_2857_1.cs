using System;
using Aspose.Svg;                 // Namespace that contains HorizontalEdge
using Aspose.Svg.Builder;        // Builder‑related types are also under this namespace

class Program
{
    static void Main()
    {
        // Choose the edge you want to use for horizontal positioning
        HorizontalEdge edge = HorizontalEdge.Right;

        // Example: decide the X‑coordinate based on the chosen edge
        // (In a real builder you would assign `edge` to a property such as
        //  SomeBuilder.HorizontalEdge = edge;)
        double containerWidth = 300;   // width of the SVG viewport or a parent box
        double elementWidth   = 80;    // width of the element you are positioning
        double x;

        if (edge == HorizontalEdge.Left)
        {
            // Position from the left edge (0 is the leftmost point)
            x = 0;
        }
        else // HorizontalEdge.Right
        {
            // Position from the right edge (containerWidth - elementWidth)
            x = containerWidth - elementWidth;
        }

        Console.WriteLine($"Using HorizontalEdge.{edge} the element X‑position is {x}");
    }
}
