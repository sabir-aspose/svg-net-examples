using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build the root <svg> element
        doc.RootElement
            // Add a simple rectangle so we have something to animate
            .AddRect(rect =>
            {
                rect.X = 10;
                rect.Y = 10;
                rect.Width = 100;
                rect.Height = 50;
                rect.Fill = "blue";
            })
            // 3. Add a <set> element that changes the rectangle's fill colour
            .AddSet(set =>
            {
                // The following properties are part of SVGSetElementBuilder
                // (they are the standard attributes of the <set> element).
                set.AttributeName = "fill";   // which attribute to change
                set.To = "red";               // value to set
                set.Begin = "2s";             // when the change occurs
                set.Dur = "0s";               // duration – 0 means an instantaneous set
            });

        // 4. Save the SVG to a file
        doc.Save("SetElementExample.svg");
    }
}
