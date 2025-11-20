using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var svgDoc = new SvgDocument();

        // 2. Build an <image> element inside the root <svg>
        //    (AddImage returns a builder that implements ISVGElementBuilder &
        //    ICommonEventAttributeSetter, so OnError can be used.)
        svgDoc.RootElement()
              .AddImage("https://example.com/non‑existent.png")   // source that will fail
              .X(10).Y(10).Width(200).Height(150)                 // positioning
              .OnError("console.log('Image failed to load');")   // <-- the OnError call
              .Build();                                          // finalize the element

        // 3. Save the SVG to a file
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG with onerror attribute saved.");
    }
}
