using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the fluent builders and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a rectangle that will react to the drag‑over event.
        //    The rectangle builder implements ISVGElementBuilder & IGlobalEventAttributeSetter,
        //    therefore the OnDragOver extension method can be used.
        docBuilder
            .Rect()
                .WithX(20)                     // position X
                .WithY(20)                     // position Y
                .WithWidth(150)                // width
                .WithHeight(80)                // height
                .WithFill("lightgreen")        // normal fill colour
                // 3. Attach JavaScript that changes the fill colour while a dragged item is over it.
                .OnDragOver("event.target.setAttribute('fill','orange');")
            .End();                             // finish the rectangle builder

        // 4. Build the SVG document and save it.
        SvgDocument svg = docBuilder.Build();
        svg.Save("DragOverExample.svg");
    }
}
