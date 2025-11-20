using System;
using Aspose.Svg.Builder;          // Builder‑related interfaces
using Aspose.Svg;                  // Core SVG namespace (if needed)

class Program
{
    static void Main()
    {
        // Suppose we have a method that creates a generic SVG element builder.
        // The concrete type is not shown in the docs, so we use the interface only.
        ISvgElementBuilder elementBuilder = CreateMarkerBuilder();

        // Check whether the builder can accept reference‑coordinate attributes.
        if (elementBuilder is IRefCoordinatesAttributeSetter refCoordSetter)
        {
            Console.WriteLine("Builder supports reference‑coordinate attributes.");

            // The actual setters (e.g., SetRefX, SetRefY) are defined on the concrete
            // builder class, not on the interface itself, so they are invoked
            // through the concrete type after a cast.  Because the concrete members
            // are not listed in the extracted documentation, we cannot call them
            // here without risking a compile‑time error.
        }
        else
        {
            Console.WriteLine("Builder does NOT support reference‑coordinate attributes.");
        }
    }

    // Placeholder – in real code you would obtain a builder for a <marker> element,
    // for example via Aspose.Svg.SvgDocument.CreateElementBuilder("marker").
    private static ISvgElementBuilder CreateMarkerBuilder()
    {
        // The actual implementation is library‑specific and not described in the
        // extracted reference, so we return null for illustration purposes.
        return null;
    }
}
