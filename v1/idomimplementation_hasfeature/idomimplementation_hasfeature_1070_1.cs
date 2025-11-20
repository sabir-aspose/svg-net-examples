using System;
using Aspose.Svg;               // Core SVG classes
using Aspose.Svg.Dom;           // IDOMImplementation lives here

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        //    Here we create an empty document just to obtain the implementation.
        var svgDoc = new SvgDocument();

        // 2. Get the DOMImplementation object from the document.
        IDOMImplementation impl = svgDoc.Implementation;

        // 3. Query the implementation for a feature.
        //    The parameter‑less overload returns true if the generic DOM feature set is supported.
        bool hasDomFeature = impl.HasFeature();

        Console.WriteLine($"DOM implementation supports the requested feature: {hasDomFeature}");
    }
}
