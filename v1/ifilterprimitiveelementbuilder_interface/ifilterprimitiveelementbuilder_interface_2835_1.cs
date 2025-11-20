using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // Builder interfaces
using Aspose.Svg.Dom;              // Core DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Obtain a filter builder from the document.
        //    (The exact method name is not shown in the docs, but the
        //     typical pattern is DocumentBuilder.CreateFilter().)
        IFilterElementBuilder filterBuilder = doc.CreateFilterBuilder();

        // 3. Start building a filter‑primitive element (e.g., Gaussian blur).
        //    The builder returned implements IFilterPrimitiveElementBuilder.
        IFilterPrimitiveElementBuilder blurBuilder = filterBuilder.AddGaussianBlur();

        // 4. Set primitive‑specific attributes.
        //    The builder also implements IFilterPrimitiveAttributeSetter.
        var attrSetter = (IFilterPrimitiveAttributeSetter)blurBuilder;
        attrSetter.SetStdDeviation(4.0);   // example attribute (pseudo‑method)

        // 5. (Optional) Set the “in” attribute – which input of the filter to use.
        var inSetter = (IFilterPrimitiveInAttributeSetter)blurBuilder;
        inSetter.SetIn("SourceGraphic");   // example attribute (pseudo‑method)

        // 6. Finish the primitive and the filter.
        filterBuilder.End();   // closes the <filter> element

        // 7. Attach the filter to a rectangle so we can see the effect.
        IRectElementBuilder rectBuilder = doc.CreateRectBuilder();
        rectBuilder.SetX(10).SetY(10).SetWidth(200).SetHeight(100);
        rectBuilder.SetFill("red");
        rectBuilder.SetFilter("url(#" + filterBuilder.GetId() + ")");
        rectBuilder.End();

        // 8. Save the SVG.
        doc.Save("filter-example.svg");
    }
}
