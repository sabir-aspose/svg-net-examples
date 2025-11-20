using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (any simple SVG will do)
        // The Document class and its Load method are part of Aspose.SVG,
        // but the exact signatures are not shown in the provided context,
        // so they are represented here as placeholders.
        Document doc = new Document("sample.svg");   // <-- assumes a file exists

        // Get a child element – for example the first <rect> in the document.
        // The GetElementsByTagName method is a common DOM API; its exact
        // signature is not listed in the context, so we treat it as illustrative.
        SVGRectElement rect = (SVGRectElement)doc.GetElementsByTagName("rect")[0];

        // Use the OwnerSVGElement property to obtain the containing <svg> element.
        SVGElement ownerSvg = rect.OwnerSVGElement;

        // The Id property is documented, so we can safely read it.
        Console.WriteLine($"Rectangle ID : {rect.Id}");
        Console.WriteLine($"Owner <svg> ID: {ownerSvg?.Id ?? "(no owner)"}");
    }
}
