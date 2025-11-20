using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG types
using Aspose.Svg.Builder;            // builder extensions

// Create a new SVG document builder
var docBuilder = new SVGDocumentBuilder();

// Add a filter that contains an <feFlood> element.
// Inside the lambda we set the flood colour and the flood opacity.
docBuilder.AddFeFlood(
    // optional parameters are omitted for brevity
    flood => flood
                .FloodColor(Color.Crimson)   // sets flood‑color
                .FloodOpacity(0.4)           // sets flood‑opacity (40 % opaque)
);

// At this point the builder contains:
// <filter>
//   <feFlood flood-color="crimson" flood-opacity="0.4"/>
// </filter>
//
// (Saving the document is outside the scope of the retrieved API
//  – you would normally call docBuilder.Build() or similar.)
