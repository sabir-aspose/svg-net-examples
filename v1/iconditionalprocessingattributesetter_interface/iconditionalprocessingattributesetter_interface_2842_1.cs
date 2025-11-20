using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document.
        var doc = new SvgDocument();

        // Obtain a builder for a <rect> element.
        // (The concrete builder type is not shown in the documentation,
        //  but it implements ICompositeAttributeSetter, which in turn
        //  inherits IConditionalProcessingAttributeSetter.)
        ICompositeAttributeSetter rectBuilder = doc.Root
            .CreateElement("rect")               // creates the element builder
            .As<ICompositeAttributeSetter>();    // cast to the composite setter

        // Now you can set conditional‑processing attributes.
        // The exact method names are defined by the interface (e.g.
        // SetRequiredFeatures, SetSystemLanguage, etc.).  They are not
        // listed in the retrieved context, so they are shown as placeholders.
        // rectBuilder.SetRequiredFeatures("http://www.w3.org/TR/SVG11/feature#Shape");
        // rectBuilder.SetSystemLanguage("en-US");

        // Set some regular graphical attributes (also available via the
        // composite setter) just to complete the element.
        // rectBuilder.SetX(10);
        // rectBuilder.SetY(20);
        // rectBuilder.SetWidth(200);
        // rectBuilder.SetHeight(100);
        // rectBuilder.SetFill("lightblue");

        // Append the built rectangle to the document.
        doc.Root.AppendChild(rectBuilder.Build());

        // Save the SVG file.
        doc.Save("output.svg");
    }
}
