using System;
using System.Drawing;                 // Color struct
using Aspose.Svg.Drawing;            // IDrawingFactory, ISolidBrush

class Program
{
    static void Main()
    {
        // 1. Get the drawing factory (the entry point for creating drawing objects)
        IDrawingFactory factory = new DrawingFactory();

        // 2. Create a solid brush with a known colour
        ISolidBrush solidBrush = factory.CreateSolidBrush(Color.CornflowerBlue);

        // 3. Read the colour back through the Color property
        Color brushColor = solidBrush.Color;

        // 4. Show the colour components
        Console.WriteLine($"Brush colour – ARGB: {brushColor.A}, {brushColor.R}, {brushColor.G}, {brushColor.B}");
    }
}
