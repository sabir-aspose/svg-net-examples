using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document.
        var doc = new SvgDocument();

        // Build the root <svg> element and set its systemLanguage attribute.
        // The builder returned by Root() implements ISVGElementBuilder &
        // IConditionalProcessingAttributeSetter, so the extension can be used.
        new SvgDocumentBuilder(doc)
            .Root()                                 // <svg> element builder
            .SystemLanguage("en-US,fr")             // <-- set the attribute
            .Width("200")                           // other optional attributes
            .Height("100");

        // Save the result.
        doc.Save("output.svg");
    }
}
