using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Load an existing SVG document (or create a new one)
        var document = new SvgDocument("input.svg");

        // Get the root <svg> element – this is where we will add a transformation
        var root = document.RootElement;

        // Create a TransformBuilder and configure it based on the desired type
        var builder = new TransformBuilder();

        // Example: apply a rotation of 45 degrees around (100,100)
        // The TransformBuilder method that accepts a TransformationType is not shown
        // in the extracted docs, but the enum value is used like this:
        builder.SetTransformation(
            TransformationType.Rotate,   // enum tells the builder we want a rotation
            45.0,                        // angle in degrees
            100.0, 100.0);               // pivot point (cx, cy)

        // Attach the built transform to the root element
        root.Transform = builder.Build();

        // Save the modified SVG
        document.Save("output.svg");
    }
}
