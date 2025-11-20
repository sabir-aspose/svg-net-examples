using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.Filter;
using Aspose.Svg.Dom.Svg.Filter.Primitive;
using Aspose.Svg.Dom.Svg.Filter.Primitive.Flood;   // for OneOf helpers
using Aspose.Svg.Dom.Svg.Filter.Primitive.Image;   // for OneOf helpers
using Aspose.Svg.Dom.Svg.Filter.Primitive.Composite; // for OneOf helpers

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new SVG document
        var doc = new SVGDocument();

        // 2️⃣ Build a filter that contains an <feImage>
        var filter = doc.RootElement
            .AddFilter("myFilter", filterBuilder =>               // create <filter id="myFilter">
                filterBuilder.AddFeImage(
                    href: "https://example.com/pattern.png",      // external image URL
                    x: 0,                                         // x = 0
                    y: 0,                                         // y = 0
                    width: 200,                                   // width = 200px
                    height: 200,                                  // height = 200px
                    result: "img",                                // name for later use
                    preserveAspectRatio: "none",
                    filterUnits: null,
                    configure: null)                               // no extra configuration
                .AddFeComposite(                                 // combine the image with the source graphic
                    operator: CompositeOperator.Over,
                    in1: "SourceGraphic",
                    in2: "img",
                    result: "final")
                .AddFeBlend(                                     // optional: blend result onto the shape
                    mode: BlendMode.Normal,
                    in1: "SourceGraphic",
                    in2: "final",
                    result: "blended")
                .AddFeMerge(                                     // output the merged result
                    mergeNode => mergeNode.AddFeMergeNode("blended"))
                .SetResult("blended"));                         // <filter> result attribute

        // 3️⃣ Draw a rectangle that uses the filter
        doc.RootElement.AddRect(
            x: 0, y: 0, width: 200, height: 200,
            rectBuilder => rectBuilder
                .Fill("lightgray")
                .Filter($"url(#{filter.Id})"));   // apply the filter

        // 4️⃣ Save the SVG
        doc.Save("feImageFilter.svg");
    }
}
