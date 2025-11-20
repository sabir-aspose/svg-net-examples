using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageDevice

class Program
{
    static void Main()
    {
        // 1. Load an empty SVG (or any existing one)
        var svgDoc = new SVGDocument();

        // 2. Create a raster rendering device (PNG, 200x200)
        using var device = new ImageDevice(new ImageDeviceOptions
        {
            Width = 200,
            Height = 200,
            ImageFormat = ImageDeviceOptions.ImageFormatEnum.Png
        });

        // 3. Begin a new path
        device.BeginPath();

        // Move to the start point (10, 150)
        device.MoveTo(new PointF(10, 150));

        // 4. Append a cubic Bézier curve:
        //    control points (50, 10) and (150, 10), end point (190, 150)
        device.CubicBezierTo(
            new PointF(50, 10),   // pt1 – first control point
            new PointF(150, 10),  // pt2 – second control point
            new PointF(190, 150)  // pt3 – end point
        );

        // 5. Close the path and stroke it
        device.ClosePath();
        device.Stroke();

        // 6. Save the rendered image
        device.Save("cubic-bezier.png");
    }
}
