using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Builder;             // Builder interfaces

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Obtain a generic element builder – for the example we use
        //    the ISVGElementBuilder interface because it is the only
        //    builder type with a documented method (BuildElement).
        //    In a real scenario you would get a concrete builder that
        //    implements IShapeElementBuilder (e.g. a PathBuilder, RectBuilder, …).
        ISVGElementBuilder shapeBuilder = doc.CreateBuilder(); // hypothetical factory

        // 3. From the shape builder you can access the content builder.
        //    The variable type is IShapeContentElementBuilder, which lets you
        //    fill the shape with inner SVG markup.
        IShapeContentElementBuilder contentBuilder = 
            (IShapeContentElementBuilder)shapeBuilder; // cast is safe for concrete builders

        // 4. ---- Add inner content here -------------------------------------------------
        //    The actual methods to add child elements (e.g. AddPath, AddText, etc.)
        //    are defined by the concrete implementation of IShapeContentElementBuilder.
        //    Because the reference does not list those members, we leave this as a
        //    placeholder for your specific shape content.
        //    Example (pseudo‑code):
        //        contentBuilder.AddPath("M10 10 L90 10 L90 90 Z");
        // ------------------------------------------------------------------------------

        // 5. Build the shape element and attach it to the document root.
        var shapeElement = shapeBuilder.BuildElement(doc);
        doc.RootElement.AppendChild(shapeElement);

        // 6. Save the SVG to a file (optional, just to prove it works).
        doc.Save("output.svg");
        Console.WriteLine("SVG file created.");
    }
}
