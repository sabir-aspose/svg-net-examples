using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <foreignObject> with an HTML <input>.
        // (Any SVG with an input‑capable element will work.)
        var doc = new Document("input_example.svg");

        // Subscribe to the OnInput event of the whole document.
        doc.OnInput += Document_OnInput;

        // Render the SVG to a bitmap – this also triggers the DOM parsing
        // and makes the document ready for interaction.
        using var renderer = new Aspose.Svg.Rendering.SvgRenderer();
        renderer.Render(doc, "output.png");

        Console.WriteLine("SVG rendered. Interact with the file and watch the console for OnInput messages.");
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void Document_OnInput(object sender, DOMEventArgs e)
    {
        // e.Target is the element that raised the event (e.g., the <input> node)
        Console.WriteLine($"OnInput fired – target element: {e.Target.NodeName}");
    }
}
