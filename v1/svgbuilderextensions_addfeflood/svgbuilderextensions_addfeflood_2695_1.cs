using System.Drawing;               // for Color
using Aspose.Svg;
using Aspose.Svg.Builder;           // fluent‑API extensions

// 1. Create an empty SVG document.
var svgDoc = new SVGDocument();

// 2. Build the SVG content with the fluent builder.
svgDoc.RootElement
    // <defs> – container for definitions (filters, gradients, …)
    .AddDefs(defs => defs
        // <filter id="myFlood">
        .AddFilter(filter => filter
            // <feFlood flood-color="steelblue" flood-opacity="0.6" result="flood"/>
            .AddFeFlood(
                floodColor: Color.SteelBlue,
                floodOpacity: 0.6,
                result: "flood")
            // (you could add more primitives here, e.g. feComposite)
        ))
    // <rect … fill="url(#myFlood)"/>
    .AddRect(rect => rect
        .X(20).Y(20)
        .Width(200).Height(100)
        .Fill("url(#myFlood)"));   // apply the filter to the rectangle

// 3. Save the SVG (optional – just to see the result).
svgDoc.Save("FeFloodExample.svg");
