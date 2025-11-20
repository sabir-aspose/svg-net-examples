using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // Start a <rect> element
        var rectBuilder = docBuilder.StartRect()
                                    .SetX(10)
                                    .SetY(20)
                                    .SetWidth(150)
                                    .SetHeight(100)
                                    .SetFill("lightblue");

        // The rectangle builder implements IGlobalEventAttributeSetter,
        // so we can set global event attributes here.
        IGlobalEventAttributeSetter eventSetter = rectBuilder;

        // Example: attach a simple JavaScript alert to the onclick event.
        // (The concrete method name is defined in ICommonEventAttributeSetter;
        // here we use the generic SetOnClick for illustration.)
        eventSetter.SetOnClick("alert('Rectangle clicked!')");

        // Finish the <rect> element and the document
        rectBuilder.End();
        var svgDoc = docBuilder.Build();

        // Save the SVG file
        svgDoc.Save("output.svg");
    }
}
