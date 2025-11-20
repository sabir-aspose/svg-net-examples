using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;          // for the fluent builder (optional)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an <image> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <image> element.
        var imageElem = (SVGImageElement)doc.RootElement
                                            .GetElementsByTagName("image")[0];

        // 3. Read the current width (the base value of the animated length).
        //    The Length object can be converted to a double (value in the
        //    unit that the attribute uses, e.g., pixels).
        double currentWidth = imageElem.Width.BaseVal.Value;
        Console.WriteLine($"Original image width: {currentWidth} {imageElem.Width.BaseVal.Unit}");

        // 4. (Optional) Change the width using the fluent builder.
        //    This creates a new <image> element with a different width.
        var newImage = new SVGBuilder()
            .Image("newImage.png")
            .X(0).Y(0)
            .Width(300)          // sets width="300px"
            .Build();

        // 5. Replace the old element with the new one.
        var parent = imageElem.ParentNode;
        parent.ReplaceChild(newImage, imageElem);

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
    }
}
