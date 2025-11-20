using System.Drawing;               // for Color
using Aspose.Svg;                   // core SVG types
using Aspose.Svg.Builder;           // builder extensions

// Create a document builder (provided by Aspose.Svg)
var docBuilder = new SVGDocumentBuilder();

// Build the SVG tree
docBuilder.AddSvg(svg =>
{
    // Add a single ellipse:
    //   centre (50,50), radii 40 (rx) and 20 (ry),
    //   filled green, black stroke, 3‑pixel stroke width.
    svg.AddEllipse(
        cx: 50,                     // centre X
        cy: 50,                     // centre Y
        rx: 40,                     // radius X
        ry: 20,                     // radius Y
        fill: Color.Green,          // fill colour
        stroke: Color.Black,        // stroke colour
        strokeWidth: "3",           // stroke‑width attribute
        configure: e => { });       // no extra configuration
});

// Finish the document and save it
var svgDocument = docBuilder.Build();   // creates an SVGDocument
svgDocument.Save("ellipse.svg");
