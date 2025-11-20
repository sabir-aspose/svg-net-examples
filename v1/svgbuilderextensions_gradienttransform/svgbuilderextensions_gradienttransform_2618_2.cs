using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svg = new SvgDocument();

        // Add a linear gradient and rotate it 45°
        svg.Root()
           .AddLinearGradient(
               // start (x1,y1) and end (x2,y2) positions – using objectBoundingBox units
               0, 0,          // x1, y1
               0, 1,          // x2, y2
               CoordinateUnits.ObjectBoundingBox,   // gradientUnits
               SpreadMethod.Pad,                     // spreadMethod
               "myGrad",          // id of the gradient
               null,              // optional href (none here)
               linear =>          // configure the stops
               {
                   linear.Stop(0,   "red");   // offset 0 → red
                   linear.Stop(1,   "blue");  // offset 1 → blue
               })
           // Apply a transform to the gradient itself
           .GradientTransform(t => t.Rotate(45));   // rotate 45 degrees around (0,0)

        // (Optional) Save the SVG to a file – uncomment if you want to write it out
        // svg.Save("gradient.svg");
    }
}
