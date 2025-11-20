using System;
using System.Drawing;                 // for Color
using Aspose.Svg;                     // core SVG types
using Aspose.Svg.Drawing;             // IDrawingFactory, ISolidBrush

class Program
{
    static void Main()
    {
        // 1. Obtain a drawing‑factory instance.
        //    (How you get it depends on your scenario – e.g. from an SvgDocument,
        //     a rendering context, etc. Here we just assume we already have one.)
        IDrawingFactory factory = GetDrawingFactory();   // <-- replace with real code

        // 2. Create a solid brush with the desired colour.
        ISolidBrush redBrush = factory.CreateSolidBrush(Color.Red);

        // 3. Use the brush – for demonstration we just output its type.
        Console.WriteLine($"Created brush type: {redBrush.GetType().Name}");
    }

    // Placeholder – replace with the actual way you acquire a factory.
    static IDrawingFactory GetDrawingFactory()
    {
        // Example: if you have an SvgDocument you can call document.DrawingFactory
        // return svgDocument.DrawingFactory;
        throw new NotImplementedException("Provide a real IDrawingFactory instance.");
    }
}
