using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Drawing;      // Page & Margin classes

class Program
{
    static void Main()
    {
        // 1. Create a Page with the default A4 size
        Page page = new Page();

        // 2. Define a margin: 20 px left/right, 30 px top/bottom
        Margin margin = new Margin(20, 30, 20, 30);

        // 3. Apply the margin to the page
        page.Margin = margin;

        // 4. Verify the values (optional)
        Console.WriteLine($"Left   = {page.Margin.Left}");
        Console.WriteLine($"Top    = {page.Margin.Top}");
        Console.WriteLine($"Right  = {page.Margin.Right}");
        Console.WriteLine($"Bottom = {page.Margin.Bottom}");

        // (Further processing – e.g., rendering an SVG with this page – would use 'page')
    }
}
