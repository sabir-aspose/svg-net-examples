using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // contains SVGViewElement

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG document that contains a <view> element.
        using (var document = new SVGDocument("sample.svg"))
        {
            // 2. Locate the first <view> element.
            //    GetElementsByTagName returns a live NodeList.
            var viewNodes = document.GetElementsByTagName("view");
            if (viewNodes.Length == 0)
            {
                Console.WriteLine("No <view> element found.");
                return;
            }

            // 3. Cast the node to SVGViewElement.
            var viewElement = viewNodes[0] as SVGViewElement;
            if (viewElement == null)
            {
                Console.WriteLine("The node is not an SVGViewElement.");
                return;
            }

            // 4. Read the viewTarget list (IDs of elements the view applies to).
            SVGStringList targets = viewElement.ViewTarget;
            Console.WriteLine("viewTarget list (count = {0}):", targets.Length);
            for (int i = 0; i < targets.Length; i++)
                Console.WriteLine($"  - {targets[i]}");

            // 5. Show a few generic DOM properties.
            Console.WriteLine($"Attributes count   : {viewElement.Attributes?.Length ?? 0}");
            Console.WriteLine($"Child element count: {viewElement.ChildElementCount}");
            Console.WriteLine($"Base URI           : {viewElement.BaseURI}");

            // (Optional) – you could modify the viewTarget list here if needed.
            // Example: targets.Append("newTargetId");   // only if SVGStringList supports Append.

            // 6. Save the (unchanged) SVG back to disk.
            document.Save("sample_out.svg");
        }
    }
}
