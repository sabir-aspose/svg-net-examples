using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains FilterValueListBuilder

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with a rectangle.
        var doc = new SvgDocument();
        var rect = new Aspose.Svg.Dom.SvgRectElement(doc)
        {
            X = new SvgLength(10),
            Y = new SvgLength(10),
            Width = new SvgLength(80),
            Height = new SvgLength(80),
            Fill = new SvgPaintServer("orange")
        };
        doc.RootElement.AppendChild(rect);

        // 2. Build a filter string that increases saturation by 150 %.
        var filterBuilder = new FilterValueListBuilder()
                                .Saturate(150);   // 150 % saturation

        string filterValue = filterBuilder.Build();   // e.g. "saturate(1.5)"

        // 3. Apply the filter to the rectangle via the CSS “filter” property.
        rect.Style.Filter = filterValue;

        // 4. Save the SVG (or render it, etc.).
        doc.Save("saturated_rect.svg");
        Console.WriteLine($"Filter applied: filter:{filterValue}");
    }
}
