using System;
using Aspose.Svg;                     // Root namespace
using Aspose.Svg.DataTypes;           // SVG data‑type classes

class Program
{
    static void Main()
    {
        // 1. Create an empty list of SVG transforms.
        SVGTransformList transformList = new SVGTransformList();

        // (In a real scenario you would add transforms here,
        // e.g., transformList.Add(new SVGTransform(...));)

        // 2. Convert the list to its textual representation.
        string txt = transformList.ToString();

        // 3. Output the result.
        Console.WriteLine("SVGTransformList content: " + txt);
    }
}
