using System;
using System.IO;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Builder;        // Contains the AnimationFill enum

class Program
{
    static void Main()
    {
        // 1️⃣ Choose the fill behaviour for the animation
        AnimationFill fillMode = AnimationFill.Freeze;   // keep final values after the animation

        // 2️⃣ Convert the enum to the SVG keyword (lower‑case)
        string svgFillValue = fillMode.ToString().ToLower(); // "freeze"

        // 3️⃣ Build a tiny SVG document that uses the value
        string svgContent = $@"
<svg xmlns='http://www.w3.org/2000/svg' width='120' height='60'>
  <rect x='10' y='10' width='100' height='40' fill='orange'>
    <!-- A simple opacity animation that uses the chosen fill mode -->
    <animate attributeName='opacity' from='1' to='0' dur='2s'
             repeatCount='indefinite' fill='{svgFillValue}'/>
  </rect>
</svg>";

        // 4️⃣ Save the SVG file
        File.WriteAllText("animation-fill-example.svg", svgContent);
        Console.WriteLine($"SVG saved – fill mode used: {svgFillValue}");
    }
}
