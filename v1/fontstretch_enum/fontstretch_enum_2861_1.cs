using System;
using Aspose.Svg.Builder;   // FontStretch lives in this namespace

class Program
{
    static void Main()
    {
        // Choose a stretch level for the text you will create later.
        FontStretch stretch = FontStretch.UltraCondensed;

        // Show the selected enum value (in a real scenario you would pass it
        // to a text‑style builder, e.g. TextStyleBuilder.FontStretch = stretch).
        Console.WriteLine($"Selected font‑stretch: {stretch}");

        // Example of switching behaviour based on the enum (optional).
        switch (stretch)
        {
            case FontStretch.Normal:
                Console.WriteLine("Using the normal font width.");
                break;
            case FontStretch.UltraCondensed:
                Console.WriteLine("Applying the most condensed width.");
                break;
            case FontStretch.UltraExpanded:
                Console.WriteLine("Applying the most expanded width.");
                break;
            default:
                Console.WriteLine("Using a custom stretch level.");
                break;
        }
    }
}
