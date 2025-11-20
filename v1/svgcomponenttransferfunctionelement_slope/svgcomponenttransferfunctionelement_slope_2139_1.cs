using System;
using System.IO;
using System.Text;
using Aspose.Svg;
using Aspose.Svg.Builder;          // for the builder extensions

class Program
{
    static void Main()
    {
        // 1️⃣  A simple SVG with a linear feFuncR (slope = 2)
        string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
          <defs>
            <filter id='myFilter'>
              <feComponentTransfer>
                <feFuncR type='linear' slope='2'/>
              </feComponentTransfer>
            </filter>
          </defs>
          <rect x='10' y='10' width='180' height='180' fill='red' filter='url(#myFilter)'/>
        </svg>";

        // Load the SVG from a memory stream
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(svgContent));
        var document = new SVGDocument(stream);

        // 2️⃣  Get the <feFuncR> element
        var funcR = (SVGComponentTransferFunctionElement)document
                     .GetElementsByTagName("feFuncR")[0];

        // Read the current slope (base value of the animated number)
        double currentSlope = funcR.Slope.BaseVal;
        Console.WriteLine($"Current slope = {currentSlope}");

        // 3️⃣  Change the slope to 0.5 using the builder extension
        //    The builder works on any element that implements ITransferFunctionAttributeSetter.
        funcR.Builder()
            .Slope(0.5);          // fluent call – returns the same builder for chaining

        // Verify the change
        double newSlope = funcR.Slope.BaseVal;
        Console.WriteLine($"New slope = {newSlope}");

        // 4️⃣  Save the modified SVG
        document.Save("modified.svg");
    }
}
