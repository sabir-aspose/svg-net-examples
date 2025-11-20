using System;
using Aspose.Svg.Builder;          // Builder classes (e.g., TransformBuilder)
using Aspose.Svg.Rendering.Image; // Rendering helpers (e.g., ImageGraphicContext)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a TransformBuilder – it helps build SVG transform strings.
        var transformBuilder = new TransformBuilder();

        // 2️⃣ Build a simple translate‑rotate‑scale transform.
        //    (The exact overloads are not shown in the docs, so we just call Build().
        //     In real code you would chain methods like .Translate(10,20).Rotate(45).Scale(2).)
        var transform = transformBuilder.Build();

        // 3️⃣ Show the resulting object (its ToString implementation comes from the base class).
        Console.WriteLine("Generated transform object: " + transform?.ToString() ?? "null");

        // 4️⃣ (Optional) Create an ImageGraphicContext – the entry point for rendering.
        //    Here we only instantiate it to demonstrate the class usage.
        var imgContext = new ImageGraphicContext();
        Console.WriteLine("ImageGraphicContext created: " + imgContext.GetType().Name);
    }
}
