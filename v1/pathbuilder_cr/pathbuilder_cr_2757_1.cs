using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a PathBuilder and start a new sub‑path at (10,10)
        var pb = new PathBuilder()
                     .M(10, 10)               // absolute MoveTo
                     // 2️⃣ Add a relative cubic‑bezier curve:
                     //    control‑point1 = (20, 0)  → (30,10)
                     //    control‑point2 = (0, 20) → (30,30)
                     //    end point       = (20,20)→ (50,30)
                     .Cr(20, 0, 0, 20, 20, 20);

        // 3️⃣ Build the path data string
        string d = pb.Build();   // d = "M10 10c20 0 0 20 20 20"

        // 4️⃣ Create an SVG document and add the path
        var doc = new SvgDocument();
        var path = new SvgPath(d);
        path.Fill = new SvgPaint("none");
        path.Stroke = new SvgPaint("black");
        doc.Root.Children.Add(path);

        // 5️⃣ Save the SVG (optional)
        doc.Save("cubic-bezier.svg");
    }
}
