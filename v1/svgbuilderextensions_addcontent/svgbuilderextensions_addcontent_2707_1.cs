using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        using var document = new SVGDocument();

        // 2️⃣ Build the SVG structure:
        // <svg><g><text>Hello Aspose SVG!</text></g></svg>
        document.Root
                .AddSvg(svg =>                     // <svg>
                {
                    svg.AddG(g =>                 //   <g>
                    {
                        // The builder for <text> implements ITextContentSetter,
                        // therefore we can call AddContent on it.
                        g.AddText(text => text.AddContent("Hello Aspose SVG!"));
                    });
                });

        // 3️⃣ Save the result (optional)
        document.Save("output.svg");
        Console.WriteLine("SVG file created.");
    }
}
