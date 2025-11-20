using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // CSSValueList lives here

class Program
{
    static void Main()
    {
        // 1. Create a CSSValueList that represents a list of font families
        var fontList = new CSSValueList();

        // 2. Set the list using the CSSText string (comma‑separated values)
        fontList.CSSText = "\"Arial\", \"Helvetica\", sans-serif";

        // 3. Read back the string – this is the computed CSS text
        Console.WriteLine("Computed CSS text: " + fontList.CSSText);

        // 4. Optionally inspect individual items
        for (int i = 0; i < fontList.Length; i++)
        {
            Console.WriteLine($"Item {i}: {fontList[i].CSSText}");
        }
    }
}
