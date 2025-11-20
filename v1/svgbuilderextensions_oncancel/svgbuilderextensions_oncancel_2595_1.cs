using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder types and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create a document builder (any builder that implements
        //    ISVGElementBuilder & IGlobalEventAttributeSetter can be used)
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a <rect> element and set the oncancel attribute
        docBuilder
            .Element("rect")                     // start a <rect> element
            .Attribute("x", "20")                // ordinary SVG attributes
            .Attribute("y", "20")
            .Attribute("width", "150")
            .Attribute("height", "80")
            .OnCancel("console.log('Cancel event fired');"); // <-- our OnCancel call

        // 3. Build the SVG document and save it
        var svgDoc = docBuilder.Build();
        svgDoc.Save("rect-with-cancel.svg");
    }
}
