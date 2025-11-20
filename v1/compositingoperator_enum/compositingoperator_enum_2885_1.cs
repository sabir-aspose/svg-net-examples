using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a mask builder.
        var maskBuilder = new MaskBuilder();

        // 2️⃣ Choose the compositing rule – here we add the mask colours to the target.
        maskBuilder.CompositingOperator = CompositingOperator.Add;

        // 3️⃣ Define the mask graphics (a simple rectangle in this case).
        maskBuilder.AddRectangle(
            x: 0, y: 0, width: 200, height: 200,
            fill: "#80FF0000");   // semi‑transparent red

        // 4️⃣ Build the mask and obtain the <mask> element.
        var mask = maskBuilder.Build();

        // 5️⃣ Apply the mask to a shape in an SVG document.
        var doc = new SvgDocument();
        var rect = doc.CreateRectangle(0, 0, 200, 200);
        rect.Fill = "#FF0000";
        rect.Mask = mask;               // <-- mask uses the selected CompositingOperator
        doc.Root.AppendChild(rect);

        // 6️⃣ Save the result.
        doc.Save("masked-output.svg");
    }
}
