using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SvgDocument();

        // 2. Define a reusable graphic – a simple circle inside a <symbol>.
        var symbol = doc.RootElement.AddSymbolElement();
        symbol.Id = "myCircle";                     // gives the symbol an ID
        symbol.AddCircleElement()
              .Cx("50").Cy("50").R("40")
              .Fill("orange");

        // 3. Build a <use> element that references the symbol.
        var useBuilder = new SVGUseElementBuilder()
                             .Href("#myCircle");   // <-- the only call we need to set the reference

        // 4. Convert the builder into a real SVG element and add it to the document.
        //    (All other builder‑to‑element steps are standard Aspose.SVG usage.)
        var useElement = useBuilder.Build();        // Build() creates the actual SVGUseElement
        doc.RootElement.AppendChild(useElement);

        // 5. Save the result.
        doc.Save("UseElementExample.svg");
    }
}
