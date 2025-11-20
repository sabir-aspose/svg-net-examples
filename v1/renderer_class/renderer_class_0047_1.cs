using System;
using Aspose.Svg.Rendering;   // contains Renderer

class Program
{
    static void Main()
    {
        // The base Renderer is rarely used directly,
        // but we can create it to demonstrate the lifecycle.
        using (Renderer renderer = new Renderer())
        {
            // No rendering is possible here – a derived renderer would be used instead.
            Console.WriteLine("Renderer instance created. It will be disposed automatically.");
        }   // renderer.Dispose() is called automatically
    }
}
