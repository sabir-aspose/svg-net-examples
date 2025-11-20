using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <rect> element with the builder.
        //    SvgRectBuilder implements ISVGElementBuilder and IGlobalEventAttributeSetter.
        var rectBuilder = new SvgRectBuilder(svgDoc)
            .WithX(20)               // position X
            .WithY(20)               // position Y
            .WithWidth(150)          // width
            .WithHeight(100)         // height
            .WithFill("lightblue");  // initial fill colour

        // 3. Attach a mouse‑move handler that changes the fill colour to a random one.
        rectBuilder.OnMouseMove(
            @"function(evt) {
                  var r = Math.floor(Math.random()*256);
                  var g = Math.floor(Math.random()*256);
                  var b = Math.floor(Math.random()*256);
                  evt.target.setAttribute('fill', 'rgb(' + r + ',' + g + ',' + b + ')');
              }");

        // 4. Add the built rectangle to the document.
        rectBuilder.Build();   // creates the <rect> element and appends it to svgDoc

        // 5. Save the SVG file.
        svgDoc.Save("mousemove-example.svg");
    }
}
