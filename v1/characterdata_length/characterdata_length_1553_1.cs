using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // contains CharacterData‑derived classes

class Program
{
    static void Main()
    {
        // Create a text element and give it some content.
        // The string contains a BMP character ('H') and a non‑BMP character (emoji 🌍).
        var text = new SvgTextElement();
        text.Data = "H🌍";

        // Length reports the number of UTF‑16 code units.
        // 'H' = 1 unit, '🌍' = 2 units (surrogate pair) → total = 3.
        int length = text.Length;
        Console.WriteLine($"UTF‑16 length: {length}");   // prints 3

        // Demonstrate that SubstringData works with the same unit count.
        // Take the first two units – they correspond to "H" and the first half of the surrogate pair.
        string part = text.SubstringData(0, 2);
        Console.WriteLine($"First 2 units: \"{part}\""); // prints "H�"
    }
}
