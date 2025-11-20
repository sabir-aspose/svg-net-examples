using System;
using Aspose.Svg.Dom;          // Document lives in this namespace
using Aspose.Svg;              // General Aspose.Svg entry‑point (optional)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple file will do)
        var doc = new Document("sample.svg");

        // 2. Attach a handler to the OnBlur event
        doc.OnBlur += (sender, args) =>
        {
            Console.WriteLine("The SVG document lost focus (blur).");
        };

        // 3. Force a blur for demonstration – give the document focus first,
        //    then remove it.  In a real UI you would rely on user interaction.
        doc.Focus();   // gives focus – raises OnFocus (if you also handle it)
        doc.Blur();    // removes focus – raises OnBlur

        // Keep console open
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
