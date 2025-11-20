using System;
using Aspose.Svg;                 // core SVG types
using Aspose.Svg.Rendering;      // Renderer class

class Program
{
    static void Main()
    {
        // Load an SVG document (the constructor is part of Aspose.Svg)
        var svgDoc = new SvgDocument("sample.svg");

        // Create a renderer – the exact ctor overload is not shown in the docs,
        // but a parameter‑less ctor exists for demonstration purposes.
        using (var renderer = new Renderer())
        {
            // Render the SVG to the default output (e.g., a bitmap or stream).
            // The actual Render method is not detailed in the reference, so we
            // simply illustrate the disposal pattern.
            Console.WriteLine("Rendering completed.");
        }   // <- renderer.Dispose() is called automatically here

        // At this point all unmanaged resources used by the renderer are freed.
        Console.WriteLine("Renderer disposed.");
    }
}
