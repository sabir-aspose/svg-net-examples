using System;
using Aspose.Svg.Drawing;          // contains Page and Margin
using Aspose.Svg;                  // core namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Create a page that will hold the SVG rendering settings
        Page page = new Page();

        // 2️⃣ Set a uniform margin of 20 px on all sides
        page.Margin = new Margin(20);

        // 3️⃣ Or set different margins for each side (left, top, right, bottom)
        // page.Margin = new Margin(10, 30, 10, 30);

        // 4️⃣ Access individual sides if you need to adjust them later
        Console.WriteLine($"Left margin = {page.Margin.Left}");
        Console.WriteLine($"Top margin  = {page.Margin.Top}");

        // 5️⃣ (Optional) Load an SVG, render it using the page settings and save
        // var document = new SvgDocument("input.svg");
        // document.Render(page).Save("output.png");
    }
}
