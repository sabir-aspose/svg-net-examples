using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Get the root <svg> element
        var root = (SVGSVGElement)doc.RootElement;

        // 3. The Transform list derives from SVGListBase<SVGTransform>
        var transformList = root.Transform.BaseVal;   // SVGTransformList

        // 4. Read the first transform (if any)
        if (transformList.NumberOfItems > 0)
        {
            SVGTransform first = transformList[0];   // <-- Item indexer
            Console.WriteLine($"Original first transform: {first.Type}");
        }

        // 5. Replace (or add) a transform at index 0
        //    Create a new rotate(45) transform
        SVGTransform rotate = doc.CreateSVGTransform();
        rotate.SetRotate(45, 0, 0);   // rotate 45° around (0,0)

        // If the list is empty we can AppendItem, otherwise we set via the indexer
        if (transformList.NumberOfItems == 0)
            transformList.AppendItem(rotate);
        else
            transformList[0] = rotate;   // <-- Item indexer used for assignment

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
