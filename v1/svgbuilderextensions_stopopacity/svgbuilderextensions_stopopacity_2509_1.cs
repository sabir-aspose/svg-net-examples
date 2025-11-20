using System.Drawing;               // for Color
using Aspose.Svg;                    // core SVG types
using Aspose.Svg.Builder;            // builder extensions

// Create a new SVG document
var svg = new SvgDocument();

// Build a linear gradient definition with two stops
svg.Root
   .AddLinearGradient("myGrad", 0, 0, 200, 0, g =>
   {
       // First stop – fully opaque red
       g.AddStop(0.0, s => s
               .StopColor(Color.Red)          // set stop‑color
               .StopOpacity(1.0));            // set stop‑opacity

       // Second stop – 30 % opaque red
       g.AddStop(1.0, s => s
               .StopColor(Color.Red)
               .StopOpacity(0.3));
   });

// Use the gradient on a rectangle so we can see the effect
svg.Root
   .AddRectangle(0, 0, 200, 100, r => r
       .Fill("url(#myGrad)"));   // reference the gradient by its id

// Save the SVG file
svg.Save("GradientWithOpacity.svg");
