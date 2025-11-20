using System;
using System.Drawing;                     // SizeF, RectangleF
using Aspose.Svg;                         // Document
using Aspose.Svg.Rendering;               // IDevice

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var doc = new Document("sample.svg");

        // 2. Obtain a concrete device implementation.
        //    Here we use the default device that Aspose.SVG provides.
        using (IDevice device = doc.CreateDevice())
        {
            // 3. Start the document rendering
            device.BeginDocument(doc);

            // 4. Begin a new page – 800 × 600 points
            device.BeginPage(new SizeF(800, 600));

            // 5. (Optional) Draw something – a simple rectangle
            device.AddRect(new RectangleF(100, 100, 200, 150));
            device.ClosePath();               // finish the path
            device.Fill();                    // fill the rectangle

            // 6. Finish the page and the document
            device.EndPage();
            device.EndDocument();
        }

        Console.WriteLine("Rendering completed.");
    }
}
