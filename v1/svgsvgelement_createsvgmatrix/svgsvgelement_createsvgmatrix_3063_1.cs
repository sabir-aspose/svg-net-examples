using System;
using Aspose.Svg;                 // SVGDOM classes (SVGDocument, SVGSVGElement, etc.)
using Aspose.Svg.DataTypes;      // SVGMatrix, SVGTransform

class Program
{
    static void Main()
    {
        // Load any SVG – the document is only needed to obtain the root SVG element.
        using var doc = new SVGDocument("sample.svg");
        var root = (SVGSVGElement)doc.RootElement;

        // 1️⃣ Create a fresh identity matrix (no document tree involvement)
        SVGMatrix matrix = root.CreateSVGMatrix();

        // 2️⃣ Modify the matrix – here we build a simple scale‑by‑2 and translate (50,30)
        matrix.A = 2.0f;   // scale X
        matrix.D = 2.0f;   // scale Y
        matrix.E = 50.0f;  // translate X
        matrix.F = 30.0f;  // translate Y

        // 3️⃣ Turn the matrix into an SVGTransform object
        SVGTransform transform = root.CreateSVGTransformFromMatrix(matrix);

        // 4️⃣ Apply the transform to a target element (e.g., the first <rect> in the SVG)
        var rect = doc.GetElementsByTagName("rect")[0];
        rect.SetAttribute("transform", transform.Value);

        // 5️⃣ Show the resulting matrix string (for debugging)
        Console.WriteLine("Resulting matrix: " + matrix.ToString());

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
