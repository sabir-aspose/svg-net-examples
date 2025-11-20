using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a rectangle (width=100, height=100, red fill).
        var rect = new RectBuilder()
                       .SetX(0)
                       .SetY(0)
                       .SetWidth(100)
                       .SetHeight(100)
                       .SetFill("red")
                       .Build();

        // 3. Build an <animate> element that changes the fill colour.
        //    The duration is set using the Dur enum.
        var animate = new AnimateBuilder()
                          .SetAttributeName("fill")
                          .SetFrom("red")
                          .SetTo("blue")
                          .SetDur(Dur.Indefinite)   // ← use the enum here
                          .SetRepeatCount("indefinite")
                          .Build();

        // 4. Assemble the SVG tree.
        rect.AppendChild(animate);
        doc.Root.AppendChild(rect);

        // 5. Save the SVG to a file.
        doc.Save("indefinite-animation.svg");
        Console.WriteLine("SVG with indefinite animation created.");
    }
}
