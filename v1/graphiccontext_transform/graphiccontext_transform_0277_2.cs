using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG (a red circle, 50 px radius)
        var svgDoc = new SvgDocument();
        svgDoc.RootElement = svgDoc.CreateElement("svg");
        svgDoc.RootElement.SetAttribute("width", "200");
        svgDoc.RootElement.SetAttribute("height", "200");
        var circle = svgDoc.CreateElement("circle");
        circle.SetAttribute("cx", "100");
        circle.SetAttribute("cy", "100");
        circle.SetAttribute("r", "50");
        circle.SetAttribute("fill", "red");
        svgDoc.RootElement.AppendChild(circle);

        // 2. Create an ImageDevice (PNG output) and obtain its graphic context
        using (var device = new ImageDevice("output.png"))
        {
            // The device creates its own GraphicContext internally.
            // We can get it via the protected property, but for this demo we
            // create a fresh one and assign it to the device.
            var gc = new GraphicContext();

            // 3. Build a scaling matrix (2× in both directions)
            //    Aspose.Svg provides a concrete Matrix class that implements IMatrix.
            var scale = new Matrix();          // implements IMatrix
            scale.Scale(2.0f, 2.0f);            // double size

            // 4. Apply the transform to the graphic context
            gc.Transform(scale);

            // 5. Render the SVG using the transformed context
            device.Render(svgDoc, gc);
        }

        Console.WriteLine("Rendered image saved as output.png");
    }
}
