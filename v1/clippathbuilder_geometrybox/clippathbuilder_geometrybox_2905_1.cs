using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a ClipPathBuilder.
        var clipBuilder = new ClipPathBuilder();

        // 2. Choose the geometry box you want to use.
        //    Replace GeometryBox.ContentBox with the actual enum member you need
        //    (e.g., GeometryBox.BorderBox, GeometryBox.PaddingBox, etc.).
        clipBuilder.GeometryBox(GeometryBox.ContentBox);

        // 3. Build the CSS clip‑path value.
        string clipPathValue = clipBuilder.Build();   // e.g. "clip-path: content-box;"

        // 4. Apply the value to an SVG element (illustrative – actual element creation omitted).
        //    var rect = new SvgRectElement(...);
        //    rect.Style["clip-path"] = clipPathValue;
        System.Console.WriteLine(clipPathValue);
    }
}
