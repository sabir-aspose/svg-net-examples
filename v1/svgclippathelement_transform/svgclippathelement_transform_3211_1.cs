using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class ClipPathTransformDemo
{
    static void Main()
    {
        // 1. Load an SVG that contains a <clipPath> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <clipPath> element in the document.
        //    (XPath is not required – we just walk the tree for brevity.)
        SVGClipPathElement clipPath = null;
        foreach (var node in doc.GetElementsByTagName("clipPath"))
        {
            clipPath = node as SVGClipPathElement;
            if (clipPath != null) break;
        }

        if (clipPath == null)
        {
            Console.WriteLine("No <clipPath> element found.");
            return;
        }

        // 3. Obtain the animated transform list that backs the 'transform' attribute.
        SVGAnimatedTransformList animTransform = clipPath.Transform;

        // 4. The list can be inspected – for example, print the number of transform items.
        Console.WriteLine($"Transform list contains {animTransform.BaseVal.NumberOfItems} item(s).");

        // 5. (Optional) If you want to change the transform, you work with the
        //    underlying SVGTransformList (animTransform.BaseVal). Here we add a simple
        //    translation of (20,30) – the API for creating a transform is part of
        //    SVGTransformList, which is reachable through the same object.
        var newTransform = doc.CreateSVGTransform();
        newTransform.SetTranslate(20, 30);               // translate(20,30)
        animTransform.BaseVal.AppendItem(newTransform); // add to the list

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
        Console.WriteLine("Modified SVG saved as 'sample_modified.svg'.");
    }
}
