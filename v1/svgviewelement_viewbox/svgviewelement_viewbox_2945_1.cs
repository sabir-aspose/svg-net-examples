using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <view> element.
        //    (Replace the path with your own file.)
        var doc = new SVGDocument("sample-with-view.svg");

        // 2. Find the first <view> element.
        //    SVGDocument implements INodeList, so we can query by tag name.
        var viewNode = doc.GetElementsByTagName("view")[0] as SVGViewElement;
        if (viewNode == null)
        {
            Console.WriteLine("No <view> element found.");
            return;
        }

        // 3. Access the ViewBox property – it returns an SVGAnimatedRect.
        SVGAnimatedRect viewBox = viewNode.ViewBox;

        // 4. The animated rect has a BaseVal (the static value) that holds
        //    the four numbers of the viewBox.  We can read them like this:
        var rect = viewBox.BaseVal;   // SVGRect

        Console.WriteLine("viewBox values:");
        Console.WriteLine($"  minX   = {rect.X}");
        Console.WriteLine($"  minY   = {rect.Y}");
        Console.WriteLine($"  width  = {rect.Width}");
        Console.WriteLine($"  height = {rect.Height}");
    }
}
