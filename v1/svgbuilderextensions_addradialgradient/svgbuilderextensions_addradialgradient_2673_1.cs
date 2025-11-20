using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc   = new SVGDocument();
        var root  = doc.RootElement;               // ISVGElementBuilder

        // 2️⃣ Add a radial gradient definition
        root.AddRadialGradient(
            cx: 0.5,               // centre X (relative to bounding box)
            cy: 0.5,               // centre Y
            r: 0.5,                // radius
            fx: 0.5,               // focal point X
            fy: 0.5,               // focal point Y
            gradientUnits: CoordinateUnits.ObjectBoundingBox,
            spreadMethod:  SpreadMethod.Pad,
            id: "myGrad",          // id to be referenced later
            extend: grad =>        // configure the <radialGradient> element
            {
                // Add two colour stops (offset 0 → red, offset 1 → blue)
                grad.AddStop(offset: 0.0, stopColor: "red");
                grad.AddStop(offset: 1.0, stopColor: "blue");
            });

        // 3️⃣ Use the gradient as a fill for a circle
        root.AddCircle(
            cx: 100, cy: 100, r: 80,
            fill: "url(#myGrad)");   // reference the gradient by its id

        // 4️⃣ Save the SVG file
        doc.Save("radialGradient.svg", new SVGSaveOptions());
    }
}
