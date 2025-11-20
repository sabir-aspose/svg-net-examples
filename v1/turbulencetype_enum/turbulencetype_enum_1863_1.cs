using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        var doc = new SVGDocument();

        // Build a filter that contains an feTurbulence primitive
        doc.Root
           .AddFilter("myFilter", filter =>               // <filter id="myFilter">
               filter.AddFeTurbulence(turb =>            //   <feTurbulence … />
                     turb.Type(TurbulenceType.FractalNoise)   // type="fractalNoise"
                         .BaseFrequency(0.05)                // baseFrequency="0.05"
                         .NumOctaves(3)                       // numOctaves="3"
                         .Seed(42) );                         // seed="42"
           );

        // Apply the filter to a simple rectangle so we can see the effect
        doc.Root
           .AddRect(0, 0, 200, 200, rect => 
               rect.Fill("url(#myFilter)"));               // fill="url(#myFilter)"

        // Save the SVG file
        doc.Save("turbulence_example.svg");
    }
}
