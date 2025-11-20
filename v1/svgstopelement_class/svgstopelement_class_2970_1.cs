using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a linear gradient element.
        var linearGrad = new SVGLinearGradientElementBuilder()
                            .SetId("grad1")
                            .SetX1("0%")
                            .SetY1("0%")
                            .SetX2("100%")
                            .SetY2("0%")
                            .Build();

        // 3. Create the first <stop> (offset = 0%, colour = red).
        var stop1 = new SVGStopElementBuilder()
                        .SetOffset("0%")
                        .SetStopColor("red")
                        .Build();               // returns SVGStopElement

        // 4. Create the second <stop> (offset = 100%, colour = blue).
        var stop2 = new SVGStopElementBuilder()
                        .SetOffset("100%")
                        .SetStopColor("blue")
                        .Build();

        // 5. Append the stops to the gradient.
        linearGrad.AppendChild(stop1);
        linearGrad.AppendChild(stop2);

        // 6. Append the gradient to the <defs> section of the document.
        var defs = new SVGDefsElementBuilder().Build();
        defs.AppendChild(linearGrad);
        doc.RootElement.AppendChild(defs);

        // 7. Demonstrate reading the attributes of a stop element.
        Console.WriteLine("First stop:");
        Console.WriteLine($"  offset      = {stop1.Attributes["offset"]?.Value}");
        Console.WriteLine($"  stop-color  = {stop1.Attributes["stop-color"]?.Value}");
        Console.WriteLine($"  child count = {stop1.ChildElementCount}");

        // 8. (Optional) Save the SVG to a file.
        doc.Save("gradient.svg");
    }
}
