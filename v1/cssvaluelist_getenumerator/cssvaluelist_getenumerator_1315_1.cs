using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load a simple SVG that contains a list‑type property
        // (e.g., stroke‑dasharray="5 3 2")
        var doc = new SVGDocument("sample.svg");

        // Get the style declaration of the first <path> element
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];
        ICSSStyleDeclaration style = path.Style;

        // Retrieve the CSS value for the property that returns a list
        CSSValue value = style.GetPropertyCSSValue("stroke-dasharray");

        // The value is a CSSValueList – cast it
        var list = value as CSSValueList;
        if (list == null) return;

        // 1️⃣ Using the enumerator explicitly
        IEnumerator<CSSValue> enumerator = list.GetEnumerator();
        Console.WriteLine("Values via explicit enumerator:");
        while (enumerator.MoveNext())
        {
            Console.WriteLine($"  - {enumerator.Current.CSSText}");
        }

        // 2️⃣ Using foreach (which internally calls GetEnumerator)
        Console.WriteLine("\nValues via foreach:");
        foreach (CSSValue item in list)
        {
            Console.WriteLine($"  - {item.CSSText}");
        }

        // Optional: show the number of items
        Console.WriteLine($"\nList length: {list.Length}");
    }
}
