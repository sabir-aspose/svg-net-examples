using Aspose.Svg;
using Aspose.Svg.Builder;

class PreserveAspectRatioDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add an <image> element – the returned builder implements
        //    IPreserveAspectRatioAttributeSetter because <image> supports
        //    the preserveAspectRatio attribute.
        var imageBuilder = doc.Root()
                              .AddImage()
                              .SetHref("https://example.com/logo.svg")
                              .SetX(0)
                              .SetY(0)
                              .SetWidth(200)
                              .SetHeight(200);

        // 3. Check that the builder really implements the marker interface.
        if (imageBuilder is IPreserveAspectRatioAttributeSetter setter)
        {
            // 4. The concrete builder (ImageElementBuilder) provides a method
            //    to set the attribute – the call is made on the concrete type,
            //    not on the interface itself.
            //    (The method name is builder‑specific; here we use the typical
            //    SetPreserveAspectRatio overload.)
            ((dynamic)setter).SetPreserveAspectRatio("xMidYMid meet");
        }

        // 5. Save the SVG file.
        doc.Save("output.svg");
    }
}
