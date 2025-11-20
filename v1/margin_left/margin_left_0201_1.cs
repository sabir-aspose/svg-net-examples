using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Create a new page that will hold the SVG drawing
        Page page = new Page();

        // Initialise a Margin object (all sides start at 0)
        Margin margin = new Margin();

        // Set only the left margin – 30 user‑units (pixels by default)
        // LengthOrAuto can be created from a numeric value.
        margin.Left = new LengthOrAuto(30);

        // Assign the margin to the page
        page.Margin = margin;

        // (Optional) Show the applied left margin value
        Console.WriteLine($"Left margin = {page.Margin.Left}");

        // Save an empty SVG just to demonstrate that the page can be rendered
        page.Save("output.svg");
    }
}
