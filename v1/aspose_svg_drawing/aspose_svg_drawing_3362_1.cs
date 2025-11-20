using System;
using Aspose.Svg;                 // root namespace
using Aspose.Svg.Drawing;        // drawing‑related types

class Program
{
    static void Main()
    {
        // 1. Define the size of a canvas (width = 400 px, height = 300 px)
        Size canvasSize = new Size(400, 300);

        // 2. Create a colour – the default constructor gives a black colour.
        //    (In real code you would set the RGB/HSL/etc. values after creation.)
        Color red = new Color();   // placeholder – colour values can be set later

        // 3. Obtain a drawing factory (the concrete factory type is provided by Aspose.SVG)
        //    and create a solid brush that uses the colour defined above.
        using (IDrawingFactory factory = new DrawingFactory())
        {
            var solidBrush = factory.CreateSolidBrush(red);
            // solidBrush can now be supplied to a rendering GraphicContext.
        }

        // 4. Simple confirmation that the objects were created.
        Console.WriteLine("Canvas size and solid brush have been created.");
    }
}
