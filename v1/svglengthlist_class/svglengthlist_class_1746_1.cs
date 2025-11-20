using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLength, SVGLengthList

class Program
{
    static void Main()
    {
        // Create an empty SVGLengthList
        SVGLengthList lengths = new SVGLengthList();

        // Create a few SVGLength objects (default unit = user units)
        SVGLength len1 = new SVGLength(); len1.Value = 10;   // 10
        SVGLength len2 = new SVGLength(); len2.Value = 25;   // 25
        SVGLength len3 = new SVGLength(); len3.Value = 50;   // 50

        // Append lengths to the list
        lengths.AppendItem(len1);
        lengths.AppendItem(len2);
        lengths.AppendItem(len3);

        // Insert a length at position 1 (between len1 and len2)
        SVGLength extra = new SVGLength(); extra.Value = 15;
        lengths.InsertItemBefore(extra, 1);

        // Replace the last item (index 3) with a new value
        SVGLength replacement = new SVGLength(); replacement.Value = 75;
        lengths.ReplaceItem(replacement, 3);

        // Iterate and print each length value
        for (ulong i = 0; i < lengths.NumberOfItems; i++)
        {
            Console.WriteLine($"Item {i}: {lengths.GetItem(i).Value}");
        }

        // One‑line string representation of the whole list
        Console.WriteLine("List as string: " + lengths.ToString());

        // Clean up unmanaged resources
        lengths.Dispose();
    }
}
