using System;
using System.Threading;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create an empty Document instance
        Document doc = new Document();

        // 2. Load an SVG file – the address is combined with the current
        //    directory to form an absolute URL.  CancellationToken.None means
        //    we are not cancelling the operation.
        string svgPath = "sample.svg";               // <-- your SVG file
        doc.Navigate(svgPath, CancellationToken.None);

        // 3. The document is now populated; you can work with it.
        //    For demonstration we just print the document's base URI.
        Console.WriteLine("Document loaded. Base URI: " + doc.BaseURI);
    }
}
