using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Collections;   // SVGListBase<T> lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <g> element (any element that can have a transform list)
        var group = (SvgGElement)doc.RootElement.GetElementsByTagName("g")[0];

        // 3. Get the transform list – it derives from SVGListBase<SvgTransform>
        SvgTransformList transforms = group.Transform.AnimVal;

        // 4. Show current number of transforms
        Console.WriteLine($"Before: {transforms.NumberOfItems} transform(s)");

        // 5. Create a new translate transform
        var newTransform = new SvgTransform(SvgTransformType.Translate, 50, 0);

        // 6. Insert the new transform before the first existing one (index = 0)
        //    If the list is empty, the method will simply append the item.
        transforms.InsertItemBefore(newTransform, 0);

        // 7. Verify the insertion
        Console.WriteLine($"After: {transforms.NumberOfItems} transform(s)");
        Console.WriteLine("First transform after insertion:");
        Console.WriteLine(transforms.GetItem(0).Value);   // prints "translate(50,0)"

        // 8. Save the modified SVG (optional)
        doc.Save("output.svg");
    }
}
