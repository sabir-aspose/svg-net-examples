using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;   // contains SVGAnimatedTransformList, SVGTransformList, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (inline string for brevity)
        const string svgContent = @"
        <svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
            <rect id='myRect' x='20' y='20' width='100' height='100'
                  fill='orange' transform='rotate(30 70 70)'/>
        </svg>";
        using var document = new SVGDocument();
        document.LoadSvg(svgContent);

        // 2. Get the <rect> element by its id
        var rect = (SVGRectElement)document.GetElementById("myRect");

        // 3. Access the animated transform list (concrete subclass of SVGAnimatedValue<T>)
        SVGAnimatedTransformList animatedTransform = rect.Transform;

        // 4. Read the base (original) transform list
        SVGTransformList baseList = animatedTransform.BaseVal;
        Console.WriteLine("Base transform list: " + baseList.ToString());

        // 5. Read the current animated value (same as base because no animation is running)
        SVGTransformList animList = animatedTransform.AnimVal;
        Console.WriteLine("Animated transform list: " + animList.ToString());

        // 6. (Optional) Change the base value – this would affect the element when no animation is active
        // Example: replace with a simple translation
        animatedTransform.BaseVal = new SVGTransformList();
        animatedTransform.BaseVal.Translate(50, 0);
        Console.WriteLine("New base transform list: " + animatedTransform.BaseVal.ToString());

        // 7. Clean‑up
        document.Dispose();
    }
}
