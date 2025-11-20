using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load any SVG (the document is only needed to obtain the drawing factory)
        var svgDoc = new SVGDocument("input.svg");

        // The factory that creates drawing‑related objects
        IDrawingFactory factory = svgDoc.DrawingFactory;

        // 1️⃣ Create an identity matrix
        IMatrix identity = factory.CreateMatrix();

        // 2️⃣ Change the matrix – here we make a simple scaling matrix (2× on X and Y)
        identity.M11 = 2f;   // scale X
        identity.M22 = 2f;   // scale Y

        // 3️⃣ Clone the matrix using CreateMatrix(IMatrix)
        IMatrix clone = factory.CreateMatrix(identity);

        // 4️⃣ Show that the clone has the same values but is a separate object
        Console.WriteLine($"Clone.IsIdentity : {clone.IsIdentity}");   // false
        Console.WriteLine($"Clone.M11        : {clone.M11}");          // 2
        Console.WriteLine($"Clone.M22        : {clone.M22}");          // 2

        // (Optional) Save the document – the matrix can be assigned to an element’s Transform
        // svgDoc.Save("output.svg");
    }
}
