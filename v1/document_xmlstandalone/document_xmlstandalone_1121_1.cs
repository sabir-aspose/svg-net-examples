using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Dom;           // DOM classes (Document, etc.)

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        Document doc = new Document();

        // 2. Mark the document as standalone
        doc.XmlStandalone = true;   // will produce <?xml ... standalone="yes"?>

        // 3. Add a simple <svg> root element so the file is valid
        var svgRoot = doc.CreateElement("svg");
        svgRoot.SetAttribute("width", "100");
        svgRoot.SetAttribute("height", "100");
        doc.AppendChild(svgRoot);

        // 4. Save the SVG – the XML declaration now contains the standalone flag
        doc.Save("standalone.svg");
        Console.WriteLine("SVG saved with standalone=\"yes\".");
    }
}
