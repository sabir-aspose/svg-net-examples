using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var document = new SVGDocument();

        // 2. Use the root‑element builder to add an <svg> element.
        //    The builder returned by AddSvg implements ISVGElementBuilder &
        //    ICoreAttributeSetter, so we can call Lang on it.
        document.RootElementBuilder()
                .AddSvg(svg =>
                {
                    // Set the language of the <svg> element to English.
                    svg.Lang("en")

                       // (optional) assign a CSS class just to show further chaining.
                       .Class("myRootSvg");
                });

        // 3. Save the result – the document now contains <svg lang="en" class="myRootSvg">…</svg>
        document.Save("output.svg");
        Console.WriteLine("SVG file created with lang=\"en\".");
    }
}
