using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG document (any file that contains an element with a “transform” attribute)
        var doc = new SVGDocument("sample.svg");

        // Grab the first element that supports a transform – e.g. a <rect>
        // (the DOM API is part of Aspose.SVG, but we only use the members of SVGAnimatedTransformList)
        var rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // The Transform property is an SVGAnimatedTransformList
        SVGAnimatedTransformList animatedTransform = rect.Transform;

        // BaseVal – the static list of transforms defined in the file
        var baseList = animatedTransform.BaseVal;

        // AnimVal – the list that would be used while an animation is active
        var animList = animatedTransform.AnimVal;

        // Show the values
        Console.WriteLine("Base transform list   : " + baseList.ToString());
        Console.WriteLine("Animated transform list: " + animList.ToString());

        // Clean‑up
        doc.Dispose();
    }
}
