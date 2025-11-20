using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // Namespace that contains the builders
using Aspose.Svg.Drawing;          // For Unit handling (optional)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var document = new SvgDocument();

        // 2. Obtain a builder for a <rect> element.
        //    The RectBuilder implements IWidthAttributeSetter.
        IShapeElementBuilder rectBuilder = new RectBuilder(document);

        // 3. Cast the builder to IWidthAttributeSetter so we can work
        //    with the width‑setting capability in a generic way.
        var widthSetter = rectBuilder as IWidthAttributeSetter;
        if (widthSetter == null)
            throw new InvalidOperationException("Builder does not support width.");

        // 4. Set the width.  (The concrete builder provides a method/property
        //    for this – the exact name depends on the version of Aspose.SVG.
        //    Here we use the common pattern `SetWidth` for illustration.)
        //    Replace `SetWidth` with the actual member that the builder exposes.
        //    Example: widthSetter.SetWidth(200);   // 200 user units
        //    or      widthSetter.Width = 200;      // if a property is provided.

        // NOTE: The exact member is not listed in the retrieved documentation,
        // so you must consult the concrete builder’s API (e.g., RectBuilder)
        // for the correct call.

        // 5. Append the rectangle to the document’s root.
        document.Root.AppendChild(rectBuilder.Build());

        // 6. Save the SVG file (optional).
        document.Save("output.svg");
    }
}
