using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Filters;   // contains the filter‑primitive builders
using Aspose.Svg.Builder.Filters.Enums; // ChannelSelector lives here

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Add a <filter> element to the document.
        var filter = svgDoc.Root.AddFilter(filterBuilder =>
        {
            // 3. Inside the filter, add an <feDisplacementMap> primitive.
            filterBuilder.AddFeDisplacementMap(feBuilder =>
            {
                // 4. Choose the source channels.
                // (The builder exposes properties named XChannelSelector and YChannelSelector.)
                feBuilder.XChannelSelector = ChannelSelector.R; // use Red channel for X‑offset
                feBuilder.YChannelSelector = ChannelSelector.G; // use Green channel for Y‑offset

                // 5. Other required attributes (example values).
                feBuilder.Scale = 20;          // displacement amount
                feBuilder.In = "SourceGraphic";
                feBuilder.In2 = "SourceAlpha";
            });
        });

        // 6. Apply the filter to a rectangle (just to have something visible).
        svgDoc.Root.AddRect(rectBuilder =>
        {
            rectBuilder.X = 10;
            rectBuilder.Y = 10;
            rectBuilder.Width = 200;
            rectBuilder.Height = 100;
            rectBuilder.Fill = "lightblue";
            rectBuilder.Filter = $"url(#{filter.Id})"; // reference the filter by its id
        });

        // 7. Save the SVG.
        svgDoc.Save("filter-with-channelselector.svg");
    }
}
