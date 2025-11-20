using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom.Views;          // IAbstractView & IDocumentView

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any valid SVG content)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Obtain the IDocumentView interface from the document
        if (svgDoc is IDocumentView docView)
        {
            // 3. Get the default view of the document
            IAbstractView defaultView = docView.DefaultView;

            // 4. Demonstrate that we have a view object
            Console.WriteLine($"Default view type: {defaultView.GetType().FullName}");
        }
        else
        {
            Console.WriteLine("The loaded document does not implement IDocumentView.");
        }
    }
}
