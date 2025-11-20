using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG types
using Aspose.Svg.Builder;            // builder extensions

// Create an empty SVG document
var doc = new SVGDocument();

// Build the SVG content
doc.RootElementBuilder()
   .AddSvg(svg =>                     // <svg> element
   {
       // Add a simple rectangular path
       svg.AddPath(
           d: "M10 10 H 190 V 190 H 10 Z",   // path data (move + lines)
           fill: Color.LightCoral,           // fill colour (optional)
           stroke: Color.DarkRed,            // stroke colour (optional)
           strokeWidth: "4",                 // stroke width (optional)
           configure: path =>                // further configuration (optional)
           {
               // Example: add a custom style attribute
               path.AddStyle(s => s.Set("stroke-linejoin", "round"));
           });
   });

// Save the generated SVG
doc.Save("SimplePath.svg");
