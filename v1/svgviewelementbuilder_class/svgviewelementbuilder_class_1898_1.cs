using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <view> element.
        var viewBuilder = new SVGViewElementBuilder()
            // Example of attribute setters that exist on the builder:
            // .ViewTarget("myView")                // sets the 'viewTarget' attribute
            // .ViewBox("0 0 200 200")              // sets the 'viewBox' attribute
            // .PreserveAspectRatio("xMidYMid meet")
            // (the exact method names follow the IViewTargetAttributeSetter etc.)

            // 3. Build the element and add it to the document’s root.
            .Build(doc);   // Build returns an SVGViewElement that is automatically attached
                           // to the supplied document.

        // 4. Save the SVG file (the <view> element is now part of the document).
        doc.Save("output.svg");
        Console.WriteLine("SVG with <view> element created.");
    }
}
