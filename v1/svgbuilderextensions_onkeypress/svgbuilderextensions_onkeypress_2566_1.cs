using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // fluent‑builder extensions

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new Document();

        // Build a <rect> element and attach an onkeypress handler
        var rectBuilder = doc.RootElement
            .AddRectangle()
            .WithX(20).WithY(20)
            .WithWidth(200).WithHeight(100)
            .WithFill("lightblue")
            // JavaScript alert will run when a key is pressed while the rect has focus
            .OnKeyPress("function(evt){ alert('Key pressed: ' + evt.key); }");

        // Save the SVG (optional – just to see the result)
        doc.Save("output.svg");
    }
}
