using System.Drawing;               // for System.Drawing.Color
using Aspose.Svg;                    // core SVG types
using Aspose.Svg.Builder;           // PaintBuilder lives here

class PaintBuilderDemo
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SvgDocument();
        var rect = new SvgRectangle
        {
            X = 10, Y = 10, Width = 80, Height = 40
        };
        doc.RootChildren.Add(rect);

        // 2. Build a solid‑color paint value (red).
        string redPaint = new PaintBuilder()
                            .Color(Color.Red)   // set colour
                            .Build();           // → "rgb(255,0,0)"

        // 3. Apply the paint to the rectangle’s fill attribute.
        rect.Fill = redPaint;

        // 4. (Optional) Use other paint types:
        //    a) context‑fill
        //    string ctxFill = new PaintBuilder().ContextFill().Build();
        //    b) none
        //    string none = new PaintBuilder().None().Build();
        //    c) paint‑server with fallback colour
        //    string gradient = new PaintBuilder()
        //                        .PaintServerId("myGradient", Color.Blue)
        //                        .Build();

        // 5. Save the SVG.
        doc.Save("output.svg");
    }
}
