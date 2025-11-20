using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the Cursor enum

class Program
{
    static void Main()
    {
        // Choose a cursor style from the enumeration
        Cursor hoverCursor = Cursor.Pointer;   // hand pointer – typical for links/buttons

        // Example of passing the enum value to a hypothetical builder method.
        // The real Aspose.SVG builder has overloads that accept a Cursor enum,
        // e.g., SetCursor(Cursor cursor) on an element builder.
        // Here we only demonstrate the enum usage; replace with the actual API call you need.
        Console.WriteLine($"Selected cursor style: {hoverCursor}");
    }
}
