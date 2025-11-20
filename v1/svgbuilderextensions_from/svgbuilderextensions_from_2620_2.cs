using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and the From extension

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add a circle (center 60,60, radius 20, red fill)
        var circle = new CircleBuilder()
                         .Cx(60)
                         .Cy(60)
                         .R(20)
                         .Fill("red")
                         .Build();               // builds the <circle> element
        doc.Root.AppendChild(circle);

        // 3. Create an <animate> element that animates the radius (r)
        //    – start value 20px (using From)
        //    – end value 40px (using To – not required for the question, but shown for completeness)
        //    – duration 2 seconds, repeat forever
        var animate = new AnimateBuilder()
                          .AttributeName("r")
                          .From(20, LengthType.Px)          // <-- the method we are demonstrating
                          .To(40, LengthType.Px)            // other typical animation attributes
                          .Dur("2s")
                          .RepeatCount("indefinite")
                          .Build();                         // builds the <animate> element

        // 4. Attach the animation to the circle
        circle.AppendChild(animate);

        // 5. Save the SVG file
        doc.Save("AnimatedCircle.svg");
    }
}
