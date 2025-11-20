using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Window;          // IWindow interface

class Program
{
    static void Main()
    {
        // Load any SVG – the document gives us access to its window object
        using (var doc = new SvgDocument("sample.svg"))
        {
            // The Window property implements IWindow
            IWindow win = doc.Window;

            // Ask the user a simple yes/no question
            bool proceed = win.Confirm("Do you want to continue processing the SVG?");

            if (proceed)
                Console.WriteLine("User chose OK – continue.");
            else
                Console.WriteLine("User chose Cancel – abort.");
        }
    }
}
