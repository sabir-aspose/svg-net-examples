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

        // 2. Find the first graphics element (a <rect> in this case)
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SVGGraphicsElement;
        if (rect == null) return;

        // 3. Get the animated transform list that represents the 'transform' attribute
        SVGAnimatedTransformList animList = rect.Transform;

        // 4. Inspect the current CTM (combined transformation matrix)
        SVGMatrix ctm = rect.GetCTM();
        Console.WriteLine($"Current CTM: a={ctm.A}, b={ctm.B}, c={ctm.C}, d={ctm.D}, e={ctm.E}, f={ctm.F}");

        // 5. (Optional) Replace the first transform with a simple translate(50,30)
        //    – we create a new SVGTransform, set its type and matrix, then assign it.
        SVGTransform translate = doc.CreateSVGTransform();
        translate.Type = SVGTransform.SVG_TRANSFORM_TRANSLATE;   // translate
        translate.Matrix.E = 50;   // tx
        translate.Matrix.F = 30;   // ty

        // 6. Put the new transform into the animated list (baseVal replaces the whole list)
        animList.BaseVal.Clear();          // remove existing items
        animList.BaseVal.AppendItem(translate); // add the new translate

        // 7. Verify the change
        SVGMatrix newCtm = rect.GetCTM();
        Console.WriteLine($"New CTM after translate: a={newCtm.A}, b={newCtm.B}, c={newCtm.C}, d={newCtm.D}, e={newCtm.E}, f={newCtm.F}");

        // 8. Save the modified SVG (if needed)
        doc.Save("sample_modified.svg");
    }
}
