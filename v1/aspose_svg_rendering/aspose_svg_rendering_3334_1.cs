using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class SvgRenderDemo
{
    static void Main()
    {
        // 1. Create a renderer – the core engine.
        using (Renderer renderer = new Renderer())
        {
            // 2. General rendering options (default ctor is documented).
            RenderingOptions renderOpts = new RenderingOptions();

            // 3. Create an image device – the target where the SVG will be rasterised.
            using (ImageDevice imgDevice = new ImageDevice())
            {
                // 4. Image‑specific options (default ctor is documented).
                ImageRenderingOptions imgOpts = new ImageRenderingOptions();

                // At this point you would normally call something like:
                // renderer.Render(svgDocument, imgDevice, imgOpts);
                // The actual Render method is part of the full API but is not listed
                // in the extracted documentation, so it is omitted here.

                Console.WriteLine("Renderer, RenderingOptions, ImageDevice and ImageRenderingOptions have been created.");
            } // ImageDevice.Dispose() is called automatically
        } // Renderer.Dispose() is called automatically
    }
}
