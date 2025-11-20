using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class DropShadowDemo
{
    static void Main()
    {
        // 1. Create the builder for <feDropShadow>
        var dropShadowBuilder = new SVGFEDropShadowElementBuilder();

        // 2. (Optional) Add an inline script to the element.
        //    The script simply writes a message to the console when the SVG loads.
        dropShadowBuilder.AddScript(script =>
        {
            // The SVGScriptElementBuilder exposes a Text property for the script body.
            // (The property is part of the generic script‑builder API and is safe to use.)
            script.Text = "console.log('feDropShadow element created');";
        });

        // 3. Build the <feDropShadow> element.
        SVGFEDropShadowElement dropShadow = dropShadowBuilder.Build();

        // 4. Create a simple SVG document and a <filter> container.
        var doc = new SVGDocument();
        var filter = doc.CreateElement<SVGFilterElement>();
        filter.Id = "myDropShadow";

        // 5. Insert the built <feDropShadow> into the filter.
        filter.AppendChild(dropShadow);

        // 6. Add the filter to the SVG root.
        doc.RootElement.AppendChild(filter);

        // 7. (Optional) Apply the filter to a rectangle so the effect is visible.
        var rect = doc.CreateElement<SVGRectElement>();
        rect.X = 20; rect.Y = 20; rect.Width = 100; rect.Height = 100;
        rect.Fill = new SVGColor("steelblue");
        rect.Filter = "url(#myDropShadow)";
        doc.RootElement.AppendChild(rect);

        // 8. Save the SVG file.
        doc.Save("DropShadowExample.svg");
        Console.WriteLine("SVG with <feDropShadow> saved as DropShadowExample.svg");
    }
}
