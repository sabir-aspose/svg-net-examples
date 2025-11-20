using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class PaintServerDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SvgDocument();

        // 2. Get a concrete builder for a linear gradient.
        //    (The concrete type implements IPaintServerElementBuilder.)
        LinearGradientElementBuilder gradientBuilder = 
            document.Builder.CreateLinearGradientBuilder();

        // 3. Keep the builder in a variable typed as the interface.
        IPaintServerElementBuilder paintBuilder = gradientBuilder;

        // 4. Configure the gradient – the real API provides methods such as
        //    SetStartPoint, SetEndPoint, AddStop, etc. (place‑holder comments).
        // paintBuilder.SetStartPoint(0, 0);
        // paintBuilder.SetEndPoint(100, 0);
        // paintBuilder.AddStop(0.0, "red");
        // paintBuilder.AddStop(1.0, "blue");

        // 5. Build the gradient element and add it to the document’s <defs>.
        var gradientElement = gradientBuilder.Build();   // returns SvgElement
        document.RootElement.AppendChild(gradientElement);

        // 6. Use the gradient as a fill for a rectangle.
        var rectBuilder = document.Builder.CreateRectBuilder();
        rectBuilder.SetX(10).SetY(10).SetWidth(200).SetHeight(100);
        rectBuilder.SetFill("url(#" + gradientElement.Id + ")");
        var rect = rectBuilder.Build();
        document.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        document.Save("paint-server-demo.svg");
    }
}
