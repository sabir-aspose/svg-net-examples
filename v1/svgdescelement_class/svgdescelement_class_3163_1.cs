using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var document = new SVGDocument();

        // 2. Build a <desc> element.
        var descBuilder = new SVGDescElementBuilder();   // default ctor (see context)

        // 3. (Optional) set the description text – the builder implements ITextContentSetter.
        //    The concrete method name is not listed in the provided docs, but any
        //    ITextContentSetter method such as SetText(string) can be used here.
        //    Example (if available):
        //    descBuilder.SetText("A simple red circle");

        // 4. Append the built <desc> element to the root <svg> element.
        //    SVGDocument.Root returns the top‑level SVGSVGElement.
        document.Root.AppendChild(descBuilder.Build());

        // 5. Save the SVG file.
        document.Save("output.svg");
    }
}
