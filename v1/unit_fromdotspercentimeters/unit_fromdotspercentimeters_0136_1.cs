using System;
using Aspose.Svg.Drawing;   // contains Unit and Resolution classes

class Program
{
    static void Main()
    {
        // 10 dots per centimetre → 10 dpcm
        Resolution dpcm = Unit.FromDotsPerCentimeters(10);

        // Show the created Resolution (ToString is provided by the library)
        Console.WriteLine($"Resolution: {dpcm}");

        // Example of using the Resolution with an SVG document (optional)
        // var svg = new Aspose.Svg.SvgDocument("sample.svg");
        // svg.Renderer.Options.Resolution = dpcm;
        // svg.Renderer.Save("output.png");
    }
}
