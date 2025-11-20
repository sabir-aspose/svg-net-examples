using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the TextDirection enum

class Program
{
    static void Main()
    {
        // Choose a direction – here we want right‑to‑left text
        TextDirection dir = TextDirection.Rtl;

        // Show how the enum can be used (e.g., in a switch or when calling a builder method)
        switch (dir)
        {
            case TextDirection.Ltr:
                Console.WriteLine("Text will flow left‑to‑right.");
                break;
            case TextDirection.Rtl:
                Console.WriteLine("Text will flow right‑to‑left.");
                break;
            case TextDirection.Inherit:
                Console.WriteLine("Text direction will be inherited from the parent.");
                break;
        }

        // -----------------------------------------------------------------
        // The following line illustrates how the enum would be passed to a
        // hypothetical builder method that creates a <text> element.
        // (The actual method name is not shown in the provided docs,
        //  but the pattern is the same for any API that accepts TextDirection.)
        // -----------------------------------------------------------------
        // SvgDocument doc = new SvgDocument();
        // doc.Root.AddText("مرحبا", direction: dir);   // ← example usage
    }
}
