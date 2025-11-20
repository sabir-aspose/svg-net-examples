using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        var doc = new SVGDocument();

        // 2️⃣ Build a <filter> element.
        var filterBuilder = new SVGFilterElementBuilder();
        filterBuilder.Id = "myFilter";

        // 3️⃣ Build the <feComposite> primitive.
        var compositeBuilder = new SVGFECompositeElementBuilder();

        // The following line would set the horizontal offset if the X property exists.
        // compositeBuilder.X = new SVGAnimatedLength(10, SVGLengthUnit.UserSpaceOnUse);
        // (The exact type of the property is not documented in the provided context.)

        // 4️⃣ Add the <feComposite> to the filter.
        filterBuilder.AppendChild(compositeBuilder);

        // 5️⃣ Append the filter to the SVG root.
        doc.RootElement.AppendChild(filterBuilder);

        // 6️⃣ Create a rectangle that uses the filter.
        var rectBuilder = new SVGRectElementBuilder();
        rectBuilder.X = 20;
        rectBuilder.Y = 20;
        rectBuilder.Width = 200;
        rectBuilder.Height = 100;
        rectBuilder.Fill = "orange";
        rectBuilder.SetAttribute("filter", "url(#myFilter)");

        doc.RootElement.AppendChild(rectBuilder);

        // 7️⃣ Save the SVG.
        doc.Save("output.svg");
        Console.WriteLine("SVG with <feComposite> filter saved as output.svg");
    }
}
